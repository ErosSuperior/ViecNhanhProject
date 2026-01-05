using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class CitizenIdentityDocument : BaseEntity
{
    public long CitizenIdentityId { get; private set; }
    public DocumentType DocumentType { get; private set; }
    public string FileUrl { get; private set; } = string.Empty;

    // Navigation
    public CitizenIdentity CitizenIdentity { get; private set; } = null!;

    private CitizenIdentityDocument() : base() { }

    public CitizenIdentityDocument(long citizenIdentityId, DocumentType documentType, string fileUrl)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
            throw new ArgumentException("File URL is required", nameof(fileUrl));

        CitizenIdentityId = citizenIdentityId;
        DocumentType = documentType;
        FileUrl = fileUrl;
    }
}

