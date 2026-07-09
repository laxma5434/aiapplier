namespace AIJobCopilot.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public Guid ResumeVersionId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string[]? Technologies { get; set; }
    public string[]? Urls { get; set; }
    public int SortOrder { get; set; }

    // Navigation properties
    public ResumeVersion ResumeVersion { get; set; } = null!;
}
