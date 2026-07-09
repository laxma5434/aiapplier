using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class SettingsConfiguration : IEntityTypeConfiguration<Settings>
{
    public void Configure(EntityTypeBuilder<Settings> builder)
    {
        builder.ToTable("settings");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(s => s.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(s => s.Theme).HasColumnName("theme").HasMaxLength(20).HasDefaultValue("system");
        builder.Property(s => s.NotificationInterviewReminders).HasColumnName("notification_interview_reminders").HasDefaultValue(true);
        builder.Property(s => s.NotificationFollowupReminders).HasColumnName("notification_followup_reminders").HasDefaultValue(true);
        builder.Property(s => s.NotificationResumeReminders).HasColumnName("notification_resume_reminders").HasDefaultValue(true);
        builder.Property(s => s.NotificationWeeklySummary).HasColumnName("notification_weekly_summary").HasDefaultValue(true);
        builder.Property(s => s.WeeklySummaryDay).HasColumnName("weekly_summary_day").HasDefaultValue(1);
        builder.Property(s => s.WeeklySummaryHour).HasColumnName("weekly_summary_hour").HasDefaultValue(9);
        builder.Property(s => s.Timezone).HasColumnName("timezone").HasMaxLength(100).HasDefaultValue("UTC");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

        builder.HasOne(s => s.User)
            .WithOne(u => u.Settings)
            .HasForeignKey<Settings>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.UserId).IsUnique();
    }
}
