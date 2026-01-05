using System.Text.RegularExpressions;

namespace ViecNhanh.Domain.ValueObjects;

public partial class Email
{
    public string Value { get; private set; } = string.Empty;

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email is required", nameof(value));
        
        var normalized = value.Trim().ToLowerInvariant();
        
        if (!IsValid(normalized))
            throw new ArgumentException("Invalid email format", nameof(value));

        Value = normalized;
    }

    // For EF Core
    private Email() { }

    private static bool IsValid(string email)
    {
        return EmailRegex().IsMatch(email);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Email other) return false;
        return Value == other.Value;
    }

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    [GeneratedRegex(@"^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$")]
    private static partial Regex EmailRegex();
}

