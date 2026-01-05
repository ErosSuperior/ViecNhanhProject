using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class TrustScoreCacheConfiguration : IEntityTypeConfiguration<TrustScoreCache>
{
    public void Configure(EntityTypeBuilder<TrustScoreCache> builder)
    {
        builder.ToTable("trust_score_cache");

        builder.HasKey(t => t.UserId);
        builder.Property(t => t.UserId).HasColumnName("user_id");

        builder.Property(t => t.Role)
            .HasColumnName("role")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.TotalReviews)
            .HasColumnName("total_reviews")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.AverageRating)
            .HasColumnName("average_rating")
            .HasPrecision(3, 2);

        builder.Property(t => t.CompletedJobs)
            .HasColumnName("completed_jobs")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.CancelledJobs)
            .HasColumnName("cancelled_jobs")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.NoShowCount)
            .HasColumnName("no_show_count")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.TrustScore)
            .HasColumnName("trust_score")
            .HasPrecision(5, 2)
            .IsRequired()
            .HasDefaultValue(50.00);

        builder.Property(t => t.TrustLevel)
            .HasColumnName("trust_level")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("NEUTRAL");

        builder.Property(t => t.HasVerifiedBadge)
            .HasColumnName("has_verified_badge")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.IsFlagged)
            .HasColumnName("is_flagged")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.LastCalculatedAt)
            .HasColumnName("last_calculated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        // Indexes
        builder.HasIndex(t => new { t.Role, t.TrustScore })
            .IsDescending(false, true)
            .HasDatabaseName("idx_trust_role_score");

        builder.HasIndex(t => new { t.TrustLevel, t.TrustScore })
            .IsDescending(false, true)
            .HasDatabaseName("idx_trust_level");

        // Relationship
        builder.HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

