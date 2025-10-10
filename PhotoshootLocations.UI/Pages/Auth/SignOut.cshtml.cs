using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoshootLocations.UI.Services;

namespace PhotoshootLocations.UI.Pages.Auth;

public class SignOutModel : PageModel
{
    public IActionResult OnGet()
    {
        return Redirect("/auth/logout"); // Let the proxy handle it
    }
}
