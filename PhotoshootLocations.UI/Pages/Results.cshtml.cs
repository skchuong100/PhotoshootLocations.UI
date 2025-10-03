using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoshootLocations.UI.Models;
using PhotoshootLocations.UI.Services;

namespace PhotoshootLocations.UI.Pages;

// Pages/Results.cshtml.cs

public class ResultsModel : PageModel
{
    private readonly IApiClient _api;
    public ResultsModel(IApiClient api) => _api = api;

    public string? Q { get; private set; }
    public string? Tags { get; private set; }

    public int CurrentPage { get; private set; }   // renamed from Page
    public int PageSize { get; private set; }

    public DiscoverResponse? Data { get; private set; }

    public async Task OnGet(
        string? q, string? tags, int page = 1, int pageSize = 20, int? radiusM = null, double? lat = null, double? lng = null)
    {
        Q = q; Tags = tags; CurrentPage = page; PageSize = pageSize;

        var query = new DiscoverQuery { Q = q, Tags = tags, Page = page, PageSize = pageSize, Lat = lat, Lng = lng, RadiusM = radiusM };
        Data = await _api.DiscoverAsync(query, HttpContext.RequestAborted);
    }
}

