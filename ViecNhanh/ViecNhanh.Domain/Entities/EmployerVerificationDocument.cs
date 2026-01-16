using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("employer_verification_documents")]
[Index("EmployerUserId", Name = "idx_emp_docs_employer")]
public partial class EmployerVerificationDocument
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("employer_user_id")]
    public ulong EmployerUserId { get; set; }

    [Column("document_type")]
    [StringLength(40)]
    public string DocumentType { get; set; } = null!;

    [Column("file_url")]
    [StringLength(800)]
    public string FileUrl { get; set; } = null!;

    [Column("note")]
    [StringLength(255)]
    public string? Note { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("EmployerUserId")]
    [InverseProperty("EmployerVerificationDocuments")]
    public virtual User EmployerUser { get; set; } = null!;
}
