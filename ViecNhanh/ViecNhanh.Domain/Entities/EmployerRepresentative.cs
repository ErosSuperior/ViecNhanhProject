using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class EmployerRepresentative : BaseEntity
{
    public long EmployerUserId { get; private set; }
    
    public string FullName { get; private set; } = string.Empty;
    public string? PositionTitle { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    
    public string CCCDHash { get; private set; } = string.Empty;
    public string CCCDMasked { get; private set; } = string.Empty;
    
    public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.PENDING;
    public DateTime? VerifiedAt { get; private set; }
    public long? VerifiedBy { get; private set; }

    // Navigation
    public EmployerProfile Employer { get; private set; } = null!;

    private EmployerRepresentative() : base() { }

    public EmployerRepresentative(long employerUserId, string fullName, string cccdHash, string cccdMasked)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required", nameof(fullName));

        EmployerUserId = employerUserId;
        FullName = fullName;
        CCCDHash = cccdHash;
        CCCDMasked = cccdMasked;
    }

    public void Approve(long verifiedBy)
    {
        VerificationStatus = VerificationStatus.APPROVED;
        VerifiedAt = DateTime.UtcNow;
        VerifiedBy = verifiedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(long verifiedBy)
    {
        VerificationStatus = VerificationStatus.REJECTED;
        VerifiedBy = verifiedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}

