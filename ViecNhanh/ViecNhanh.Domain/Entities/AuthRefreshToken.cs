using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("auth_refresh_tokens")]
[Index("FamilyId", Name = "idx_refresh_family")]
[Index("UserId", "ExpiresAt", Name = "idx_refresh_user")]
[Index("TokenHash", Name = "uq_refresh_token_hash", IsUnique = true)]
public partial class AuthRefreshToken
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("token_hash")]
    [StringLength(64)]
    public string TokenHash { get; set; } = null!;

    [Column("family_id")]
    public Guid FamilyId { get; set; }

    [Column("issued_at", TypeName = "datetime")]
    public DateTime IssuedAt { get; set; }

    [Column("expires_at", TypeName = "datetime")]
    public DateTime ExpiresAt { get; set; }

    [Column("revoked_at", TypeName = "datetime")]
    public DateTime? RevokedAt { get; set; }

    [Column("revoke_reason")]
    [StringLength(120)]
    public string? RevokeReason { get; set; }

    [Column("created_ip")]
    [StringLength(45)]
    public string? CreatedIp { get; set; }

    [Column("user_agent")]
    [StringLength(255)]
    public string? UserAgent { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AuthRefreshTokens")]
    public virtual User User { get; set; } = null!;
}
