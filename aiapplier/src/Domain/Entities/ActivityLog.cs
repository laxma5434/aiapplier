using System.Net;

namespace AIJobCopilot.Domain.Entities;

public class ActivityLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public Guid? ResourceId { get; set; }
    public string? ResourceName { get; set; }
    public string? Metadata { get; set; } // JSONB stored as string
    public IPAddress? IpAddress { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
}
