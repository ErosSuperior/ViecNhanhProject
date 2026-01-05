using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class JobMedia : BaseEntity
{
    public long JobId { get; private set; }
    public MediaType MediaType { get; private set; }
    public string Url { get; private set; } = string.Empty;

    // Navigation
    public Job Job { get; private set; } = null!;

    private JobMedia() : base() { }

    public JobMedia(long jobId, MediaType mediaType, string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL is required", nameof(url));

        JobId = jobId;
        MediaType = mediaType;
        Url = url;
    }
}

