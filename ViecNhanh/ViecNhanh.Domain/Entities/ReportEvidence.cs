using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class ReportEvidence : BaseEntity
{
    public long ReportId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string? Note { get; private set; }

    // Navigation
    public Report Report { get; private set; } = null!;

    private ReportEvidence() : base() { }

    public ReportEvidence(long reportId, string url, string? note = null)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL is required", nameof(url));

        ReportId = reportId;
        Url = url;
        Note = note;
    }
}

