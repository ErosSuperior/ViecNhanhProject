using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.Phone)
            .HasColumnName("phone")
            .HasMaxLength(30);

        builder.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.Role)
            .HasColumnName("role")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(u => u.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("ACTIVE");

        builder.Property(u => u.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(120);

        builder.Property(u => u.AvatarUrl)
            .HasColumnName("avatar_url")
            .HasMaxLength(500);

        builder.Property(u => u.EmailVerified)
            .HasColumnName("email_verified")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.PhoneVerified)
            .HasColumnName("phone_verified")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.VerifiedBadge)
            .HasColumnName("verified_badge")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.VerifiedAt)
            .HasColumnName("verified_at");

        builder.Property(u => u.LastLoginAt)
            .HasColumnName("last_login_at");

        builder.Property(u => u.LastLoginIp)
            .HasColumnName("last_login_ip")
            .HasMaxLength(45);

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(u => u.DeletedAt)
            .HasColumnName("deleted_at");

        // Indexes
        builder.HasIndex(u => u.Email).IsUnique().HasDatabaseName("uq_users_email");
        builder.HasIndex(u => u.Phone).IsUnique().HasDatabaseName("uq_users_phone");
        builder.HasIndex(u => u.Role).HasDatabaseName("idx_users_role");
        builder.HasIndex(u => u.Status).HasDatabaseName("idx_users_status");
        builder.HasIndex(u => u.DeletedAt).HasDatabaseName("idx_users_deleted");

        // Relationships
        builder.HasOne(u => u.Handle)
            .WithOne(h => h.User)
            .HasForeignKey<UserHandle>(h => h.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.JobSeekerProfile)
            .WithOne(p => p.User)
            .HasForeignKey<JobSeekerProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.EmployerProfile)
            .WithOne(p => p.User)
            .HasForeignKey<EmployerProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

