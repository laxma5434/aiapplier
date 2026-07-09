using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIJobCopilot.Infrastructure.Persistence.Configurations;

public class CoverLetterConfiguration : IEntityTypeConfiguration<CoverLetter>
{
    public void Configure(EntityTypeBuilder<CoverLetter> builder)
    {
        builder.ToTable("cover_letters");

        builder.HasKey(cl => cl.Id);
        builder.Property(cl => cl.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(cl => cl.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(cl => cl.ApplicationId).HasColumnName("application_id");
        builder.Property(cl => cl.JobDescription).HasColumnName("job_description").IsRequired();
        builder.Property(cl => cl.Tone).HasColumnName("tone").HasMaxLength(50).HasDefaultValue("Professional");
        builder.Property(cl => cl.LengthType).HasColumnName("length_type").HasMaxLength(50).HasDefaultValue("Short");
        builder.Property(cl => cl.GeneratedContent).HasColumnName("generated_content").IsRequired();
        builder.Property(cl => cl.EditedContent).HasColumnName("edited_content");
        builder.Property(cl => cl.CompanyName).HasColumnName("company_name").HasMaxLength(300);
        builder.Property(cl => cl.RoleTitle).HasColumnName("role_title").HasMaxLength(500);
        builder.Property(cl => cl.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
        builder.Property(cl => cl.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

        builder.HasOne(cl => cl.User)
            .WithMany(u => u.CoverLetters)
            .HasForeignKey(cl => cl.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cl => cl.Application)
            .WithMany(a => a.CoverLetters)
            .HasForeignKey(cl => cl.ApplicationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(cl => cl.UserId).HasDatabaseName("idx_cover_letters_user");
        builder.HasIndex(cl => cl.ApplicationId).HasDatabaseName("idx_cover_letters_app");
    }
}
