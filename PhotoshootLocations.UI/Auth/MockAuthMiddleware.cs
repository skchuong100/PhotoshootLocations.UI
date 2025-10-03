using System.Security.Claims;

namespace PhotoshootLocations.UI.Auth;

public sealed class MockAuthMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        if (ctx.Request.Cookies.TryGetValue("psl_access", out var token) && token == "mock")
        {
            var email = ctx.Request.Cookies.TryGetValue("psl_email", out var e) ? e : "user@example.com";

            var id = new ClaimsIdentity("mock"); 
            id.AddClaim(new Claim(ClaimTypes.Name, email));
            id.AddClaim(new Claim(ClaimTypes.Email, email));
            ctx.User = new ClaimsPrincipal(id);
        }
        System.Diagnostics.Debug.WriteLine("REQ cookies: " +
    string.Join("; ", ctx.Request.Cookies.Select(kv => kv.Key + "=" + kv.Value)));


        await next(ctx);
    }
}
