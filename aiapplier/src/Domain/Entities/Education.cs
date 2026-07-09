namespace AIJobCopilot.Domain.Entities;

public class Education
{
    public Guid Id { get; set; }
    public Guid ResumeVersionId { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int SortOrder { get; set; }

    // Navigation properties
    public ResumeVersion ResumeVersion { get; set; } = null!;
}
