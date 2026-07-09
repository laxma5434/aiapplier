using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("jobs");

        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(j => j.ExternalId).HasColumnName("external_id").HasMaxLength(500);
        builder.Property(j => j.Source).HasColumnName("source").HasMaxLength(100).IsRequired();
        builder.Property(j => j.SourceUrl).HasColumnName("source_url").HasMaxLength(1000);
        builder.Property(j => j.Title).HasColumnName("title").HasMaxLength(500).IsRequired();
        builder.Property(j => j.CompanyId).HasColumnName("company_id");
        builder.Property(j => j.CompanyName).HasColumnName("company_name").HasMaxLength(300).IsRequired();
        builder.Property(j => j.Location).HasColumnName("location").HasMaxLength(300);
        builder.Property(j => j.WorkMode).HasColumnName("work_mode").HasMaxLength(50);
        builder.Property(j => j.JobType).HasColumnName("job_type").HasMaxLength(50);
        builder.Property(j => j.ExperienceLevel).HasColumnName("experience_level").HasMaxLength(50);
        builder.Property(j => j.SalaryMin).HasColumnName("salary_min").HasColumnType("decimal(12,2)");
        builder.Property(j => j.SalaryMax).HasColumnName("salary_max").HasColumnType("decimal(12,2)");
        builder.Property(j => j.SalaryCurrency).HasColumnName("salary_currency").HasMaxLength(10);
        builder.Property(j => j.Description).HasColumnName("description").IsRequired();
        builder.Property(j => j.PostedAt).HasColumnName("posted_at");
        builder.Property(j => j.Embedding).HasColumnName("embedding").HasColumnType("vector(1536)");
        builder.Property(j => j.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

        builder.HasOne(j => j.Company)
            .WithMany(c => c.Jobs)
            .HasForeignKey(j => j.CompanyId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(j => new { j.Source, j.ExternalId }).HasDatabaseName("idx_jobs_source");
        builder.HasIndex(j => j.CompanyId).HasDatabaseName("idx_jobs_company");
        builder.HasIndex(j => j.PostedAt).IsDescending().HasDatabaseName("idx_jobs_posted");

        // IVFFlat index for vector cosine similarity search
        builder.HasIndex(j => j.Embedding)
            .HasMethod("ivfflat")
            .HasOperators("vector_cosine_ops")
            .HasDatabaseName("idx_jobs_embedding");

        // Full-text search index on title and description
        builder.HasIndex(j => new { j.Title, j.Description })
            .HasMethod("gin")
            .HasDatabaseName("idx_jobs_search")
            .IsTsVectorExpressionIndex("english");
    }
}
