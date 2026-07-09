namespace AIJobCopilot.Domain.Entities;

public class BookmarkedJob
{
    public Guid UserId { get; set; }
    public Guid JobId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Job Job { get; set; } = null!;
}
