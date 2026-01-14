using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("employer_representatives")]
[Index("VerifiedBy", Name = "fk_emp_rep_verified_by")]
[Index("EmployerUserId", Name = "idx_emp_rep_employer")]
[Index("VerificationStatus", Name = "idx_emp_rep_status")]
[Index("CccdHash", Name = "uq_emp_rep_cccd_hash", IsUnique = true)]
public partial class EmployerRepresentative
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("employer_user_id")]
    public ulong EmployerUserId { get; set; }

    [Column("full_name")]
    [StringLength(120)]
    public string FullName { get; set; } = null!;

    [Column("position_title")]
    [StringLength(80)]
    public string? PositionTitle { get; set; }

    [Column("phone")]
    [StringLength(30)]
    public string? Phone { get; set; }

    [Column("email")]
    [StringLength(255)]
    public string? Email { get; set; }

    [Column("cccd_hash")]
    [StringLength(64)]
    public string CccdHash { get; set; } = null!;

    [Column("cccd_masked")]
    [StringLength(20)]
    public string CccdMasked { get; set; } = null!;

    [Column("verification_status")]
    [StringLength(20)]
    public string VerificationStatus { get; set; } = null!;

    [Column("verified_at", TypeName = "datetime")]
    public DateTime? VerifiedAt { get; set; }

    [Column("verified_by")]
    public ulong? VerifiedBy { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("EmployerUserId")]
    [InverseProperty("EmployerRepresentativeEmployerUsers")]
    public virtual User EmployerUser { get; set; } = null!;

    [ForeignKey("VerifiedBy")]
    [InverseProperty("EmployerRepresentativeVerifiedByNavigations")]
    public virtual User? VerifiedByNavigation { get; set; }
}
