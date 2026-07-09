namespace AIJobCopilot.Domain.Entities;

public class ApplicationStageHistory
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public string? FromStage { get; set; }
    public string ToStage { get; set; } = string.Empty;
    public DateTimeOffset TransitionedAt { get; set; }

    // Navigation properties
    public Application Application { get; set; } = null!;
}
