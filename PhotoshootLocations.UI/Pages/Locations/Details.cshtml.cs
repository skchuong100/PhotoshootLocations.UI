using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoshootLocations.UI.Models;
using PhotoshootLocations.UI.Services;

namespace PhotoshootLocations.UI.Pages.Locations;

public class DetailsModel : PageModel
{
    private readonly IApiClient _api;
    public DetailsModel(IApiClient api) => _api = api;

    public LocationDto? Location { get; private set; }
    public IReadOnlyList<MediaItem> Media { get; private set; } = Array.Empty<MediaItem>();
    public HoursDto? Hours { get; private set; }

    public async Task<IActionResult> OnGet(string id)
    {
        Location = await _api.GetLocationAsync(id, HttpContext.RequestAborted);
        if (Location is null) return NotFound();

        Media = await _api.GetMediaAsync(id, HttpContext.RequestAborted);
        Hours = await _api.GetHoursAsync(id, HttpContext.RequestAborted);
        return Page();
    }
}
