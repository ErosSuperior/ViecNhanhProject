using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace ViecNhanh.Domain.Entities;

[Table("employer_profiles")]
[Index("VerifiedBy", Name = "fk_emp_verified_by")]
[Index("EmployerLegalType", Name = "idx_emp_legal_type")]
[Index("VerificationStatus", Name = "idx_emp_verify_status")]
public partial class EmployerProfile
{
    [Key]
    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("employer_legal_type")]
    [StringLength(20)]
    public string EmployerLegalType { get; set; } = null!;

    [Column("business_name")]
    [StringLength(180)]
    public string BusinessName { get; set; } = null!;

    [Column("business_type")]
    [StringLength(80)]
    public string? BusinessType { get; set; }

    [Column("business_phone")]
    [StringLength(30)]
    public string? BusinessPhone { get; set; }

    [Column("business_email")]
    [StringLength(255)]
    public string? BusinessEmail { get; set; }

    [Column("tax_code_hash")]
    [StringLength(64)]
    public string? TaxCodeHash { get; set; }

    [Column("tax_code_masked")]
    [StringLength(30)]
    public string? TaxCodeMasked { get; set; }

    [Column("business_reg_no_hash")]
    [StringLength(64)]
    public string? BusinessRegNoHash { get; set; }

    [Column("business_reg_no_masked")]
    [StringLength(30)]
    public string? BusinessRegNoMasked { get; set; }

    [Column("address_text")]
    [StringLength(255)]
    public string AddressText { get; set; } = null!;

    [Column("business_location")]
    public Point BusinessLocation { get; set; } = null!;

    [Column("verification_status")]
    [StringLength(20)]
    public string VerificationStatus { get; set; } = null!;

    [Column("verified_badge")]
    public bool VerifiedBadge { get; set; }

    [Column("verified_at", TypeName = "datetime")]
    public DateTime? VerifiedAt { get; set; }

    [Column("verified_by")]
    public ulong? VerifiedBy { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("EmployerProfileUser")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("VerifiedBy")]
    [InverseProperty("EmployerProfileVerifiedByNavigations")]
    public virtual User? VerifiedByNavigation { get; set; }
}
