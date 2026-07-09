namespace AIJobCopilot.Domain.Entities;

public class UserSkill
{
    public Guid UserId { get; set; }
    public Guid SkillId { get; set; }
    public string Source { get; set; } = "resume";

    // Navigation properties
    public User User { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
