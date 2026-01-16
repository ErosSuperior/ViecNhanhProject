using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("auth_otps")]
[Index("ToValue", "Purpose", "ExpiresAt", Name = "idx_otp_to_purpose")]
[Index("UserId", "Purpose", "ExpiresAt", Name = "idx_otp_user")]
public partial class AuthOtp
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong? UserId { get; set; }

    [Column("channel")]
    [StringLength(10)]
    public string Channel { get; set; } = null!;

    [Column("purpose")]
    [StringLength(20)]
    public string Purpose { get; set; } = null!;

    [Column("to_value")]
    public string ToValue { get; set; } = null!;

    [Column("otp_hash")]
    [StringLength(64)]
    public string OtpHash { get; set; } = null!;

    [Column("expires_at", TypeName = "datetime")]
    public DateTime ExpiresAt { get; set; }

    [Column("consumed_at", TypeName = "datetime")]
    public DateTime? ConsumedAt { get; set; }

    [Column("attempts")]
    public int Attempts { get; set; }

    [Column("max_attempts")]
    public int MaxAttempts { get; set; }

    [Column("created_ip")]
    [StringLength(45)]
    public string? CreatedIp { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AuthOtps")]
    public virtual User? User { get; set; }
}
