using PhotoshootLocations.UI.Models;

namespace PhotoshootLocations.UI.Services;

public sealed class MockApiClient : IApiClient
{
    private static readonly List<LocationDto> _seed =
    [
        new LocationDto {
            Id = "loc_1", Name = "Battery Spencer Overlook", Type = "overlook",
            Lat = 37.8288, Lng = -122.4830, City="Sausalito", Region="CA", Country="US",
            Provider="mock", ExternalPlaceId=null, CreatedAt=DateTime.UtcNow.AddDays(-2)
        },
        new LocationDto {
            Id = "loc_2", Name = "Lands End Labyrinth", Type = "coastal",
            Lat = 37.8060, Lng = -122.5132, City="San Francisco", Region="CA", Country="US",
            Provider="mock", ExternalPlaceId=null, CreatedAt=DateTime.UtcNow.AddDays(-5)
        }
    ];

    public Task<DiscoverResponse> DiscoverAsync(DiscoverQuery query, CancellationToken ct = default)
    {
        var q = (query.Q ?? string.Empty).Trim().ToLowerInvariant();
        var results = string.IsNullOrWhiteSpace(q)
            ? _seed
            : _seed.Where(l => l.Name.ToLowerInvariant().Contains(q)).ToList();

        var page = Math.Max(query.Page, 1);
        var size = Math.Clamp(query.PageSize, 1, 50);
        var slice = results.Skip((page - 1) * size).Take(size).ToList();

        return Task.FromResult(new DiscoverResponse
        {
            Results = slice,
            Total = results.Count,
            Page = page,
            PageSize = size
        });
    }

    public Task<LocationDto?> GetLocationAsync(string id, CancellationToken ct = default) =>
        Task.FromResult(_seed.FirstOrDefault(x => x.Id == id));

    public Task<IReadOnlyList<MediaItem>> GetMediaAsync(string id, CancellationToken ct = default)
    {
        IReadOnlyList<MediaItem> media = [
            new MediaItem { Url = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?w=640&q=55&auto=format&fit=max", Attribution = "Unsplash – Mock", TimeHint = "sunset" }
        ];
        return Task.FromResult(media);
    }

    public Task<HoursDto?> GetHoursAsync(string id, CancellationToken ct = default) =>
        Task.FromResult<HoursDto?>(new HoursDto { OpenNow = null, WeeklyText = null });
}
