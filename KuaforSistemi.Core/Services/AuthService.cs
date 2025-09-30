using BCrypt.Net;
using Microsoft.Extensions.Logging;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;

namespace KuaforSistemi.Core.Services;

/// <summary>
/// Authentication servisi implementation
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        ILogger<AuthService> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto loginDto)
    {
        try
        {
            // Kullanıcıyı bul (kullanıcı adı veya email ile)
            var user = await _unitOfWork.Kullanicilar.FirstOrDefaultAsync(u => 
                (u.KullaniciAdi == loginDto.UserNameOrEmail || u.Email == loginDto.UserNameOrEmail) 
                && u.Aktif);

            if (user == null)
            {
                _logger.LogWarning("Login attempt failed: User not found - {UserNameOrEmail}", loginDto.UserNameOrEmail);
                return ApiResponse<TokenResponseDto>.ErrorResult("Kullanıcı adı/email veya şifre hatalı");
            }

            // Şifre kontrolü
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Sifre))
            {
                _logger.LogWarning("Login attempt failed: Invalid password - {UserNameOrEmail}", loginDto.UserNameOrEmail);
                return ApiResponse<TokenResponseDto>.ErrorResult("Kullanıcı adı/email veya şifre hatalı");
            }

            // Email onayı kontrolü (opsiyonel)
            if (!user.EmailOnaylandi)
            {
                _logger.LogWarning("Login attempt failed: Email not confirmed - {UserNameOrEmail}", loginDto.UserNameOrEmail);
                return ApiResponse<TokenResponseDto>.ErrorResult("Email adresinizi onaylamanız gerekmektedir");
            }

            // Son giriş tarihini güncelle
            user.SonGirisTarihi = DateTime.Now;
            _unitOfWork.Kullanicilar.Update(user);
            await _unitOfWork.SaveChangesAsync();

            // Token oluştur
            var tokenResponse = _jwtTokenService.CreateTokenResponse(user);

            _logger.LogInformation("User logged in successfully - {UserNameOrEmail}", loginDto.UserNameOrEmail);
            return ApiResponse<TokenResponseDto>.SuccessResult(tokenResponse, "Giriş başarılı");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during login - {UserNameOrEmail}", loginDto.UserNameOrEmail);
            return ApiResponse<TokenResponseDto>.ErrorResult("Giriş işlemi sırasında bir hata oluştu");
        }
    }

    public async Task<ApiResponse<TokenResponseDto>> RegisterAsync(RegisterDto registerDto)
    {
        try
        {
            // Email kontrolü
            if (await IsEmailExistsAsync(registerDto.Email))
            {
                return ApiResponse<TokenResponseDto>.ErrorResult("Bu email adresi zaten kullanılmaktadır");
            }

            // Kullanıcı adı kontrolü
            if (await IsUserNameExistsAsync(registerDto.UserName))
            {
                return ApiResponse<TokenResponseDto>.ErrorResult("Bu kullanıcı adı zaten kullanılmaktadır");
            }

            // Şifreyi hashle
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // Yeni kullanıcı oluştur
            var user = new Kullanici
            {
                KullaniciAdi = registerDto.UserName,
                Email = registerDto.Email,
                Sifre = hashedPassword,
                AdSoyad = registerDto.FullName,
                Telefon = registerDto.Phone,
                IsletmeId = registerDto.IsletmeId,
                Rol = registerDto.Role,
                EmailOnaylandi = false, // Email onayı gerekli
                KayitTarihi = DateTime.Now,
                Aktif = true
            };

            _unitOfWork.Kullanicilar.Add(user);
            await _unitOfWork.SaveChangesAsync();

            // Email onay kodu gönder (şimdilik skip)
            // await SendEmailConfirmationAsync(user.Email);

            // Geçici olarak email'i onaylanmış olarak işaretle
            user.EmailOnaylandi = true;
            _unitOfWork.Kullanicilar.Update(user);
            await _unitOfWork.SaveChangesAsync();

            // Token oluştur
            var tokenResponse = _jwtTokenService.CreateTokenResponse(user);

            _logger.LogInformation("User registered successfully - {Email}", registerDto.Email);
            return ApiResponse<TokenResponseDto>.SuccessResult(tokenResponse, "Kayıt başarılı");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during registration - {Email}", registerDto.Email);
            return ApiResponse<TokenResponseDto>.ErrorResult("Kayıt işlemi sırasında bir hata oluştu");
        }
    }

    public async Task<ApiResponse<AuthResponseDto>> CustomerLoginAsync(CustomerLoginDto loginDto)
    {
        try
        {
            // Müşteriyi bul
            var customer = await _unitOfWork.Musteriler.FirstOrDefaultAsync(c => 
                c.Email == loginDto.Email && c.Aktif);

            if (customer == null)
            {
                _logger.LogWarning("Customer login attempt failed: Customer not found - {Email}", loginDto.Email);
                return ApiResponse<AuthResponseDto>.ErrorResult("Email veya şifre hatalı");
            }

            // Şifre kontrolü
            if (string.IsNullOrEmpty(customer.Sifre) || !BCrypt.Net.BCrypt.Verify(loginDto.Password, customer.Sifre))
            {
                _logger.LogWarning("Customer login attempt failed: Invalid password - {Email}", loginDto.Email);
                return ApiResponse<AuthResponseDto>.ErrorResult("Email veya şifre hatalı");
            }

            // Email onayı kontrolü
            if (!customer.EmailOnaylandi)
            {
                _logger.LogWarning("Customer login attempt failed: Email not confirmed - {Email}", loginDto.Email);
                return ApiResponse<AuthResponseDto>.ErrorResult("Email adresinizi onaylamanız gerekmektedir");
            }

            // Son giriş tarihini güncelle
            customer.SonGirisTarihi = DateTime.Now;
            _unitOfWork.Musteriler.Update(customer);
            await _unitOfWork.SaveChangesAsync();

            // Token oluştur
            var tokenResponse = _jwtTokenService.CreateTokenResponse(customer);

            _logger.LogInformation("Customer logged in successfully - {Email}", loginDto.Email);
            return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresAt = tokenResponse.ExpiresAt,
                User = tokenResponse.User
            }, "Giriş başarılı");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during customer login - {Email}", loginDto.Email);
            return ApiResponse<AuthResponseDto>.ErrorResult("Giriş işlemi sırasında bir hata oluştu");
        }
    }

    public async Task<ApiResponse<AuthResponseDto>> CustomerRegisterAsync(CustomerRegisterDto registerDto)
    {
        try
        {
            // Email kontrolü
            if (await IsEmailExistsAsync(registerDto.Email))
            {
                return ApiResponse<AuthResponseDto>.ErrorResult("Bu email adresi zaten kullanılmaktadır");
            }

            // Şifreyi hashle
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // Yeni müşteri oluştur
            var customer = new Musteri
            {
                Email = registerDto.Email,
                Sifre = hashedPassword,
                AdSoyad = registerDto.FullName,
                Telefon = registerDto.Phone,
                DogumTarihi = registerDto.BirthDate,
                Cinsiyet = registerDto.Gender,
                EmailBildirimi = registerDto.EmailNotification,
                SmsBildirimi = registerDto.SmsNotification,
                PazarlamaOnay = registerDto.MarketingConsent,
                MusteriTipi = "Yeni",
                EmailOnaylandi = false, // Email onayı gerekli
                KayitTarihi = DateTime.Now,
                Aktif = true
            };

            _unitOfWork.Musteriler.Add(customer);
            await _unitOfWork.SaveChangesAsync();

            // Email onay kodu gönder (şimdilik skip)
            // await SendEmailConfirmationAsync(customer.Email);

            // Geçici olarak email'i onaylanmış olarak işaretle
            customer.EmailOnaylandi = true;
            _unitOfWork.Musteriler.Update(customer);
            await _unitOfWork.SaveChangesAsync();

            // Token oluştur
            var tokenResponse = _jwtTokenService.CreateTokenResponse(customer);

            _logger.LogInformation("Customer registered successfully - {Email}", registerDto.Email);
            return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresAt = tokenResponse.ExpiresAt,
                User = tokenResponse.User
            }, "Kayıt başarılı");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during customer registration - {Email}", registerDto.Email);
            return ApiResponse<AuthResponseDto>.ErrorResult("Kayıt işlemi sırasında bir hata oluştu");
        }
    }

    public async Task<ApiResponse<bool>> LogoutAsync(int userId)
    {
        try
        {
            // Burada refresh token'ları iptal edebiliriz
            // Şimdilik basit bir log kaydı
            _logger.LogInformation("User logged out - UserId: {UserId}", userId);
            return ApiResponse<bool>.SuccessResult(true, "Çıkış başarılı");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during logout - UserId: {UserId}", userId);
            return ApiResponse<bool>.ErrorResult("Çıkış işlemi sırasında bir hata oluştu");
        }
    }

    public async Task<ApiResponse<bool>> CustomerLogoutAsync(int customerId)
    {
        try
        {
            _logger.LogInformation("Customer logged out - CustomerId: {CustomerId}", customerId);
            return ApiResponse<bool>.SuccessResult(true, "Çıkış başarılı");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during customer logout - CustomerId: {CustomerId}", customerId);
            return ApiResponse<bool>.ErrorResult("Çıkış işlemi sırasında bir hata oluştu");
        }
    }

    public async Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
    {
        try
        {
            var user = await _unitOfWork.Kullanicilar.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResult("Kullanıcı bulunamadı");
            }

            // Mevcut şifre kontrolü
            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.Sifre))
            {
                return ApiResponse<bool>.ErrorResult("Mevcut şifre hatalı");
            }

            // Yeni şifreyi hashle ve güncelle
            user.Sifre = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
            user.SonGuncelleme = DateTime.Now;

            _unitOfWork.Kullanicilar.Update(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Password changed successfully - UserId: {UserId}", userId);
            return ApiResponse<bool>.SuccessResult(true, "Şifre başarıyla değiştirildi");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during password change - UserId: {UserId}", userId);
            return ApiResponse<bool>.ErrorResult("Şifre değiştirme işlemi sırasında bir hata oluştu");
        }
    }

    // Diğer metodlar için placeholder implementasyonlar
    public Task<ApiResponse<TokenResponseDto>> RefreshTokenAsync(RefreshTokenDto refreshTokenDto)
    {
        // TODO: Refresh token implementasyonu
        throw new NotImplementedException();
    }

    public Task<ApiResponse<bool>> RevokeTokenAsync(string refreshToken)
    {
        // TODO: Token iptal implementasyonu
        throw new NotImplementedException();
    }

    public Task<ApiResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
    {
        // TODO: Şifre sıfırlama implementasyonu
        throw new NotImplementedException();
    }

    public Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        // TODO: Şifre sıfırlama onay implementasyonu
        throw new NotImplementedException();
    }

    public Task<ApiResponse<bool>> SendEmailConfirmationAsync(string email)
    {
        // TODO: Email onay kodu gönderme implementasyonu
        throw new NotImplementedException();
    }

    public Task<ApiResponse<bool>> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto)
    {
        // TODO: Email onaylama implementasyonu
        throw new NotImplementedException();
    }

    public async Task<ApiResponse<UserInfoDto>> GetCurrentUserAsync(int userId)
    {
        try
        {
            var user = await _unitOfWork.Kullanicilar.GetByIdWithIncludesAsync(userId, u => u.Isletme);
            if (user == null)
            {
                return ApiResponse<UserInfoDto>.ErrorResult("Kullanıcı bulunamadı");
            }

            var userInfo = new UserInfoDto
            {
                Id = user.Id,
                UserName = user.KullaniciAdi,
                Email = user.Email,
                FullName = user.AdSoyad,
                Phone = user.Telefon,
                Role = user.Rol,
                IsletmeId = user.IsletmeId,
                IsletmeAdi = user.Isletme?.IsletmeAdi,
                ProfilePhotoUrl = user.ProfilFotoUrl,
                EmailConfirmed = user.EmailOnaylandi,
                TwoFactorEnabled = user.IkiFaktorAktif
            };

            return ApiResponse<UserInfoDto>.SuccessResult(userInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting current user - UserId: {UserId}", userId);
            return ApiResponse<UserInfoDto>.ErrorResult("Kullanıcı bilgileri alınırken bir hata oluştu");
        }
    }

    public async Task<ApiResponse<CustomerInfoDto>> GetCurrentCustomerAsync(int customerId)
    {
        try
        {
            var customer = await _unitOfWork.Musteriler.GetByIdAsync(customerId);
            if (customer == null)
            {
                return ApiResponse<CustomerInfoDto>.ErrorResult("Müşteri bulunamadı");
            }

            var customerInfo = new CustomerInfoDto
            {
                Id = customer.Id,
                Email = customer.Email,
                FullName = customer.AdSoyad,
                Phone = customer.Telefon,
                BirthDate = customer.DogumTarihi,
                Gender = customer.Cinsiyet,
                ProfilePhotoUrl = customer.ProfilFotoUrl,
                CustomerType = customer.MusteriTipi,
                TotalSpent = customer.ToplamHarcama,
                AppointmentCount = customer.RandevuSayisi,
                EmailConfirmed = customer.EmailOnaylandi,
                EmailNotification = customer.EmailBildirimi,
                SmsNotification = customer.SmsBildirimi,
                MarketingConsent = customer.PazarlamaOnay
            };

            return ApiResponse<CustomerInfoDto>.SuccessResult(customerInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting current customer - CustomerId: {CustomerId}", customerId);
            return ApiResponse<CustomerInfoDto>.ErrorResult("Müşteri bilgileri alınırken bir hata oluştu");
        }
    }

    public Task<ApiResponse<UserInfoDto>> UpdateProfileAsync(int userId, UserInfoDto userInfo)
    {
        // TODO: Profil güncelleme implementasyonu
        throw new NotImplementedException();
    }

    public Task<ApiResponse<CustomerInfoDto>> UpdateCustomerProfileAsync(int customerId, CustomerInfoDto customerInfo)
    {
        // TODO: Müşteri profil güncelleme implementasyonu
        throw new NotImplementedException();
    }

    // Yardımcı metodlar
    public async Task<bool> IsEmailExistsAsync(string email)
    {
        var userExists = await _unitOfWork.Kullanicilar.AnyAsync(u => u.Email == email);
        var customerExists = await _unitOfWork.Musteriler.AnyAsync(c => c.Email == email);
        return userExists || customerExists;
    }

    public async Task<bool> IsUserNameExistsAsync(string userName)
    {
        return await _unitOfWork.Kullanicilar.AnyAsync(u => u.KullaniciAdi == userName);
    }

    public async Task<bool> ValidateUserCredentialsAsync(string userNameOrEmail, string password)
    {
        var user = await _unitOfWork.Kullanicilar.FirstOrDefaultAsync(u => 
            (u.KullaniciAdi == userNameOrEmail || u.Email == userNameOrEmail) && u.Aktif);

        return user != null && BCrypt.Net.BCrypt.Verify(password, user.Sifre);
    }

    public async Task<bool> ValidateCustomerCredentialsAsync(string email, string password)
    {
        var customer = await _unitOfWork.Musteriler.FirstOrDefaultAsync(c => 
            c.Email == email && c.Aktif);

        return customer != null && !string.IsNullOrEmpty(customer.Sifre) && 
               BCrypt.Net.BCrypt.Verify(password, customer.Sifre);
    }

    // Yeni interface method'ları
    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(UserLoginDto loginDto)
    {
        var loginResult = await LoginAsync(new LoginDto 
        { 
            UserNameOrEmail = loginDto.UserNameOrEmail, 
            Password = loginDto.Password, 
            RememberMe = loginDto.RememberMe 
        });

        if (loginResult.Success)
        {
            return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
            {
                AccessToken = loginResult.Data.AccessToken,
                RefreshToken = loginResult.Data.RefreshToken,
                ExpiresAt = loginResult.Data.ExpiresAt,
                User = loginResult.Data.User
            });
        }

        return ApiResponse<AuthResponseDto>.ErrorResult(loginResult.Message);
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(UserRegisterDto registerDto)
    {
        var registerResult = await RegisterAsync(new RegisterDto
        {
            UserName = registerDto.UserName,
            Email = registerDto.Email,
            Password = registerDto.Password,
            ConfirmPassword = registerDto.ConfirmPassword,
            FullName = registerDto.FullName,
            Phone = registerDto.Phone,
            IsletmeId = registerDto.IsletmeId,
            Role = registerDto.Role
        });

        if (registerResult.Success)
        {
            return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
            {
                AccessToken = registerResult.Data.AccessToken,
                RefreshToken = registerResult.Data.RefreshToken,
                ExpiresAt = registerResult.Data.ExpiresAt,
                User = registerResult.Data.User
            });
        }

        return ApiResponse<AuthResponseDto>.ErrorResult(registerResult.Message);
    }

    public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string accessToken, string refreshToken)
    {
        var refreshResult = await RefreshTokenAsync(new RefreshTokenDto { RefreshToken = refreshToken });

        if (refreshResult.Success)
        {
            return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
            {
                AccessToken = refreshResult.Data.AccessToken,
                RefreshToken = refreshResult.Data.RefreshToken,
                ExpiresAt = refreshResult.Data.ExpiresAt,
                User = refreshResult.Data.User
            });
        }

        return ApiResponse<AuthResponseDto>.ErrorResult(refreshResult.Message);
    }

    public async Task<ApiResponse<bool>> ForgotPasswordAsync(string email)
    {
        return await ForgotPasswordAsync(new ForgotPasswordDto { Email = email });
    }

    public async Task<ApiResponse<bool>> SendVerificationEmailAsync(int userId)
    {
        return ApiResponse<bool>.ErrorResult("Email doğrulama henüz implement edilmedi");
    }

    public async Task<ApiResponse<bool>> VerifyEmailAsync(string email, string token)
    {
        return ApiResponse<bool>.ErrorResult("Email doğrulama henüz implement edilmedi");
    }

    public async Task<ApiResponse<UserProfileDto>> GetUserProfileAsync(int userId)
    {
        try
        {
            var user = await _unitOfWork.Kullanicilar.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserProfileDto>.ErrorResult("Kullanıcı bulunamadı");
            }

            var profile = new UserProfileDto
            {
                Id = user.Id,
                UserName = user.KullaniciAdi,
                Email = user.Email,
                FullName = user.AdSoyad,
                Phone = user.Telefon,
                Role = user.Rol,
                IsletmeId = user.IsletmeId,
                EmailConfirmed = user.EmailOnaylandi,
                TwoFactorEnabled = false
            };

            return ApiResponse<UserProfileDto>.SuccessResult(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı profili getirilirken hata oluştu. User ID: {UserId}", userId);
            return ApiResponse<UserProfileDto>.ErrorResult("Profil bilgileri getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<UserProfileDto>> UpdateUserProfileAsync(int userId, UserProfileUpdateDto updateDto)
    {
        try
        {
            var user = await _unitOfWork.Kullanicilar.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserProfileDto>.ErrorResult("Kullanıcı bulunamadı");
            }

            user.AdSoyad = updateDto.FullName;
            user.Telefon = updateDto.Phone;
            user.SonGuncelleme = DateTime.Now;

            await _unitOfWork.SaveChangesAsync();

            return await GetUserProfileAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı profili güncellenirken hata oluştu. User ID: {UserId}", userId);
            return ApiResponse<UserProfileDto>.ErrorResult("Profil güncellenirken hata oluştu");
        }
    }

    public async Task<ApiResponse<List<string>>> GetUserRolesAsync(int userId)
    {
        try
        {
            var user = await _unitOfWork.Kullanicilar.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<List<string>>.ErrorResult("Kullanıcı bulunamadı");
            }

            var roles = new List<string> { user.Rol };
            return ApiResponse<List<string>>.SuccessResult(roles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı rolleri getirilirken hata oluştu. User ID: {UserId}", userId);
            return ApiResponse<List<string>>.ErrorResult("Roller getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<bool>> UpdateUserRolesAsync(int userId, List<string> roles)
    {
        try
        {
            var user = await _unitOfWork.Kullanicilar.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResult("Kullanıcı bulunamadı");
            }

            if (roles.Any())
            {
                user.Rol = roles.First();
                user.SonGuncelleme = DateTime.Now;
                await _unitOfWork.SaveChangesAsync();
            }

            return ApiResponse<bool>.SuccessResult(true, "Roller başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı rolleri güncellenirken hata oluştu. User ID: {UserId}", userId);
            return ApiResponse<bool>.ErrorResult("Roller güncellenirken hata oluştu");
        }
    }
}
