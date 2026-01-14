using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("auth_login_attempts")]
[Index("Email", "CreatedAt", Name = "idx_login_attempts_email_time")]
[Index("Ip", "CreatedAt", Name = "idx_login_attempts_ip_time")]
[Index("UserId", "CreatedAt", Name = "idx_login_attempts_user_time")]
public partial class AuthLoginAttempt
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("user_id")]
    public ulong? UserId { get; set; }

    [Column("ip")]
    [StringLength(45)]
    public string Ip { get; set; } = null!;

    [Column("success")]
    public bool Success { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AuthLoginAttempts")]
    public virtual User? User { get; set; }
}
