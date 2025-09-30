using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public interface IAuthApiService
{
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto loginDto);
    Task<ApiResponse<bool>> LogoutAsync();
    Task<ApiResponse<UserDto>> GetCurrentUserAsync();
    Task<ApiResponse<bool>> RegisterAsync(RegisterDto registerDto);
    Task<ApiResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
}
