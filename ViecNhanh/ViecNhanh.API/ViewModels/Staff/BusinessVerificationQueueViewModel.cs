namespace ViecNhanh.API.ViewModels.Staff
{
    public class BusinessVerificationQueueViewModel
    {
        public List<BusinessVerificationItemViewModel> PendingVerifications { get; set; } = new();
    }

    public class BusinessVerificationItemViewModel
    {
        public ulong UserId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string? BusinessType { get; set; }
        public string EmployerLegalType { get; set; } = string.Empty;
        public string? TaxCodeMasked { get; set; }
        public string? BusinessRegNoMasked { get; set; }
        public DateTime CreatedAt { get; set; }
        public string WaitTime { get; set; } = string.Empty;
    }

    public class BusinessVerificationDetailViewModel
    {
        public ulong UserId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string? BusinessType { get; set; }
        public string? BusinessPhone { get; set; }
        public string? BusinessEmail { get; set; }
        public string EmployerLegalType { get; set; } = string.Empty;
        public string? TaxCodeMasked { get; set; }
        public string? BusinessRegNoMasked { get; set; }
        public string AddressText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<VerificationDocumentViewModel> Documents { get; set; } = new();
    }
}
