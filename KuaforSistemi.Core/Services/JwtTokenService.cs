using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;

namespace KuaforSistemi.Core.Services;

/// <summary>
/// JWT Token servisi implementation
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessTokenExpirationMinutes;
    private readonly int _refreshTokenExpirationDays;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
        _secretKey = _configuration["JWT:SecretKey"] ?? throw new ArgumentNullException("JWT:SecretKey");
        _issuer = _configuration["JWT:Issuer"] ?? throw new ArgumentNullException("JWT:Issuer");
        _audience = _configuration["JWT:Audience"] ?? throw new ArgumentNullException("JWT:Audience");
        _accessTokenExpirationMinutes = int.Parse(_configuration["JWT:AccessTokenExpirationMinutes"] ?? "60");
        _refreshTokenExpirationDays = int.Parse(_configuration["JWT:RefreshTokenExpirationDays"] ?? "7");
    }

    public string GenerateAccessToken(Kullanici user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.KullaniciAdi),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.GivenName, user.AdSoyad),
            new(ClaimTypes.Role, user.Rol),
            new("UserId", user.Id.ToString()),
            new("UserName", user.KullaniciAdi),
            new("FullName", user.AdSoyad),
            new("Role", user.Rol),
            new("UserType", "Employee")
        };

        if (user.IsletmeId.HasValue)
        {
            claims.Add(new Claim("IsletmeId", user.IsletmeId.Value.ToString()));
        }

        if (!string.IsNullOrEmpty(user.Telefon))
        {
            claims.Add(new Claim(ClaimTypes.MobilePhone, user.Telefon));
        }

        return GenerateToken(claims);
    }

    public string GenerateAccessToken(Musteri customer)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, customer.Id.ToString()),
            new(ClaimTypes.Email, customer.Email),
            new(ClaimTypes.GivenName, customer.AdSoyad),
            new(ClaimTypes.MobilePhone, customer.Telefon),
            new(ClaimTypes.Role, "Customer"),
            new("UserId", customer.Id.ToString()),
            new("FullName", customer.AdSoyad),
            new("Role", "Customer"),
            new("UserType", "Customer"),
            new("CustomerType", customer.MusteriTipi)
        };

        if (customer.IsletmeId.HasValue)
        {
            claims.Add(new Claim("IsletmeId", customer.IsletmeId.Value.ToString()));
        }

        return GenerateToken(claims);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)),
            ValidateLifetime = false // Burada false çünkü expired token'ı kontrol ediyoruz
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
        
        if (securityToken is not JwtSecurityToken jwtSecurityToken || 
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Invalid token");
        }

        return principal;
    }

    public bool ValidateToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = GetTokenValidationParameters();
            
            tokenHandler.ValidateToken(token, validationParameters, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public int? GetUserIdFromToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token);
            
            var userIdClaim = jwt.Claims.FirstOrDefault(x => x.Type == "UserId")?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }
        catch
        {
            return null;
        }
    }

    public string? GetUserRoleFromToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token);
            
            return jwt.Claims.FirstOrDefault(x => x.Type == "Role")?.Value;
        }
        catch
        {
            return null;
        }
    }

    public int? GetIsletmeIdFromToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token);
            
            var isletmeIdClaim = jwt.Claims.FirstOrDefault(x => x.Type == "IsletmeId")?.Value;
            return int.TryParse(isletmeIdClaim, out var isletmeId) ? isletmeId : null;
        }
        catch
        {
            return null;
        }
    }

    public TokenResponseDto CreateTokenResponse(Kullanici user)
    {
        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddMinutes(_accessTokenExpirationMinutes);

        return new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = new UserInfoDto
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
            }
        };
    }

    public TokenResponseDto CreateTokenResponse(Musteri customer)
    {
        var accessToken = GenerateAccessToken(customer);
        var refreshToken = GenerateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddMinutes(_accessTokenExpirationMinutes);

        return new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = new UserInfoDto
            {
                Id = customer.Id,
                UserName = customer.Email, // Müşteriler için email kullanıcı adı olarak
                Email = customer.Email,
                FullName = customer.AdSoyad,
                Phone = customer.Telefon,
                Role = "Customer",
                IsletmeId = customer.IsletmeId,
                IsletmeAdi = customer.Isletme?.IsletmeAdi,
                ProfilePhotoUrl = customer.ProfilFotoUrl,
                EmailConfirmed = customer.EmailOnaylandi,
                TwoFactorEnabled = false // Müşteriler için şimdilik false
            }
        };
    }

    private string GenerateToken(IEnumerable<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_accessTokenExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private TokenValidationParameters GetTokenValidationParameters()
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = _issuer,
            ValidAudience = _audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)),
            ClockSkew = TimeSpan.Zero
        };
    }
}
