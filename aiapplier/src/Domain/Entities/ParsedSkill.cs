namespace AIJobCopilot.Domain.Entities;

public class ParsedSkill
{
    public Guid Id { get; set; }
    public Guid ResumeVersionId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? ProficiencyLevel { get; set; }

    // Navigation properties
    public ResumeVersion ResumeVersion { get; set; } = null!;
}
