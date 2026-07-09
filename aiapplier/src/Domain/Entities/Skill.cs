namespace AIJobCopilot.Domain.Entities;

public class Skill
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public ICollection<UserSkill> UserSkills { get; set; } = [];
}
