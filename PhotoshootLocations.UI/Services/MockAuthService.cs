using Microsoft.AspNetCore.Http;
using PhotoshootLocations.UI.Models;

namespace PhotoshootLocations.UI.Services;

public sealed class MockAuthService(IHttpContextAccessor http)
    : IAuthService
{
    private const string AccessCookie = "psl_access";
    private const string EmailCookie = "psl_email";


    public Task<(bool ok, string? error)> RegisterAsync(string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Task.FromResult<(bool ok, string? error)>((false, "Email and password required"));

        if (email.Contains("+exists@", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult<(bool ok, string? error)>((false, "Account already exists"));

        return Task.FromResult<(bool ok, string? error)>((true, (string?)null));
    }

    public Task<(bool ok, string? error, UserSession? session)> SignInAsync(string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Task.FromResult<(bool ok, string? error, UserSession? session)>((false, "Invalid credentials", null));

        var session = new UserSession { Email = email };
        var ctx = http.HttpContext!;
        var opts = new CookieOptions
        {
            HttpOnly = false,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(1),
            Path = "/"
        };
        ctx.Response.Cookies.Append(AccessCookie, "mock", opts);
        ctx.Response.Cookies.Append(EmailCookie, email, opts);

        System.Diagnostics.Debug.WriteLine("Set-Cookie: " + string.Join(" | ", ctx.Response.Headers["Set-Cookie"].ToArray()));


        return Task.FromResult<(bool ok, string? error, UserSession? session)>((true, (string?)null, session));
    }


    public Task SignOutAsync()
    {
        var ctx = http.HttpContext!;

        var root = new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax, Secure = false };
        var auth = new CookieOptions { Path = "/Auth", SameSite = SameSiteMode.Lax, Secure = false };

        // delete both paths
        ctx.Response.Cookies.Delete("psl_access", root);
        ctx.Response.Cookies.Delete("psl_email", root);
        ctx.Response.Cookies.Delete("psl_access", auth);
        ctx.Response.Cookies.Delete("psl_email", auth);

        // also force-expire to be extra sure
        var expiredRoot = new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax, Secure = false, Expires = DateTimeOffset.UnixEpoch, MaxAge = TimeSpan.Zero };
        var expiredAuth = new CookieOptions { Path = "/Auth", SameSite = SameSiteMode.Lax, Secure = false, Expires = DateTimeOffset.UnixEpoch, MaxAge = TimeSpan.Zero };
        ctx.Response.Cookies.Append("psl_access", "", expiredRoot);
        ctx.Response.Cookies.Append("psl_email", "", expiredRoot);
        ctx.Response.Cookies.Append("psl_access", "", expiredAuth);
        ctx.Response.Cookies.Append("psl_email", "", expiredAuth);

        // clear principal for this request (redirect renders next)
        ctx.User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
        return Task.CompletedTask;
    }



}
