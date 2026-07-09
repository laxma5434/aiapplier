using Pgvector;

namespace AIJobCopilot.Domain.Entities;

public class Job
{
    public Guid Id { get; set; }
    public string? ExternalId { get; set; }
    public string Source { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? WorkMode { get; set; }
    public string? JobType { get; set; }
    public string? ExperienceLevel { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string? SalaryCurrency { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset? PostedAt { get; set; }
    public Vector? Embedding { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public Company? Company { get; set; }
    public ICollection<JobSkill> JobSkills { get; set; } = [];
    public ICollection<BookmarkedJob> BookmarkedJobs { get; set; } = [];
    public ICollection<Application> Applications { get; set; } = [];
}
