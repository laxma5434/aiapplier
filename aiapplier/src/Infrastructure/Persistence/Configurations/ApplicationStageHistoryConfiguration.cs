using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ApplicationStageHistoryConfiguration : IEntityTypeConfiguration<ApplicationStageHistory>
{
    public void Configure(EntityTypeBuilder<ApplicationStageHistory> builder)
    {
        builder.ToTable("application_stage_history");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(h => h.ApplicationId).HasColumnName("application_id").IsRequired();
        builder.Property(h => h.FromStage).HasColumnName("from_stage").HasMaxLength(50);
        builder.Property(h => h.ToStage).HasColumnName("to_stage").HasMaxLength(50).IsRequired();
        builder.Property(h => h.TransitionedAt).HasColumnName("transitioned_at").HasDefaultValueSql("NOW()");

        builder.HasOne(h => h.Application)
            .WithMany(a => a.StageHistory)
            .HasForeignKey(h => h.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(h => new { h.ApplicationId, h.TransitionedAt }).HasDatabaseName("idx_stage_history_app");
    }
}
