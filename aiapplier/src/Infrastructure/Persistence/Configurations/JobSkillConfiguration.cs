using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class JobSkillConfiguration : IEntityTypeConfiguration<JobSkill>
{
    public void Configure(EntityTypeBuilder<JobSkill> builder)
    {
        builder.ToTable("job_skills");

        builder.HasKey(js => js.Id);
        builder.Property(js => js.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(js => js.JobId).HasColumnName("job_id").IsRequired();
        builder.Property(js => js.SkillName).HasColumnName("skill_name").HasMaxLength(200).IsRequired();

        builder.HasOne(js => js.Job)
            .WithMany(j => j.JobSkills)
            .HasForeignKey(js => js.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(js => js.JobId).HasDatabaseName("idx_job_skills_job");
        builder.HasIndex(js => js.SkillName).HasDatabaseName("idx_job_skills_name");
    }
}
