using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ResumeVersionConfiguration : IEntityTypeConfiguration<ResumeVersion>
{
    public void Configure(EntityTypeBuilder<ResumeVersion> builder)
    {
        builder.ToTable("resume_versions");

        builder.HasKey(rv => rv.Id);
        builder.Property(rv => rv.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(rv => rv.ResumeId).HasColumnName("resume_id").IsRequired();
        builder.Property(rv => rv.VersionNumber).HasColumnName("version_number").IsRequired();
        builder.Property(rv => rv.RawText).HasColumnName("raw_text");
        builder.Property(rv => rv.ContactInfo).HasColumnName("contact_info").HasColumnType("jsonb");
        builder.Property(rv => rv.AtsScore).HasColumnName("ats_score");
        builder.Property(rv => rv.ParsingStatus).HasColumnName("parsing_status").HasMaxLength(50).HasDefaultValue("pending");
        builder.Property(rv => rv.FailedSections).HasColumnName("failed_sections");
        builder.Property(rv => rv.Embedding).HasColumnName("embedding").HasColumnType("vector(1536)");
        builder.Property(rv => rv.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

        builder.HasOne(rv => rv.Resume)
            .WithMany(r => r.Versions)
            .HasForeignKey(rv => rv.ResumeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(rv => new { rv.ResumeId, rv.VersionNumber })
            .IsDescending(false, true)
            .HasDatabaseName("idx_resume_versions_resume");

        // IVFFlat index for vector cosine similarity search
        builder.HasIndex(rv => rv.Embedding)
            .HasMethod("ivfflat")
            .HasOperators("vector_cosine_ops")
            .HasDatabaseName("idx_resume_versions_embedding");
    }
}
