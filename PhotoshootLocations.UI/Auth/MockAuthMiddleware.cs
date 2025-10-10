using System.Security.Claims;

namespace PhotoshootLocations.UI.Auth;

public sealed class MockAuthMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        var cookies = ctx.Request.Cookies;
        var access = cookies["psl_access"];     // must match Worker cookie name
        var email = cookies["psl_email"];      // helper cookie from proxy

        if (!string.IsNullOrEmpty(access))
        {
            var id = new ClaimsIdentity("cookie");
            // If we have an email, great; otherwise show a generic name
            id.AddClaim(new Claim(ClaimTypes.Name, string.IsNullOrEmpty(email) ? "Signed in" : email));
            ctx.User = new ClaimsPrincipal(id);
        }
        System.Diagnostics.Debug.WriteLine("REQ cookies: " +
    string.Join("; ", ctx.Request.Cookies.Select(kv => kv.Key + "=" + kv.Value)));


        await next(ctx);
    }
}
