using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class InterviewSessionConfiguration : IEntityTypeConfiguration<InterviewSession>
{
    public void Configure(EntityTypeBuilder<InterviewSession> builder)
    {
        builder.ToTable("interview_sessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(s => s.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(s => s.ApplicationId).HasColumnName("application_id");
        builder.Property(s => s.JobDescription).HasColumnName("job_description").IsRequired();
        builder.Property(s => s.CompanyName).HasColumnName("company_name").HasMaxLength(300);
        builder.Property(s => s.Difficulty).HasColumnName("difficulty").HasMaxLength(50).HasDefaultValue("Medium");
        builder.Property(s => s.QuestionCount).HasColumnName("question_count").HasDefaultValue(10);
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

        builder.HasOne(s => s.User)
            .WithMany(u => u.InterviewSessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Application)
            .WithMany(a => a.InterviewSessions)
            .HasForeignKey(s => s.ApplicationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => s.UserId).HasDatabaseName("idx_interview_sessions_user");
    }
}
