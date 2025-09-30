using Microsoft.JSInterop;
using System.Text.Json;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public class AuthStateService : IAuthStateService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<AuthStateService> _logger;
    
    private UserDto? _currentUser;
    private string? _token;
    private bool _isInitialized = false;

    public event Action<bool>? AuthStateChanged;

    public AuthStateService(IJSRuntime jsRuntime, ILogger<AuthStateService> logger)
    {
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        if (!_isInitialized)
        {
            await InitializeAsync();
        }
        
        return !string.IsNullOrEmpty(_token) && _currentUser != null;
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        if (!_isInitialized)
        {
            await InitializeAsync();
        }
        
        return _currentUser;
    }

    public async Task<string?> GetTokenAsync()
    {
        if (!_isInitialized)
        {
            await InitializeAsync();
        }
        
        return _token;
    }

    public async Task LoginAsync(LoginResponseDto loginResponse)
    {
        try
        {
            _token = loginResponse.AccessToken;
            _currentUser =new UserDto() { Email=loginResponse.User.Email,
            EmailConfirmed=loginResponse.User.EmailConfirmed,
            
            
            
            
            } ;

            // Token'ı localStorage'a kaydet
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", _token);
            
            // User bilgilerini localStorage'a kaydet
            var userJson = JsonSerializer.Serialize(_currentUser);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "currentUser", userJson);

            _isInitialized = true;
            AuthStateChanged?.Invoke(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login sırasında hata oluştu");
            throw;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            // Local state'i temizle
            _token = null;
            _currentUser = null;

            // localStorage'ı temizle
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "currentUser");

            AuthStateChanged?.Invoke(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logout sırasında hata oluştu");
            
            // Hata olsa bile local state'i temizle
            _token = null;
            _currentUser = null;
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "currentUser");
            
            AuthStateChanged?.Invoke(false);
        }
    }

    public async Task RefreshTokenAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(_token))
                return;

            // Token refresh logic can be implemented here if needed
            // For now, just validate the existing token
            if (!string.IsNullOrEmpty(_token) && _currentUser != null)
            {
                // Token is still valid, no action needed
                return;
            }
            else
            {
                // Token geçersiz, logout yap
                await LogoutAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token refresh sırasında hata oluştu");
            await LogoutAsync();
        }
    }

    private async Task InitializeAsync()
    {
        try
        {
            // Check if we can call JavaScript (not during prerendering)
            try
            {
                // localStorage'dan token'ı al
                _token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authToken");
                
                if (!string.IsNullOrEmpty(_token))
                {
                    // localStorage'dan user bilgilerini al
                    var userJson = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "currentUser");
                    
                    if (!string.IsNullOrEmpty(userJson))
                    {
                        try
                        {
                            _currentUser = JsonSerializer.Deserialize<UserDto>(userJson);
                        }
                        catch (JsonException)
                        {
                            // JSON parse hatası, localStorage'ı temizle
                            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "currentUser");
                            _currentUser = null;
                        }
                    }

                    // Token'ın geçerliliğini kontrol et
                    await RefreshTokenAsync();
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued"))
            {
                // We're in prerendering mode, skip localStorage access
                _logger.LogDebug("Skipping localStorage access during prerendering");
            }

            _isInitialized = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Auth state initialize sırasında hata oluştu");
            _isInitialized = true;
        }
    }
}
