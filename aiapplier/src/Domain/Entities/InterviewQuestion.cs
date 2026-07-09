namespace AIJobCopilot.Domain.Entities;

public class InterviewQuestion
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string QuestionType { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string IdealAnswerOutline { get; set; } = string.Empty; // JSONB stored as string
    public string ScoringRubric { get; set; } = string.Empty; // JSONB stored as string
    public bool IsCompanySpecific { get; set; }
    public int SortOrder { get; set; }

    // Navigation properties
    public InterviewSession Session { get; set; } = null!;
}
