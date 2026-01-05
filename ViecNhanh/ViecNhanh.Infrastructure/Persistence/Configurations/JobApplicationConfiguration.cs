using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable("applications");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");

        builder.Property(a => a.JobId).HasColumnName("job_id").IsRequired();
        builder.Property(a => a.SeekerId).HasColumnName("seeker_id").IsRequired();

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("PENDING");

        builder.Property(a => a.AppliedAt)
            .HasColumnName("applied_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(a => a.SeekerNote)
            .HasColumnName("seeker_note")
            .HasMaxLength(500);

        builder.Property(a => a.EmployerNote)
            .HasColumnName("employer_note")
            .HasMaxLength(500);

        builder.Property(a => a.AcceptedAt).HasColumnName("accepted_at");
        builder.Property(a => a.RejectedAt).HasColumnName("rejected_at");
        builder.Property(a => a.CancelledAt).HasColumnName("cancelled_at");
        builder.Property(a => a.CompletedAt).HasColumnName("completed_at");

        builder.Property(a => a.SeekerNameSnapshot)
            .HasColumnName("seeker_name_snapshot")
            .HasMaxLength(120);

        builder.Property(a => a.SeekerPhoneSnapshot)
            .HasColumnName("seeker_phone_snapshot")
            .HasMaxLength(30);

        // Indexes
        builder.HasIndex(a => new { a.JobId, a.SeekerId })
            .IsUnique()
            .HasDatabaseName("uq_app_job_seeker");

        builder.HasIndex(a => new { a.JobId, a.Status, a.AppliedAt })
            .HasDatabaseName("idx_app_job_status");

        builder.HasIndex(a => new { a.SeekerId, a.AppliedAt })
            .HasDatabaseName("idx_app_seeker");

        // Relationships
        builder.HasOne(a => a.Job)
            .WithMany(j => j.Applications)
            .HasForeignKey(a => a.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Seeker)
            .WithMany()
            .HasForeignKey(a => a.SeekerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Reviews)
            .WithOne()
            .HasForeignKey("job_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

