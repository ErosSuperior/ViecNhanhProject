using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class JobRequiredSkill : BaseEntity
{
    public long JobId { get; private set; }
    public long SkillId { get; private set; }

    // Navigation
    public Job Job { get; private set; } = null!;
    public Skill Skill { get; private set; } = null!;

    private JobRequiredSkill() : base() { }

    public JobRequiredSkill(long jobId, long skillId)
    {
        JobId = jobId;
        SkillId = skillId;
    }
}

