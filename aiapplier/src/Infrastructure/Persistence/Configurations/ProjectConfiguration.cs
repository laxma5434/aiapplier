using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(p => p.ResumeVersionId).HasColumnName("resume_version_id").IsRequired();
        builder.Property(p => p.ProjectName).HasColumnName("project_name").HasMaxLength(300).IsRequired();
        builder.Property(p => p.Description).HasColumnName("description");
        builder.Property(p => p.Technologies).HasColumnName("technologies");
        builder.Property(p => p.Urls).HasColumnName("urls");
        builder.Property(p => p.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);

        builder.HasOne(p => p.ResumeVersion)
            .WithMany(rv => rv.Projects)
            .HasForeignKey(p => p.ResumeVersionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
