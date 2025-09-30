using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers
{
    /// <summary>
    /// Authentication API controller'ı
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Kullanıcı girişi
        /// </summary>
        /// <param name="loginDto">Giriş bilgileri</param>
        /// <returns>JWT token ve kullanıcı bilgileri</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<LoginResponseDto>(GetModelStateErrors());
                }

                // LoginDto'yu UserLoginDto'ya dönüştür
                var userLoginDto = new UserLoginDto
                {
                    UserNameOrEmail = loginDto.UserNameOrEmail,
                    Password = loginDto.Password,
                    RememberMe = loginDto.RememberMe
                };

                var result = await _authService.LoginAsync(userLoginDto);
                if (result == null)
                {
                    return Unauthorized<LoginResponseDto>("Geçersiz email veya şifre");
                }

                return Success(result, "Giriş başarılı");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Giriş yapılırken hata oluştu");
                return ServerError<LoginResponseDto>("Giriş işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Kullanıcı kaydı
        /// </summary>
        /// <param name="registerDto">Kayıt bilgileri</param>
        /// <returns>Kayıt sonucu</returns>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<RegisterResponseDto>(GetModelStateErrors());
                }

                // RegisterDto'yu UserRegisterDto'ya dönüştür
                var userRegisterDto = new UserRegisterDto
                {
                    UserName = registerDto.UserName,
                    Email = registerDto.Email,
                    Password = registerDto.Password,
                    ConfirmPassword = registerDto.ConfirmPassword,
                    FullName = registerDto.FullName,
                    Phone = registerDto.Phone,
                    IsletmeId = registerDto.IsletmeId,
                    Role = registerDto.Role
                };

                var result = await _authService.RegisterAsync(userRegisterDto);
                if (!result.Success)
                {
                    return BadRequest(Error<RegisterResponseDto>(result.Message, result.Errors));
                }

                return Success(result, "Kayıt başarılı");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kayıt olurken hata oluştu");
                return ServerError<RegisterResponseDto>("Kayıt işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Şifre sıfırlama isteği
        /// </summary>
        /// <param name="email">Email adresi</param>
        /// <returns>Şifre sıfırlama sonucu</returns>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    return BadRequest(Error<bool>("Email adresi gereklidir"));
                }

                var result = await _authService.ForgotPasswordAsync(email);
                return Success(result, "Şifre sıfırlama bağlantısı email adresinize gönderildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifre sıfırlama isteği sırasında hata oluştu");
                return ServerError<bool>("Şifre sıfırlama işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Şifre sıfırlama
        /// </summary>
        /// <param name="resetDto">Şifre sıfırlama bilgileri</param>
        /// <returns>Şifre sıfırlama sonucu</returns>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<bool>(GetModelStateErrors());
                }

                var result = await _authService.ResetPasswordAsync(resetDto);
                if (!result.Success)
                {
                    return BadRequest(Error<bool>("Şifre sıfırlama işlemi başarısız"));
                }

                return Success(result, "Şifre başarıyla sıfırlandı");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifre sıfırlama sırasında hata oluştu");
                return ServerError<bool>("Şifre sıfırlama işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Şifre değiştirme
        /// </summary>
        /// <param name="changePasswordDto">Şifre değiştirme bilgileri</param>
        /// <returns>Şifre değiştirme sonucu</returns>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<bool>(GetModelStateErrors());
                }

                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                {
                    return Unauthorized<bool>("Kullanıcı bilgisi bulunamadı");
                }

                var result = await _authService.ChangePasswordAsync(userId.Value, changePasswordDto);
                if (!result.Success)
                {
                    return BadRequest(Error<bool>("Şifre değiştirme işlemi başarısız"));
                }

                return Success(result, "Şifre başarıyla değiştirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifre değiştirme sırasında hata oluştu");
                return ServerError<bool>("Şifre değiştirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Token yenileme
        /// </summary>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>Yeni token</returns>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.RefreshToken))
                {
                    return BadRequest(Error<LoginResponseDto>("Refresh token gereklidir"));
                }

                var result = await _authService.RefreshTokenAsync(request.AccessToken, request.RefreshToken);
                if (result == null)
                {
                    return Unauthorized<LoginResponseDto>("Geçersiz refresh token");
                }

                return Success(result, "Token yenilendi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token yenileme sırasında hata oluştu");
                return ServerError<LoginResponseDto>("Token yenileme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Çıkış yapma
        /// </summary>
        /// <returns>Çıkış sonucu</returns>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                {
                    return Unauthorized<bool>("Kullanıcı bilgisi bulunamadı");
                }

                var result = await _authService.LogoutAsync(userId.Value);
                return Success(result, "Çıkış başarılı");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Çıkış yapılırken hata oluştu");
                return ServerError<bool>("Çıkış işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Mevcut kullanıcı bilgilerini getir
        /// </summary>
        /// <returns>Kullanıcı bilgileri</returns>
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                {
                    return Unauthorized<KullaniciDto>("Kullanıcı bilgisi bulunamadı");
                }

                var user = await _authService.GetUserProfileAsync(userId.Value);
                if (user == null)
                {
                    return NotFound<KullaniciDto>("Kullanıcı bulunamadı");
                }

                return Success(user, "Kullanıcı bilgileri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı bilgileri getirilirken hata oluştu");
                return ServerError<KullaniciDto>("Kullanıcı bilgileri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Email doğrulama
        /// </summary>
        /// <param name="token">Doğrulama token'ı</param>
        /// <param name="email">Email adresi</param>
        /// <returns>Doğrulama sonucu</returns>
        [HttpGet("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token, [FromQuery] string email)
        {
            try
            {
                if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
                {
                    return BadRequest(Error<bool>("Token ve email gereklidir"));
                }

                var result = await _authService.VerifyEmailAsync(email, token);
                if (!result.Success)
                {
                    return BadRequest(Error<bool>("Email doğrulama başarısız"));
                }

                return Success(result, "Email başarıyla doğrulandı");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email doğrulama sırasında hata oluştu");
                return ServerError<bool>("Email doğrulama işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Email doğrulama kodu gönderme
        /// </summary>
        /// <param name="email">Email adresi</param>
        /// <returns>Gönderme sonucu</returns>
        [HttpPost("send-verification-email")]
        [Authorize]
        public async Task<IActionResult> SendVerificationEmail()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                {
                    return Unauthorized<bool>("Kullanıcı bulunamadı");
                }

                var result = await _authService.SendVerificationEmailAsync(userId.Value);
                return Success(result, "Doğrulama kodu email adresinize gönderildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email doğrulama kodu gönderme sırasında hata oluştu");
                return ServerError<bool>("Email doğrulama kodu gönderme işlemi sırasında bir hata oluştu");
            }
        }
    }
}