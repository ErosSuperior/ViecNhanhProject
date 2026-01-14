namespace ViecNhanh.API.ViewModels.Admin
{
    public class UserManagementViewModel
    {
        public List<UserListItemViewModel> Users { get; set; } = new();
        public int TotalRecords { get; set; }
        public int FilteredRecords { get; set; }
    }

    public class UserListItemViewModel
    {
        public ulong Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool VerifiedBadge { get; set; }
        public decimal? TrustScore { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
