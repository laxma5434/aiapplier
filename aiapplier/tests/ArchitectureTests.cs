using FluentAssertions;
using System.Xml.Linq;
using Xunit;

namespace AIJobCopilot.Tests;

/// <summary>
/// Validates Clean Architecture dependency rules by analyzing project references in .csproj files.
/// This approach is reliable regardless of runtime assembly trimming/optimization.
/// </summary>
public class ArchitectureTests
{
    private static readonly string SolutionDir = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private static readonly string DomainProj = Path.Combine(SolutionDir, "src", "Domain", "AIJobCopilot.Domain.csproj");
    private static readonly string ApplicationProj = Path.Combine(SolutionDir, "src", "Application", "AIJobCopilot.Application.csproj");
    private static readonly string InfrastructureProj = Path.Combine(SolutionDir, "src", "Infrastructure", "AIJobCopilot.Infrastructure.csproj");
    private static readonly string WebApiProj = Path.Combine(SolutionDir, "src", "WebAPI", "AIJobCopilot.WebAPI.csproj");

    private static List<string> GetProjectReferences(string csprojPath)
    {
        var doc = XDocument.Load(csprojPath);
        return doc.Descendants("ProjectReference")
            .Select(pr => Path.GetFileNameWithoutExtension(pr.Attribute("Include")?.Value ?? ""))
            .ToList();
    }

    [Fact]
    public void Domain_ShouldHaveNoProjectReferences()
    {
        var references = GetProjectReferences(DomainProj);
        references.Should().BeEmpty("Domain layer should have no dependencies on other projects (pure domain)");
    }

    [Fact]
    public void Application_ShouldOnlyReference_Domain()
    {
        var references = GetProjectReferences(ApplicationProj);
        references.Should().Contain("AIJobCopilot.Domain", "Application layer depends on Domain");
        references.Should().NotContain("AIJobCopilot.Infrastructure", "Application should not reference Infrastructure");
        references.Should().NotContain("AIJobCopilot.WebAPI", "Application should not reference WebAPI");
    }

    [Fact]
    public void Infrastructure_ShouldReference_ApplicationAndDomain()
    {
        var references = GetProjectReferences(InfrastructureProj);
        references.Should().Contain("AIJobCopilot.Application", "Infrastructure implements Application interfaces");
        references.Should().Contain("AIJobCopilot.Domain", "Infrastructure accesses Domain entities");
        references.Should().NotContain("AIJobCopilot.WebAPI", "Infrastructure should not reference WebAPI");
    }

    [Fact]
    public void WebAPI_ShouldReference_ApplicationAndInfrastructure()
    {
        var references = GetProjectReferences(WebApiProj);
        references.Should().Contain("AIJobCopilot.Application", "WebAPI uses Application layer services");
        references.Should().Contain("AIJobCopilot.Infrastructure", "WebAPI registers Infrastructure services");
        references.Should().NotContain("AIJobCopilot.Domain", "WebAPI should not directly reference Domain (uses Application layer)");
    }

    [Fact]
    public void AllProjectFiles_ShouldExist()
    {
        File.Exists(DomainProj).Should().BeTrue($"Domain project should exist at {DomainProj}");
        File.Exists(ApplicationProj).Should().BeTrue($"Application project should exist at {ApplicationProj}");
        File.Exists(InfrastructureProj).Should().BeTrue($"Infrastructure project should exist at {InfrastructureProj}");
        File.Exists(WebApiProj).Should().BeTrue($"WebAPI project should exist at {WebApiProj}");
    }

    [Fact]
    public void AllProjects_ShouldTargetNet10()
    {
        AssertTargetFramework(DomainProj, "net10.0");
        AssertTargetFramework(ApplicationProj, "net10.0");
        AssertTargetFramework(InfrastructureProj, "net10.0");
        AssertTargetFramework(WebApiProj, "net10.0");
    }

    private static void AssertTargetFramework(string csprojPath, string expectedTfm)
    {
        var doc = XDocument.Load(csprojPath);
        var tfm = doc.Descendants("TargetFramework").FirstOrDefault()?.Value;
        tfm.Should().Be(expectedTfm, $"{Path.GetFileName(csprojPath)} should target {expectedTfm}");
    }
}
