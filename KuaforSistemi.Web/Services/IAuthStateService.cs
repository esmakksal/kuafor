using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public interface IAuthStateService
{
    event Action<bool>? AuthStateChanged;
    
    Task<bool> IsAuthenticatedAsync();
    Task<UserDto?> GetCurrentUserAsync();
    Task<string?> GetTokenAsync();
    Task LoginAsync(LoginResponseDto loginResponse);
    Task LogoutAsync();
    Task RefreshTokenAsync();
}
