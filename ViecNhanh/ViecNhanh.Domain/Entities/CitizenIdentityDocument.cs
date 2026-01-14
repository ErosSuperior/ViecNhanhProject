using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("citizen_identity_documents")]
[Index("CitizenIdentityId", Name = "idx_cccd_docs_identity")]
public partial class CitizenIdentityDocument
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("citizen_identity_id")]
    public ulong CitizenIdentityId { get; set; }

    [Column("document_type")]
    [StringLength(30)]
    public string DocumentType { get; set; } = null!;

    [Column("file_url")]
    [StringLength(800)]
    public string FileUrl { get; set; } = null!;

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("CitizenIdentityId")]
    [InverseProperty("CitizenIdentityDocuments")]
    public virtual CitizenIdentity CitizenIdentity { get; set; } = null!;
}
