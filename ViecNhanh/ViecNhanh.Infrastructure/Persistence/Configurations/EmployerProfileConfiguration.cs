using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class EmployerProfileConfiguration : IEntityTypeConfiguration<EmployerProfile>
{
    public void Configure(EntityTypeBuilder<EmployerProfile> builder)
    {
        builder.ToTable("employer_profiles");

        builder.HasKey(p => p.UserId);
        builder.Property(p => p.UserId).HasColumnName("user_id");

        builder.Property(p => p.EmployerLegalType)
            .HasColumnName("employer_legal_type")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.BusinessName)
            .HasColumnName("business_name")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(p => p.BusinessType)
            .HasColumnName("business_type")
            .HasMaxLength(80);

        builder.Property(p => p.BusinessPhone)
            .HasColumnName("business_phone")
            .HasMaxLength(30);

        builder.Property(p => p.BusinessEmail)
            .HasColumnName("business_email")
            .HasMaxLength(255);

        builder.Property(p => p.TaxCodeHash)
            .HasColumnName("tax_code_hash")
            .HasColumnType("CHAR(64)");

        builder.Property(p => p.TaxCodeMasked)
            .HasColumnName("tax_code_masked")
            .HasMaxLength(30);

        builder.Property(p => p.BusinessRegNoHash)
            .HasColumnName("business_reg_no_hash")
            .HasColumnType("CHAR(64)");

        builder.Property(p => p.BusinessRegNoMasked)
            .HasColumnName("business_reg_no_masked")
            .HasMaxLength(30);

        builder.Property(p => p.AddressText)
            .HasColumnName("address_text")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(p => p.VerificationStatus)
            .HasColumnName("verification_status")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("UNVERIFIED");

        builder.Property(p => p.VerifiedBadge)
            .HasColumnName("verified_badge")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(p => p.VerifiedAt).HasColumnName("verified_at");
        builder.Property(p => p.VerifiedBy).HasColumnName("verified_by");

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        // Indexes
        builder.HasIndex(p => p.EmployerLegalType).HasDatabaseName("idx_emp_legal_type");
        builder.HasIndex(p => p.VerificationStatus).HasDatabaseName("idx_emp_verify_status");

        // Relationships
        builder.HasOne(p => p.User)
            .WithOne(u => u.EmployerProfile)
            .HasForeignKey<EmployerProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Representatives)
            .WithOne(r => r.Employer)
            .HasForeignKey(r => r.EmployerUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Documents)
            .WithOne(d => d.Employer)
            .HasForeignKey(d => d.EmployerUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

