using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class CertificationConfiguration : IEntityTypeConfiguration<Certification>
{
    public void Configure(EntityTypeBuilder<Certification> builder)
    {
        builder.ToTable("certifications");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(c => c.ResumeVersionId).HasColumnName("resume_version_id").IsRequired();
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(300).IsRequired();
        builder.Property(c => c.Issuer).HasColumnName("issuer").HasMaxLength(300);
        builder.Property(c => c.IssueDate).HasColumnName("issue_date");
        builder.Property(c => c.ExpiryDate).HasColumnName("expiry_date");
        builder.Property(c => c.CredentialUrl).HasColumnName("credential_url").HasMaxLength(500);

        builder.HasOne(c => c.ResumeVersion)
            .WithMany(rv => rv.Certifications)
            .HasForeignKey(c => c.ResumeVersionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
