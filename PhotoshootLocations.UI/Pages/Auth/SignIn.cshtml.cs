using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoshootLocations.UI.Services;

namespace PhotoshootLocations.UI.Pages.Auth;

public class SignInModel(IAuthService auth) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Email { get; set; }
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var (ok, err, _session) = await auth.SignInAsync(Email ?? "", Password, HttpContext.RequestAborted);
        if (!ok) { Error = err ?? "Invalid credentials"; return Page(); }
        return !string.IsNullOrWhiteSpace(ReturnUrl) ? Redirect(ReturnUrl) : RedirectToPage("/Account/Index");
    }
}
