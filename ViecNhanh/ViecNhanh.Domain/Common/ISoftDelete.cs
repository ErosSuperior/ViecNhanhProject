namespace ViecNhanh.Domain.Common;

public interface ISoftDelete
{
    DateTime? DeletedAt { get; }
    bool IsDeleted => DeletedAt.HasValue;
    void Delete();
    void Restore();
}

