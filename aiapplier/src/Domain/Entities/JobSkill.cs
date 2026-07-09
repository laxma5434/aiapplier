namespace AIJobCopilot.Domain.Entities;

public class JobSkill
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public string SkillName { get; set; } = string.Empty;

    // Navigation properties
    public Job Job { get; set; } = null!;
}
