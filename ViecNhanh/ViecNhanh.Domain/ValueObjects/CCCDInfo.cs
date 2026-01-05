namespace ViecNhanh.Domain.ValueObjects;

public class CCCDInfo
{
    public string CCCDHash { get; private set; } = string.Empty;
    public string CCCDMasked { get; private set; } = string.Empty;

    public CCCDInfo(string cccdHash, string cccdMasked)
    {
        if (string.IsNullOrWhiteSpace(cccdHash))
            throw new ArgumentException("CCCD hash is required", nameof(cccdHash));
        
        if (string.IsNullOrWhiteSpace(cccdMasked))
            throw new ArgumentException("CCCD masked is required", nameof(cccdMasked));

        CCCDHash = cccdHash;
        CCCDMasked = cccdMasked;
    }

    // For EF Core
    private CCCDInfo() { }

    public static CCCDInfo Create(string cccdNumber, string salt)
    {
        // Hash the CCCD number with salt
        var hash = HashCCCD(cccdNumber, salt);
        
        // Mask the CCCD number (show only last 4 digits)
        var masked = MaskCCCD(cccdNumber);
        
        return new CCCDInfo(hash, masked);
    }

    private static string HashCCCD(string cccdNumber, string salt)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(cccdNumber + salt);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hashBytes);
    }

    private static string MaskCCCD(string cccdNumber)
    {
        if (cccdNumber.Length <= 4)
            return new string('*', cccdNumber.Length);
        
        var visiblePart = cccdNumber[^4..];
        var maskedPart = new string('*', cccdNumber.Length - 4);
        return maskedPart + visiblePart;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not CCCDInfo other) return false;
        return CCCDHash == other.CCCDHash;
    }

    public override int GetHashCode() => CCCDHash.GetHashCode();

    public override string ToString() => CCCDMasked;
}

