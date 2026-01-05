using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class EmployerProfile : BaseEntity
{
    public long UserId { get; private set; }
    
    public EmployerLegalType EmployerLegalType { get; private set; }
    
    public string BusinessName { get; private set; } = string.Empty;
    public string? BusinessType { get; private set; }
    public string? BusinessPhone { get; private set; }
    public string? BusinessEmail { get; private set; }
    
    public string? TaxCodeHash { get; private set; }
    public string? TaxCodeMasked { get; private set; }
    public string? BusinessRegNoHash { get; private set; }
    public string? BusinessRegNoMasked { get; private set; }
    
    public string AddressText { get; private set; } = string.Empty;
    public Location BusinessLocation { get; private set; } = null!;
    
    public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.UNVERIFIED;
    public bool VerifiedBadge { get; private set; }
    public DateTime? VerifiedAt { get; private set; }
    public long? VerifiedBy { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;
    public ICollection<EmployerRepresentative> Representatives { get; private set; } = new List<EmployerRepresentative>();
    public ICollection<EmployerVerificationDocument> Documents { get; private set; } = new List<EmployerVerificationDocument>();

    private EmployerProfile() : base() { }

    public EmployerProfile(long userId, EmployerLegalType legalType, string businessName, 
                           Location businessLocation, string addressText)
    {
        if (string.IsNullOrWhiteSpace(businessName))
            throw new ArgumentException("Business name is required", nameof(businessName));

        UserId = userId;
        EmployerLegalType = legalType;
        BusinessName = businessName;
        BusinessLocation = businessLocation ?? throw new ArgumentNullException(nameof(businessLocation));
        AddressText = addressText;
    }

    public void UpdateBusinessInfo(string businessName, string? businessType, string? businessPhone, string? businessEmail)
    {
        if (string.IsNullOrWhiteSpace(businessName))
            throw new ArgumentException("Business name is required", nameof(businessName));

        BusinessName = businessName;
        BusinessType = businessType;
        BusinessPhone = businessPhone;
        BusinessEmail = businessEmail;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetTaxCode(string taxCodeHash, string taxCodeMasked)
    {
        TaxCodeHash = taxCodeHash;
        TaxCodeMasked = taxCodeMasked;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ApproveVerification(long verifiedBy)
    {
        VerificationStatus = VerificationStatus.APPROVED;
        VerifiedBadge = true;
        VerifiedAt = DateTime.UtcNow;
        VerifiedBy = verifiedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RejectVerification(long verifiedBy)
    {
        VerificationStatus = VerificationStatus.REJECTED;
        VerifiedBadge = false;
        VerifiedBy = verifiedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}

