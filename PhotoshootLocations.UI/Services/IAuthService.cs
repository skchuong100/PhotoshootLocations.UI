using PhotoshootLocations.UI.Models;

namespace PhotoshootLocations.UI.Services;

public interface IAuthService
{
    Task<(bool ok, string? error)> RegisterAsync(string email, string password, CancellationToken ct = default);
    Task<(bool ok, string? error, UserSession? session)> SignInAsync(string email, string password, CancellationToken ct = default);
    Task SignOutAsync();
}
