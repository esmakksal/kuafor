using System.Security.Claims;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;

namespace KuaforSistemi.Core.Interfaces;

/// <summary>
/// JWT Token servisi interface
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Kullanıcı için JWT token oluşturur
    /// </summary>
    string GenerateAccessToken(Kullanici user);
    
    /// <summary>
    /// Müşteri için JWT token oluşturur
    /// </summary>
    string GenerateAccessToken(Musteri customer);
    
    /// <summary>
    /// Refresh token oluşturur
    /// </summary>
    string GenerateRefreshToken();
    
    /// <summary>
    /// Token'dan claims'leri okur
    /// </summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    
    /// <summary>
    /// Token'ın geçerli olup olmadığını kontrol eder
    /// </summary>
    bool ValidateToken(string token);
    
    /// <summary>
    /// Token'dan kullanıcı ID'sini alır
    /// </summary>
    int? GetUserIdFromToken(string token);
    
    /// <summary>
    /// Token'dan kullanıcı rolünü alır
    /// </summary>
    string? GetUserRoleFromToken(string token);
    
    /// <summary>
    /// Token'dan işletme ID'sini alır
    /// </summary>
    int? GetIsletmeIdFromToken(string token);
    
    /// <summary>
    /// Kullanıcı için tam token response oluşturur
    /// </summary>
    TokenResponseDto CreateTokenResponse(Kullanici user);
    
    /// <summary>
    /// Müşteri için tam token response oluşturur
    /// </summary>
    TokenResponseDto CreateTokenResponse(Musteri customer);
}
