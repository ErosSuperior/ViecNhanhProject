using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("citizen_identities")]
[Index("VerifiedBy", Name = "fk_cccd_verified_by")]
[Index("CccdHash", Name = "uq_cccd_hash", IsUnique = true)]
[Index("UserId", Name = "uq_cccd_user", IsUnique = true)]
public partial class CitizenIdentity
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("full_name")]
    [StringLength(120)]
    public string FullName { get; set; } = null!;

    [Column("date_of_birth")]
    public DateOnly DateOfBirth { get; set; }

    [Column("gender")]
    [StringLength(10)]
    public string Gender { get; set; } = null!;

    [Column("nationality")]
    [StringLength(50)]
    public string Nationality { get; set; } = null!;

    [Column("cccd_hash")]
    [StringLength(64)]
    public string CccdHash { get; set; } = null!;

    [Column("cccd_masked")]
    [StringLength(20)]
    public string CccdMasked { get; set; } = null!;

    [Column("place_of_origin")]
    [StringLength(255)]
    public string PlaceOfOrigin { get; set; } = null!;

    [Column("place_of_residence")]
    [StringLength(255)]
    public string PlaceOfResidence { get; set; } = null!;

    [Column("issue_date")]
    public DateOnly IssueDate { get; set; }

    [Column("issue_place")]
    [StringLength(120)]
    public string IssuePlace { get; set; } = null!;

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

    [InverseProperty("CitizenIdentity")]
    public virtual ICollection<CitizenIdentityDocument> CitizenIdentityDocuments { get; set; } = new List<CitizenIdentityDocument>();

    [ForeignKey("UserId")]
    [InverseProperty("CitizenIdentityUser")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("VerifiedBy")]
    [InverseProperty("CitizenIdentityVerifiedByNavigations")]
    public virtual User? VerifiedByNavigation { get; set; }
}
