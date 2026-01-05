using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class EmployerVerificationDocument : BaseEntity
{
    public long EmployerUserId { get; private set; }
    public DocumentType DocumentType { get; private set; }
    public string FileUrl { get; private set; } = string.Empty;
    public string? Note { get; private set; }

    // Navigation
    public EmployerProfile Employer { get; private set; } = null!;

    private EmployerVerificationDocument() : base() { }

    public EmployerVerificationDocument(long employerUserId, DocumentType documentType, string fileUrl, string? note = null)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
            throw new ArgumentException("File URL is required", nameof(fileUrl));

        EmployerUserId = employerUserId;
        DocumentType = documentType;
        FileUrl = fileUrl;
        Note = note;
    }
}

