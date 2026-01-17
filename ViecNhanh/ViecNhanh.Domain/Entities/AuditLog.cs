using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("audit_logs")]
[Index("ActorUserId", "CreatedAt", Name = "idx_audit_actor")]
[Index("EntityType", "EntityId", "CreatedAt", Name = "idx_audit_entity")]
public partial class AuditLog
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("actor_user_id")]
    public ulong? ActorUserId { get; set; }

    [Column("actor_role")]
    [StringLength(20)]
    public string? ActorRole { get; set; }

    [Column("action")]
    [StringLength(80)]
    public string Action { get; set; } = null!;

    [Column("entity_type")]
    [StringLength(30)]
    public string EntityType { get; set; } = null!;

    [Column("entity_id")]
    public ulong? EntityId { get; set; }

    [Column("ip")]
    [StringLength(45)]
    public string? Ip { get; set; }

    [Column("user_agent")]
    [StringLength(255)]
    public string? UserAgent { get; set; }

    [Column("metadata_json", TypeName = "text")]
    public string? MetadataJson { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ActorUserId")]
    [InverseProperty("AuditLogs")]
    public virtual User? ActorUser { get; set; }
}
