namespace AIJobCopilot.Domain.Entities;

public class Application
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? JobId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string CurrentStage { get; set; } = "Wishlist";
    public DateTimeOffset? AppliedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Job? Job { get; set; }
    public ICollection<ApplicationStageHistory> StageHistory { get; set; } = [];
    public ICollection<ApplicationNote> Notes { get; set; } = [];
    public ICollection<CoverLetter> CoverLetters { get; set; } = [];
    public ICollection<InterviewSession> InterviewSessions { get; set; } = [];
}
