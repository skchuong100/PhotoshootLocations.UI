using System.Net.Http.Headers;
using PhotoshootLocations.UI.Services;
using PhotoshootLocations.UI.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Step 2: auth (mock)
builder.Services.AddHttpContextAccessor();
//builder.Services.AddSingleton<IAuthService, MockAuthService>();

// Choose Worker-backed API client when a base URL is configured
var workerBase = builder.Configuration["WorkerApi:BaseUrl"];
if (!string.IsNullOrWhiteSpace(workerBase))
{
    builder.Services.AddHttpClient<IApiClient, HttpApiClient>(c => c.BaseAddress = new Uri(workerBase));
    // proxy client
    builder.Services.AddHttpClient("WorkerProxy", c => c.BaseAddress = new Uri(workerBase));
}
else
{
    // Fallback to in-memory mock
    builder.Services.AddSingleton<IApiClient, MockApiClient>();
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Step 2: plug in mock auth
app.UseMiddleware<MockAuthMiddleware>();

app.UseRouting();

// --- AUTH PROXY ENDPOINTS ---
app.MapPost("/auth/register", async (HttpContext ctx, IHttpClientFactory httpFactory) =>
{
    var http = httpFactory.CreateClient("WorkerProxy");

    string email, password, json;

    if (ctx.Request.HasFormContentType)
    {
        var form = await ctx.Request.ReadFormAsync();
        email = form["email"].ToString();
        password = form["password"].ToString();
        json = System.Text.Json.JsonSerializer.Serialize(new { email, password });
    }
    else
    {
        using var reader = new StreamReader(ctx.Request.Body);
        json = await reader.ReadToEndAsync();
    }

    var resp = await http.PostAsync(
        "/auth/register",
        new StringContent(json, System.Text.Encoding.UTF8, "application/json")
    );

    ctx.Response.StatusCode = (int)resp.StatusCode;
    await resp.Content.CopyToAsync(ctx.Response.Body);
});


app.MapPost("/auth/login", async (HttpContext ctx, IHttpClientFactory httpFactory) =>
{
    var http = httpFactory.CreateClient("WorkerProxy");

    string email, password, json;

    if (ctx.Request.HasFormContentType)
    {
        var form = await ctx.Request.ReadFormAsync();
        email = form["email"].ToString();
        password = form["password"].ToString();
        json = System.Text.Json.JsonSerializer.Serialize(new { email, password });
    }
    else
    {
        using var sr = new StreamReader(ctx.Request.Body);
        json = await sr.ReadToEndAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        email = doc.RootElement.GetProperty("email").GetString() ?? "";
        password = doc.RootElement.GetProperty("password").GetString() ?? "";
    }

    var resp = await http.PostAsync("/auth/login",
        new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

    // Copy *every* Set-Cookie from the Worker so browser gets psl_access + psl_refresh
    if (resp.Headers.TryGetValues("Set-Cookie", out var setCookies))
        foreach (var sc in setCookies) ctx.Response.Headers.Append("Set-Cookie", sc);

    if (resp.IsSuccessStatusCode)
    {
        // helper cookie so the navbar can show a name until /me exists
        if (!string.IsNullOrWhiteSpace(email))
            ctx.Response.Cookies.Append("psl_email", email,
                new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax });

        ctx.Response.StatusCode = StatusCodes.Status302Found;
        ctx.Response.Headers.Location = "/";
        await ctx.Response.CompleteAsync();
        return;
    }

    // failed login -> bounce back with an error
    var body = await resp.Content.ReadAsStringAsync();
    var err = "login_failed";
    try
    {
        using var doc = System.Text.Json.JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("error", out var e)) err = e.GetString() ?? err;
    }
    catch { }

    ctx.Response.StatusCode = StatusCodes.Status302Found;
    ctx.Response.Headers.Location = $"/Auth/SignIn?error={Uri.EscapeDataString(err)}";
    await ctx.Response.CompleteAsync();
});




app.MapGet("/auth/logout", async (HttpContext ctx, IHttpClientFactory httpFactory) =>
{
    var http = httpFactory.CreateClient("WorkerProxy");
    // Worker expects POST to clear tokens; we issue one here.
    var resp = await http.PostAsync("/auth/logout",
        new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

    // Copy Set-Cookie headers back to browser so psl_access/psl_refresh are cleared
    if (resp.Headers.TryGetValues("Set-Cookie", out var setCookies))
        foreach (var sc in setCookies) ctx.Response.Headers.Append("Set-Cookie", sc);

    // Also clear psl_email (navbar)
    ctx.Response.Cookies.Delete("psl_email", new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax });

    // Redirect to home (or wherever)
    ctx.Response.Redirect("/");
});
// --- END AUTH PROXY ---

app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
    ctx.Response.Headers.Pragma = "no-cache";
    ctx.Response.Headers.Expires = "0";
    await next();
});


app.MapRazorPages();
app.Run();
