namespace AIJobCopilot.Domain.Entities;

public class InterviewSession
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? ApplicationId { get; set; }
    public string JobDescription { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string Difficulty { get; set; } = "Medium";
    public int QuestionCount { get; set; } = 10;
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Application? Application { get; set; }
    public ICollection<InterviewQuestion> Questions { get; set; } = [];
}
