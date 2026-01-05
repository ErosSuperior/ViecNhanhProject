using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("subscriptions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(s => s.PlanId).HasColumnName("plan_id").IsRequired();

        builder.Property(s => s.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("ACTIVE");

        builder.Property(s => s.StartAt).HasColumnName("start_at").IsRequired();
        builder.Property(s => s.EndAt).HasColumnName("end_at").IsRequired();

        builder.Property(s => s.AutoRenew)
            .HasColumnName("auto_renew")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(s => s.CancelledAt).HasColumnName("cancelled_at");

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(s => s.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        // Indexes
        builder.HasIndex(s => new { s.UserId, s.Status, s.EndAt })
            .HasDatabaseName("idx_sub_user_status");
        builder.HasIndex(s => s.PlanId).HasDatabaseName("idx_sub_plan");

        // Relationships
        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Plan)
            .WithMany(p => p.Subscriptions)
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Usages)
            .WithOne(u => u.Subscription)
            .HasForeignKey(u => u.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

