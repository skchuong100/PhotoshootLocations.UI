using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace PhotoshootLocations.UI.Pages.Auth;

public class ForgotModel : PageModel
{
    [BindProperty] public string Email { get; set; } = "";
    public bool Sent { get; private set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        Sent = !string.IsNullOrWhiteSpace(Email); // mock
        return Page();
    }
}
