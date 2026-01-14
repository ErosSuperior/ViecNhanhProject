using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[PrimaryKey("JobId", "SkillId")]
[Table("job_required_skills")]
[Index("SkillId", Name = "idx_job_req_skill")]
public partial class JobRequiredSkill
{
    [Key]
    [Column("job_id")]
    public ulong JobId { get; set; }

    [Key]
    [Column("skill_id")]
    public ulong SkillId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobRequiredSkills")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("SkillId")]
    [InverseProperty("JobRequiredSkills")]
    public virtual Skill Skill { get; set; } = null!;
}
