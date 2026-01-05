namespace ViecNhanh.Domain.ValueObjects;

public class Address
{
    public string Street { get; private set; } = string.Empty;
    public string Ward { get; private set; } = string.Empty;
    public string District { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string? PostalCode { get; private set; }

    public Address(string street, string ward, string district, string city, string? postalCode = null)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street is required", nameof(street));
        
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City is required", nameof(city));

        Street = street;
        Ward = ward;
        District = district;
        City = city;
        PostalCode = postalCode;
    }

    // For EF Core
    private Address() { }

    public string GetFullAddress() => $"{Street}, {Ward}, {District}, {City}";

    public override bool Equals(object? obj)
    {
        if (obj is not Address other) return false;
        return Street == other.Street && 
               Ward == other.Ward && 
               District == other.District && 
               City == other.City;
    }

    public override int GetHashCode() => HashCode.Combine(Street, Ward, District, City);

    public override string ToString() => GetFullAddress();
}

