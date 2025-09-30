using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Kullanıcı giriş DTO'su
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "Kullanıcı adı veya email gereklidir")]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gereklidir")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; } = false;
}

/// <summary>
/// Müşteri giriş DTO'su
/// </summary>
public class CustomerLoginDto
{
    [Required(ErrorMessage = "Email gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gereklidir")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; } = false;
}

/// <summary>
/// Kullanıcı kayıt DTO'su
/// </summary>


/// <summary>
/// Müşteri kayıt DTO'su
/// </summary>
public class CustomerRegisterDto
{
    [Required(ErrorMessage = "Email gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gereklidir")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı gereklidir")]
    [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad soyad gereklidir")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon gereklidir")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
    public string Phone { get; set; } = string.Empty;

    public DateTime? BirthDate { get; set; }

    public string? Gender { get; set; }

    public bool EmailNotification { get; set; } = true;

    public bool SmsNotification { get; set; } = true;

    public bool MarketingConsent { get; set; } = false;
}

/// <summary>
/// JWT Token response DTO'su
/// </summary>
public class TokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserInfoDto User { get; set; } = new();
}

/// <summary>
/// Kullanıcı bilgi DTO'su
/// </summary>
public class UserInfoDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? IsletmeId { get; set; }
    public string? IsletmeAdi { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
}

/// <summary>
/// Müşteri bilgi DTO'su
/// </summary>
public class CustomerInfoDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string CustomerType { get; set; } = "Standart";
    public decimal TotalSpent { get; set; }
    public int AppointmentCount { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool EmailNotification { get; set; }
    public bool SmsNotification { get; set; }
    public bool MarketingConsent { get; set; }
}

/// <summary>
/// Şifre değiştirme DTO'su
/// </summary>
public class ChangePasswordDto
{
    [Required(ErrorMessage = "Mevcut şifre gereklidir")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre gereklidir")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı gereklidir")]
    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

/// <summary>
/// Şifre sıfırlama DTO'su
/// </summary>
public class ForgotPasswordDto
{
    [Required(ErrorMessage = "Email gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// Şifre sıfırlama onay DTO'su
/// </summary>
public class ResetPasswordDto
{
    [Required(ErrorMessage = "Email gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sıfırlama kodu gereklidir")]
    public string ResetToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre gereklidir")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı gereklidir")]
    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

/// <summary>
/// Email onaylama DTO'su
/// </summary>
public class ConfirmEmailDto
{
    [Required(ErrorMessage = "Email gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Onay kodu gereklidir")]
    public string ConfirmationToken { get; set; } = string.Empty;
}

/// <summary>
/// Refresh token DTO'su
/// </summary>
public class RefreshTokenDto
{
    [Required(ErrorMessage = "Refresh token gereklidir")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// Authentication response DTO'su
/// </summary>
public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserInfoDto User { get; set; } = new();
}

/// <summary>
/// Login response DTO'su (AuthResponseDto ile aynı)
/// </summary>
public class LoginResponseDto : AuthResponseDto
{
}

/// <summary>
/// Register response DTO'su (AuthResponseDto ile aynı)
/// </summary>
public class RegisterResponseDto : AuthResponseDto
{
}

/// <summary>
/// User login DTO'su (LoginDto ile aynı)
/// </summary>
public class UserLoginDto : LoginDto
{
}

/// <summary>
/// User register DTO'su (RegisterDto ile aynı)
/// </summary>
public class UserRegisterDto : RegisterDto
{
}

/// <summary>
/// User profile DTO'su (UserInfoDto ile aynı)
/// </summary>
public class UserProfileDto : UserInfoDto
{
}

/// <summary>
/// User profile update DTO'su
/// </summary>
public class UserProfileUpdateDto
{
    [Required(ErrorMessage = "Ad soyad gereklidir")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
    public string FullName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
    public string? Phone { get; set; }

    public string? ProfilePhotoUrl { get; set; }
}

/// <summary>
/// Forgot password request DTO'su
/// </summary>
public class ForgotPasswordRequestDto
{
    [Required(ErrorMessage = "Email gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// Refresh token request DTO'su
/// </summary>
public class RefreshTokenRequestDto
{
    [Required(ErrorMessage = "Access token gereklidir")]
    public string AccessToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "Refresh token gereklidir")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// Kullanıcı DTO'su (UserInfoDto ile aynı)
/// </summary>
public class KullaniciDto : UserInfoDto
{
}

/// <summary>
/// No content DTO'su (boş response için)
/// </summary>
public class NoContentDto
{
}

/// <summary>
/// Dashboard özet DTO'su
/// </summary>
public class DashboardSummaryDto
{
    public int TodayAppointmentCount { get; set; }
    public int TotalCustomerCount { get; set; }
    public decimal TodayRevenue { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int LowStockProductCount { get; set; }
    public int PendingOrderCount { get; set; }
    public int ActiveEmployeeCount { get; set; }
    public decimal AverageRating { get; set; }
}