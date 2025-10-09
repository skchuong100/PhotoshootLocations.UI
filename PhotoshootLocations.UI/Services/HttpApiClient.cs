using System.Net.Http.Json;
using PhotoshootLocations.UI.Models;

namespace PhotoshootLocations.UI.Services
{
    // This implements your existing IApiClient interface.
    // It calls the Worker endpoints using the typed HttpClient registered in Program.cs.
    public sealed class HttpApiClient(HttpClient http) : IApiClient
    {
        public async Task<DiscoverResponse> DiscoverAsync(DiscoverQuery query, CancellationToken ct = default)
        {
            var url = $"/discover?q={Uri.EscapeDataString(query.Q ?? string.Empty)}&page={query.Page}&pageSize={query.PageSize}";
            var res = await http.GetFromJsonAsync<DiscoverResponse>(url, ct);
            return res ?? new DiscoverResponse { Results = Array.Empty<LocationDto>(), Page = query.Page, PageSize = query.PageSize, Total = 0 };
        }

        public Task<LocationDto?> GetLocationAsync(string id, CancellationToken ct = default)
            => http.GetFromJsonAsync<LocationDto>($"/locations/{Uri.EscapeDataString(id)}", ct);

        public async Task<IReadOnlyList<MediaItem>> GetMediaAsync(string id, CancellationToken ct = default)
        {
            var res = await http.GetFromJsonAsync<List<MediaItem>>($"/locations/{Uri.EscapeDataString(id)}/media", ct);
            return res ?? new List<MediaItem>();
        }

        public Task<HoursDto?> GetHoursAsync(string id, CancellationToken ct = default)
            => http.GetFromJsonAsync<HoursDto>($"/locations/{Uri.EscapeDataString(id)}/hours", ct);
    }
}
