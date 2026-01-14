namespace ViecNhanh.API.ViewModels.Staff
{
    public class IdentityVerificationQueueViewModel
    {
        public List<IdentityVerificationItemViewModel> PendingVerifications { get; set; } = new();
    }

    public class IdentityVerificationItemViewModel
    {
        public ulong Id { get; set; }
        public ulong UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string CccdMasked { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string WaitTime { get; set; } = string.Empty;
        public int DocumentCount { get; set; }
    }

    public class IdentityVerificationDetailViewModel
    {
        public ulong Id { get; set; }
        public ulong UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string CccdMasked { get; set; } = string.Empty;
        public string PlaceOfOrigin { get; set; } = string.Empty;
        public string PlaceOfResidence { get; set; } = string.Empty;
        public DateOnly IssueDate { get; set; }
        public string IssuePlace { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<VerificationDocumentViewModel> Documents { get; set; } = new();
    }

    public class VerificationDocumentViewModel
    {
        public ulong Id { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
