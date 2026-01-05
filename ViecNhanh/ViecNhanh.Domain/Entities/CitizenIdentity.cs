using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class CitizenIdentity : BaseEntity
{
    public long UserId { get; private set; }
    
    public string FullName { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public string Nationality { get; private set; } = "Việt Nam";
    
    public string CCCDHash { get; private set; } = string.Empty;
    public string CCCDMasked { get; private set; } = string.Empty;
    
    public string PlaceOfOrigin { get; private set; } = string.Empty;
    public string PlaceOfResidence { get; private set; } = string.Empty;
    
    public DateTime IssueDate { get; private set; }
    public string IssuePlace { get; private set; } = string.Empty;
    
    public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.PENDING;
    public DateTime? VerifiedAt { get; private set; }
    public long? VerifiedBy { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;
    public ICollection<CitizenIdentityDocument> Documents { get; private set; } = new List<CitizenIdentityDocument>();

    private CitizenIdentity() : base() { }

    public CitizenIdentity(long userId, string fullName, DateTime dateOfBirth, Gender gender,
                           string cccdHash, string cccdMasked, string placeOfOrigin, 
                           string placeOfResidence, DateTime issueDate, string issuePlace)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required", nameof(fullName));

        UserId = userId;
        FullName = fullName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        CCCDHash = cccdHash;
        CCCDMasked = cccdMasked;
        PlaceOfOrigin = placeOfOrigin;
        PlaceOfResidence = placeOfResidence;
        IssueDate = issueDate;
        IssuePlace = issuePlace;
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

