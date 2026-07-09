namespace AIJobCopilot.Domain.Entities;

public class WorkExperience
{
    public Guid Id { get; set; }
    public Guid ResumeVersionId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string RoleTitle { get; set; } = string.Empty;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }

    // Navigation properties
    public ResumeVersion ResumeVersion { get; set; } = null!;
}
