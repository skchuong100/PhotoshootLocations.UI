namespace PhotoshootLocations.UI.Models;

public sealed class LocationDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Type { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string? AddressLine1 { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Country { get; set; }
    public string? Provider { get; set; }           // "google", "osm", etc.
    public string? ExternalPlaceId { get; set; }    // Google Place ID, etc.
    public DateTime CreatedAt { get; set; }
}