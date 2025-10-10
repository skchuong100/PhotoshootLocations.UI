using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhotoshootLocations.UI.Pages.Auth;

public class SignUpModel(IHttpClientFactory httpFactory) : PageModel
{
    [BindProperty] public string Email { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public string Confirm { get; set; } = "";

    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Email and password are required.";
            return Page();
        }

        if (Password != Confirm)
        {
            Error = "Passwords do not match.";
            return Page();
        }

        // Use the named client you registered in Program.cs:
        // builder.Services.AddHttpClient("WorkerProxy", c => c.BaseAddress = new Uri(workerBase));
        var http = httpFactory.CreateClient("WorkerProxy");

        var payload = JsonSerializer.Serialize(new { email = Email, password = Password });
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");

        var resp = await http.PostAsync("/auth/register", content);

        if (!resp.IsSuccessStatusCode)
        {
            string body = await resp.Content.ReadAsStringAsync();
            // Try to surface Worker error if present
            try
            {
                var doc = JsonDocument.Parse(body);
                Error = doc.RootElement.TryGetProperty("error", out var e) ? e.GetString() : "Registration failed.";
            }
            catch
            {
                Error = "Registration failed.";
            }
            return Page();
        }

        // Happy path — send them to Sign In with the email prefilled
        return RedirectToPage("/Auth/SignIn", new { email = Email });
    }
}
