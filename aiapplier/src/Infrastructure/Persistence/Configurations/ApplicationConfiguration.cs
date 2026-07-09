using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<Domain.Entities.Application>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Application> builder)
    {
        builder.ToTable("applications");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(a => a.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(a => a.JobId).HasColumnName("job_id");
        builder.Property(a => a.CompanyName).HasColumnName("company_name").HasMaxLength(300).IsRequired();
        builder.Property(a => a.JobTitle).HasColumnName("job_title").HasMaxLength(500).IsRequired();
        builder.Property(a => a.CurrentStage).HasColumnName("current_stage").HasMaxLength(50).HasDefaultValue("Wishlist");
        builder.Property(a => a.AppliedAt).HasColumnName("applied_at");
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

        builder.HasOne(a => a.User)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Job)
            .WithMany(j => j.Applications)
            .HasForeignKey(a => a.JobId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => a.UserId).HasDatabaseName("idx_applications_user");
        builder.HasIndex(a => new { a.UserId, a.CurrentStage }).HasDatabaseName("idx_applications_stage");
        builder.HasIndex(a => new { a.UserId, a.CompanyName }).HasDatabaseName("idx_applications_company");
        builder.HasIndex(a => new { a.UserId, a.CreatedAt }).IsDescending(false, true).HasDatabaseName("idx_applications_created");
    }
}
