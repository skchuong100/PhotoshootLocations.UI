using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoshootLocations.UI.Services;

namespace PhotoshootLocations.UI.Pages.Auth;

public class SignUpModel(IAuthService auth) : PageModel
{
    [BindProperty] public string Email { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public string Confirm { get; set; } = "";
    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Password != Confirm) { Error = "Passwords do not match"; return Page(); }
        var (ok, err) = await auth.RegisterAsync(Email, Password, HttpContext.RequestAborted);
        if (!ok) { Error = err; return Page(); }
        // For skeleton, auto-redirect to sign-in
        return RedirectToPage("/Auth/SignIn", new { email = Email });
    }
}
