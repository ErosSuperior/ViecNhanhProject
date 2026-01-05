using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("jobs");

        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).HasColumnName("id");

        builder.Property(j => j.EmployerId).HasColumnName("employer_id").IsRequired();
        builder.Property(j => j.CategoryId).HasColumnName("category_id");

        builder.Property(j => j.Title)
            .HasColumnName("title")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(j => j.Description)
            .HasColumnName("description")
            .HasColumnType("TEXT")
            .IsRequired();

        builder.Property(j => j.PositionsAvailable)
            .HasColumnName("positions_available")
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(j => j.PositionsFilled)
            .HasColumnName("positions_filled")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(j => j.JobType)
            .HasColumnName("job_type")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(j => j.ShiftStart).HasColumnName("shift_start");
        builder.Property(j => j.ShiftEnd).HasColumnName("shift_end");

        builder.Property(j => j.IsFlashJob)
            .HasColumnName("is_flash_job")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(j => j.FlashDeadlineAt).HasColumnName("flash_deadline_at");

        builder.Property(j => j.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("OPEN");

        builder.Property(j => j.ModerationStatus)
            .HasColumnName("moderation_status")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("NORMAL");

        builder.Property(j => j.IsScamSuspected)
            .HasColumnName("is_scam_suspected")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(j => j.AddressText)
            .HasColumnName("address_text")
            .HasMaxLength(255);

        builder.Property(j => j.EmployerVerified)
            .HasColumnName("employer_verified")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(j => j.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(j => j.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(j => j.ExpiresAt).HasColumnName("expires_at");
        builder.Property(j => j.DeletedAt).HasColumnName("deleted_at");

        // Indexes
        builder.HasIndex(j => j.EmployerId).HasDatabaseName("idx_jobs_employer");
        builder.HasIndex(j => j.CategoryId).HasDatabaseName("idx_jobs_category");
        builder.HasIndex(j => new { j.Status, j.IsFlashJob, j.CreatedAt })
            .HasDatabaseName("idx_jobs_status_flash");
        builder.HasIndex(j => new { j.ModerationStatus, j.IsScamSuspected, j.CreatedAt })
            .HasDatabaseName("idx_jobs_moderation");
        builder.HasIndex(j => j.EmployerVerified).HasDatabaseName("idx_jobs_verified");
        builder.HasIndex(j => j.DeletedAt).HasDatabaseName("idx_jobs_deleted");

        // Relationships
        builder.HasOne(j => j.Employer)
            .WithMany()
            .HasForeignKey(j => j.EmployerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(j => j.Category)
            .WithMany()
            .HasForeignKey(j => j.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(j => j.RequiredSkills)
            .WithOne(s => s.Job)
            .HasForeignKey(s => s.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(j => j.Media)
            .WithOne(m => m.Job)
            .HasForeignKey(m => m.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(j => j.Applications)
            .WithOne(a => a.Job)
            .HasForeignKey(a => a.JobId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

