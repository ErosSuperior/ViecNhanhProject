namespace ViecNhanh.Domain.ValueObjects;

public class Location
{
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    public Location(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentException("Latitude must be between -90 and 90", nameof(latitude));
        
        if (longitude < -180 || longitude > 180)
            throw new ArgumentException("Longitude must be between -180 and 180", nameof(longitude));

        Latitude = latitude;
        Longitude = longitude;
    }

    // For EF Core
    private Location() { }

    public override bool Equals(object? obj)
    {
        if (obj is not Location other) return false;
        return Math.Abs(Latitude - other.Latitude) < 0.0001 && 
               Math.Abs(Longitude - other.Longitude) < 0.0001;
    }

    public override int GetHashCode() => HashCode.Combine(Latitude, Longitude);

    public override string ToString() => $"({Latitude}, {Longitude})";
}

