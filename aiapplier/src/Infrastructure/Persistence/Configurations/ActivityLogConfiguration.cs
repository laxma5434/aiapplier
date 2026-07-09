using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.ToTable("activity_logs");

        builder.HasKey(al => al.Id);
        builder.Property(al => al.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(al => al.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(al => al.Action).HasColumnName("action").HasMaxLength(100).IsRequired();
        builder.Property(al => al.ResourceType).HasColumnName("resource_type").HasMaxLength(100).IsRequired();
        builder.Property(al => al.ResourceId).HasColumnName("resource_id");
        builder.Property(al => al.ResourceName).HasColumnName("resource_name").HasMaxLength(500);
        builder.Property(al => al.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        builder.Property(al => al.IpAddress).HasColumnName("ip_address");
        builder.Property(al => al.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

        builder.HasOne(al => al.User)
            .WithMany(u => u.ActivityLogs)
            .HasForeignKey(al => al.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(al => new { al.UserId, al.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("idx_activity_logs_user");

        builder.HasIndex(al => new { al.Action, al.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("idx_activity_logs_audit");
    }
}
