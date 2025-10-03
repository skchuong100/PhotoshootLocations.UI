using PhotoshootLocations.UI.Services;
using PhotoshootLocations.UI.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Step 2: auth (mock)
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IAuthService, MockAuthService>();

// existing mock API client
builder.Services.AddSingleton<IApiClient, MockApiClient>();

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

app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
    ctx.Response.Headers.Pragma = "no-cache";
    ctx.Response.Headers.Expires = "0";
    await next();
});


app.MapRazorPages();
app.Run();
