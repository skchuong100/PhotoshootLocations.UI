using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoshootLocations.UI.Services;

namespace PhotoshootLocations.UI.Pages.Auth;

public class SignOutModel(IAuthService auth) : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        await auth.SignOutAsync();
        return RedirectToPage("/Index");
    }

}
