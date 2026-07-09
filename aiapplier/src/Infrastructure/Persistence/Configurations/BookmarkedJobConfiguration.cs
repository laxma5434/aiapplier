using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class BookmarkedJobConfiguration : IEntityTypeConfiguration<BookmarkedJob>
{
    public void Configure(EntityTypeBuilder<BookmarkedJob> builder)
    {
        builder.ToTable("bookmarked_jobs");

        builder.HasKey(bj => new { bj.UserId, bj.JobId });
        builder.Property(bj => bj.UserId).HasColumnName("user_id");
        builder.Property(bj => bj.JobId).HasColumnName("job_id");
        builder.Property(bj => bj.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

        builder.HasOne(bj => bj.User)
            .WithMany(u => u.BookmarkedJobs)
            .HasForeignKey(bj => bj.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bj => bj.Job)
            .WithMany(j => j.BookmarkedJobs)
            .HasForeignKey(bj => bj.JobId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
