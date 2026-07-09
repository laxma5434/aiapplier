namespace AIJobCopilot.Domain.Entities;

public class CoverLetter
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? ApplicationId { get; set; }
    public string JobDescription { get; set; } = string.Empty;
    public string Tone { get; set; } = "Professional";
    public string LengthType { get; set; } = "Short";
    public string GeneratedContent { get; set; } = string.Empty;
    public string? EditedContent { get; set; }
    public string? CompanyName { get; set; }
    public string? RoleTitle { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Application? Application { get; set; }
}
