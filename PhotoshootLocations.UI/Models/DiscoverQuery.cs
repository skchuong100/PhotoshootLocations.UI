namespace PhotoshootLocations.UI.Models;

public sealed class DiscoverQuery
{
    public string? Q { get; set; }        // free text
    public string? Tags { get; set; }     // comma-separated tags
    public double? Lat { get; set; }
    public double? Lng { get; set; }
    public int? RadiusM { get; set; }     // meters
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
