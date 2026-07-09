namespace AIJobCopilot.Domain.Entities;

public class Settings
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Theme { get; set; } = "system";
    public bool NotificationInterviewReminders { get; set; } = true;
    public bool NotificationFollowupReminders { get; set; } = true;
    public bool NotificationResumeReminders { get; set; } = true;
    public bool NotificationWeeklySummary { get; set; } = true;
    public int WeeklySummaryDay { get; set; } = 1;
    public int WeeklySummaryHour { get; set; } = 9;
    public string Timezone { get; set; } = "UTC";
    public DateTimeOffset UpdatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
}
