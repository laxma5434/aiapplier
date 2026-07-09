using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ResumeConfiguration : IEntityTypeConfiguration<Resume>
{
    public void Configure(EntityTypeBuilder<Resume> builder)
    {
        builder.ToTable("resumes");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(r => r.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(r => r.FileName).HasColumnName("file_name").HasMaxLength(255).IsRequired();
        builder.Property(r => r.BlobUrl).HasColumnName("blob_url").HasMaxLength(500).IsRequired();
        builder.Property(r => r.FileSizeBytes).HasColumnName("file_size_bytes").IsRequired();
        builder.Property(r => r.ContentType).HasColumnName("content_type").HasMaxLength(100).IsRequired();
        builder.Property(r => r.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(r => r.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

        builder.HasOne(r => r.User)
            .WithMany(u => u.Resumes)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.UserId).HasDatabaseName("idx_resumes_user");
        builder.HasIndex(r => new { r.UserId, r.IsActive }).HasDatabaseName("idx_resumes_active");
    }
}
