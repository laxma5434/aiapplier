namespace AIJobCopilot.Domain.Entities;

public class Certification
{
    public Guid Id { get; set; }
    public Guid ResumeVersionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Issuer { get; set; }
    public DateOnly? IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string? CredentialUrl { get; set; }

    // Navigation properties
    public ResumeVersion ResumeVersion { get; set; } = null!;
}
