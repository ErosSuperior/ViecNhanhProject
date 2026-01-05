using System.Text.RegularExpressions;

namespace ViecNhanh.Domain.ValueObjects;

public partial class PhoneNumber
{
    public string Value { get; private set; } = string.Empty;

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number is required", nameof(value));
        
        var normalized = Normalize(value);
        
        if (!IsValid(normalized))
            throw new ArgumentException("Invalid phone number format", nameof(value));

        Value = normalized;
    }

    // For EF Core
    private PhoneNumber() { }

    private static string Normalize(string phoneNumber)
    {
        // Remove all non-digit characters
        var digits = PhoneNumberRegex().Replace(phoneNumber, "");
        
        // If starts with 84, keep it; if starts with 0, replace with +84
        if (digits.StartsWith("84"))
            return "+" + digits;
        if (digits.StartsWith("0"))
            return "+84" + digits[1..];
        
        return "+" + digits;
    }

    private static bool IsValid(string phoneNumber)
    {
        // Vietnamese phone number format: +84 followed by 9 or 10 digits
        return VietnamPhoneRegex().IsMatch(phoneNumber);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not PhoneNumber other) return false;
        return Value == other.Value;
    }

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    [GeneratedRegex(@"[^\d]")]
    private static partial Regex PhoneNumberRegex();

    [GeneratedRegex(@"^\+84\d{9,10}$")]
    private static partial Regex VietnamPhoneRegex();
}

