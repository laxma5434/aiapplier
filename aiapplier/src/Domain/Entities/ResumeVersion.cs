using Pgvector;

namespace AIJobCopilot.Domain.Entities;

public class ResumeVersion
{
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public int VersionNumber { get; set; }
    public string? RawText { get; set; }
    public string? ContactInfo { get; set; } // JSONB stored as string
    public int? AtsScore { get; set; }
    public string ParsingStatus { get; set; } = "pending";
    public string[]? FailedSections { get; set; }
    public Vector? Embedding { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public Resume Resume { get; set; } = null!;
    public ICollection<ParsedSkill> ParsedSkills { get; set; } = [];
    public ICollection<WorkExperience> WorkExperiences { get; set; } = [];
    public ICollection<Education> Educations { get; set; } = [];
    public ICollection<Project> Projects { get; set; } = [];
    public ICollection<Certification> Certifications { get; set; } = [];
}
