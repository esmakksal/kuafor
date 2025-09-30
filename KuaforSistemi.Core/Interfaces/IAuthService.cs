using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Core.Interfaces;

/// <summary>
/// Authentication servisi interface
/// </summary>
public interface IAuthService
{
    // Kullanıcı authentication
    Task<ApiResponse<AuthResponseDto>> LoginAsync(UserLoginDto loginDto);
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(UserRegisterDto registerDto);
    Task<ApiResponse<bool>> LogoutAsync(int userId);
    
    // Müşteri authentication
    Task<ApiResponse<AuthResponseDto>> CustomerLoginAsync(CustomerLoginDto loginDto);
    Task<ApiResponse<AuthResponseDto>> CustomerRegisterAsync(CustomerRegisterDto registerDto);
    Task<ApiResponse<bool>> CustomerLogoutAsync(int customerId);
    
    // Token işlemleri
    Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string accessToken, string refreshToken);
    Task<ApiResponse<bool>> RevokeTokenAsync(string refreshToken);
    
    // Şifre işlemleri
    Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    Task<ApiResponse<bool>> ForgotPasswordAsync(string email);
    Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    
    // Email onaylama
    Task<ApiResponse<bool>> SendVerificationEmailAsync(int userId);
    Task<ApiResponse<bool>> VerifyEmailAsync(string email, string token);
    
    // Kullanıcı bilgileri
    Task<ApiResponse<UserProfileDto>> GetUserProfileAsync(int userId);
    Task<ApiResponse<CustomerInfoDto>> GetCurrentCustomerAsync(int customerId);
    Task<ApiResponse<UserProfileDto>> UpdateUserProfileAsync(int userId, UserProfileUpdateDto updateDto);
    Task<ApiResponse<CustomerInfoDto>> UpdateCustomerProfileAsync(int customerId, CustomerInfoDto customerInfo);
    
    // Rol yönetimi
    Task<ApiResponse<List<string>>> GetUserRolesAsync(int userId);
    Task<ApiResponse<bool>> UpdateUserRolesAsync(int userId, List<string> roles);
    
    // Yardımcı metodlar
    Task<bool> IsEmailExistsAsync(string email);
    Task<bool> IsUserNameExistsAsync(string userName);
    Task<bool> ValidateUserCredentialsAsync(string userNameOrEmail, string password);
    Task<bool> ValidateCustomerCredentialsAsync(string email, string password);
}
