using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("device_tokens")]
[Index("UserId", "IsActive", Name = "idx_device_user")]
[Index("Token", Name = "uq_device_token", IsUnique = true)]
public partial class DeviceToken
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("platform")]
    [StringLength(10)]
    public string Platform { get; set; } = null!;

    [Column("token")]
    [StringLength(512)]
    public string Token { get; set; } = null!;

    [Required]
    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("last_seen_at", TypeName = "datetime")]
    public DateTime? LastSeenAt { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("DeviceTokens")]
    public virtual User User { get; set; } = null!;
}
