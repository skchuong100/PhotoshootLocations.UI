using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhotoshootLocations.UI.Pages.Auth;

public class VerifyModel : PageModel
{
    public bool Ok { get; private set; }
    public void OnGet(string? token) => Ok = !string.IsNullOrWhiteSpace(token); // mock
}
