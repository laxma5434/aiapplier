using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class EducationConfiguration : IEntityTypeConfiguration<Education>
{
    public void Configure(EntityTypeBuilder<Education> builder)
    {
        builder.ToTable("educations");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(e => e.ResumeVersionId).HasColumnName("resume_version_id").IsRequired();
        builder.Property(e => e.InstitutionName).HasColumnName("institution_name").HasMaxLength(300).IsRequired();
        builder.Property(e => e.Degree).HasColumnName("degree").HasMaxLength(200);
        builder.Property(e => e.FieldOfStudy).HasColumnName("field_of_study").HasMaxLength(200);
        builder.Property(e => e.StartDate).HasColumnName("start_date");
        builder.Property(e => e.EndDate).HasColumnName("end_date");
        builder.Property(e => e.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);

        builder.HasOne(e => e.ResumeVersion)
            .WithMany(rv => rv.Educations)
            .HasForeignKey(e => e.ResumeVersionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
