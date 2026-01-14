namespace ViecNhanh.API.ViewModels.Applications
{
    public class QuickApplyViewModel
    {
        public ulong JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string EmployerName { get; set; } = string.Empty;
        public UserProfileSummaryViewModel? UserProfile { get; set; }
        public string? SeekerNote { get; set; }
    }

    public class UserProfileSummaryViewModel
    {
        public string DisplayName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsVerified { get; set; }
        public decimal? TrustScore { get; set; }
        public List<string> Skills { get; set; } = new();
    }
}
