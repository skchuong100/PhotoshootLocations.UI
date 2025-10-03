using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhotoshootLocations.UI.Pages;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public string? Tags { get; set; }
    [BindProperty(SupportsGet = true)] public int? RadiusM { get; set; }

    public void OnGet() { }

    public IActionResult OnPostSearch()
    {
        var routeValues = new { q = Q, tags = Tags, radiusM = RadiusM };
        return RedirectToPage("/Results", routeValues);
    }
}
