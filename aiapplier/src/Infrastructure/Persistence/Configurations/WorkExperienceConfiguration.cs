using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class WorkExperienceConfiguration : IEntityTypeConfiguration<WorkExperience>
{
    public void Configure(EntityTypeBuilder<WorkExperience> builder)
    {
        builder.ToTable("work_experiences");

        builder.HasKey(we => we.Id);
        builder.Property(we => we.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(we => we.ResumeVersionId).HasColumnName("resume_version_id").IsRequired();
        builder.Property(we => we.CompanyName).HasColumnName("company_name").HasMaxLength(300).IsRequired();
        builder.Property(we => we.RoleTitle).HasColumnName("role_title").HasMaxLength(300).IsRequired();
        builder.Property(we => we.StartDate).HasColumnName("start_date");
        builder.Property(we => we.EndDate).HasColumnName("end_date");
        builder.Property(we => we.IsCurrent).HasColumnName("is_current").HasDefaultValue(false);
        builder.Property(we => we.Description).HasColumnName("description");
        builder.Property(we => we.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);

        builder.HasOne(we => we.ResumeVersion)
            .WithMany(rv => rv.WorkExperiences)
            .HasForeignKey(we => we.ResumeVersionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(we => we.ResumeVersionId).HasDatabaseName("idx_work_exp_version");
    }
}
