using PhotoshootLocations.UI.Models;

namespace PhotoshootLocations.UI.Services;

public interface IApiClient
{
    Task<DiscoverResponse> DiscoverAsync(DiscoverQuery query, CancellationToken ct = default);
    Task<LocationDto?> GetLocationAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<MediaItem>> GetMediaAsync(string id, CancellationToken ct = default);
    Task<HoursDto?> GetHoursAsync(string id, CancellationToken ct = default);
}
