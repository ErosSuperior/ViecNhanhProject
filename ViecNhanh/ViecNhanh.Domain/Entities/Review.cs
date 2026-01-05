using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class Review : BaseEntity
{
    public long JobId { get; private set; }
    public long FromUserId { get; private set; }
    public long ToUserId { get; private set; }
    
    public byte Rating { get; private set; } // 1-5
    public string? Comment { get; private set; }

    // Navigation
    public Job Job { get; private set; } = null!;
    public User FromUser { get; private set; } = null!;
    public User ToUser { get; private set; } = null!;

    private Review() : base() { }

    public Review(long jobId, long fromUserId, long toUserId, byte rating, string? comment = null)
    {
        if (fromUserId == toUserId)
            throw new ArgumentException("Cannot review yourself");
        
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5", nameof(rating));
        
        if (comment != null && comment.Length > 1000)
            throw new ArgumentException("Comment cannot exceed 1000 characters", nameof(comment));

        JobId = jobId;
        FromUserId = fromUserId;
        ToUserId = toUserId;
        Rating = rating;
        Comment = comment;
    }
}

