namespace ViecNhanh.API.ViewModels.Staff
{
    public class ReportsQueueViewModel
    {
        public string? CurrentStatus { get; set; }
        public List<ReportItemViewModel> Reports { get; set; } = new();
        public Dictionary<string, int> StatusCounts { get; set; } = new();
    }

    public class ReportItemViewModel
    {
        public ulong Id { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string TargetType { get; set; } = string.Empty;
        public ulong TargetId { get; set; }
        public string TargetPreview { get; set; } = string.Empty;
        public string ReporterName { get; set; } = string.Empty;
        public string? ReporterEmail { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = "MEDIUM";
        public DateTime CreatedAt { get; set; }
        public int EvidenceCount { get; set; }
    }

    public class ReportDetailViewModel
    {
        public ulong Id { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string TargetType { get; set; } = string.Empty;
        public ulong TargetId { get; set; }
        public string TargetPreview { get; set; } = string.Empty;
        public ulong ReporterId { get; set; }
        public string ReporterName { get; set; } = string.Empty;
        public string? ReporterEmail { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = "MEDIUM";
        public DateTime CreatedAt { get; set; }
        public List<ReportEvidenceViewModel> Evidences { get; set; } = new();
    }

    public class ReportEvidenceViewModel
    {
        public ulong Id { get; set; }
        public string EvidenceType { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
