using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace PhotoshootLocations.UI.Pages.Account;

public class IndexModel : PageModel
{
    public string? Email { get; private set; }
    public void OnGet() {
        Email = User?.Identity?.Name;

        Debug.WriteLine("REQ cookies: " + string.Join("; ", HttpContext.Request.Cookies.Select(kv => kv.Key + "=" + kv.Value)));
        Debug.WriteLine($"IsAuthenticated={User?.Identity?.IsAuthenticated}, Name={Email}");

    } 
}
