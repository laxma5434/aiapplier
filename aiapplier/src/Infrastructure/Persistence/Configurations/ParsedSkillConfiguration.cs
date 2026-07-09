using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ParsedSkillConfiguration : IEntityTypeConfiguration<ParsedSkill>
{
    public void Configure(EntityTypeBuilder<ParsedSkill> builder)
    {
        builder.ToTable("parsed_skills");

        builder.HasKey(ps => ps.Id);
        builder.Property(ps => ps.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(ps => ps.ResumeVersionId).HasColumnName("resume_version_id").IsRequired();
        builder.Property(ps => ps.SkillName).HasColumnName("skill_name").HasMaxLength(200).IsRequired();
        builder.Property(ps => ps.Category).HasColumnName("category").HasMaxLength(100);
        builder.Property(ps => ps.ProficiencyLevel).HasColumnName("proficiency_level").HasMaxLength(50);

        builder.HasOne(ps => ps.ResumeVersion)
            .WithMany(rv => rv.ParsedSkills)
            .HasForeignKey(ps => ps.ResumeVersionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ps => ps.ResumeVersionId).HasDatabaseName("idx_parsed_skills_version");
    }
}
