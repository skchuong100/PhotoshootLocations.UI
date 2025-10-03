namespace PhotoshootLocations.UI.Models;

public sealed class DiscoverResponse
{
    public IReadOnlyList<LocationDto> Results { get; set; } = Array.Empty<LocationDto>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
