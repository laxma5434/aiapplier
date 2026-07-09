using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class InterviewQuestionConfiguration : IEntityTypeConfiguration<InterviewQuestion>
{
    public void Configure(EntityTypeBuilder<InterviewQuestion> builder)
    {
        builder.ToTable("interview_questions");

        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(q => q.SessionId).HasColumnName("session_id").IsRequired();
        builder.Property(q => q.QuestionType).HasColumnName("question_type").HasMaxLength(50).IsRequired();
        builder.Property(q => q.QuestionText).HasColumnName("question_text").IsRequired();
        builder.Property(q => q.IdealAnswerOutline).HasColumnName("ideal_answer_outline").HasColumnType("jsonb").IsRequired();
        builder.Property(q => q.ScoringRubric).HasColumnName("scoring_rubric").HasColumnType("jsonb").IsRequired();
        builder.Property(q => q.IsCompanySpecific).HasColumnName("is_company_specific").HasDefaultValue(false);
        builder.Property(q => q.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);

        builder.HasOne(q => q.Session)
            .WithMany(s => s.Questions)
            .HasForeignKey(q => q.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(q => q.SessionId).HasDatabaseName("idx_interview_questions_session");
    }
}
