using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Temel API Controller sınıfı
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Başarılı response döndürür
    /// </summary>
    protected IActionResult Success<T>(T data, string message = "İşlem başarılı")
    {
        return Ok(ApiResponse<T>.SuccessResult(data, message));
    }

    /// <summary>
    /// Sayfalı başarılı response döndürür
    /// </summary>
    protected IActionResult Success<T>(T data, int totalCount, int pageNumber, int pageSize, string message = "İşlem başarılı")
    {
        return Ok(ApiResponse<T>.SuccessResult(data, totalCount, pageNumber, pageSize, message));
    }

    /// <summary>
    /// Hata response döndürür
    /// </summary>
    protected IActionResult Error<T>(string message, List<string>? errors = null)
    {
        return BadRequest(ApiResponse<T>.ErrorResult(message, errors));
    }

    /// <summary>
    /// Validation hataları için response döndürür
    /// </summary>
    protected IActionResult ValidationError<T>(List<string> errors)
    {
        return BadRequest(ApiResponse<T>.ValidationErrorResult(errors));
    }

    /// <summary>
    /// Bulunamadı response döndürür
    /// </summary>
    protected IActionResult NotFound<T>(string message = "Kayıt bulunamadı")
    {
        return NotFound(ApiResponse<T>.ErrorResult(message));
    }

    /// <summary>
    /// Yetkisiz erişim response döndürür
    /// </summary>
    protected IActionResult Unauthorized<T>(string message = "Bu işlem için yetkiniz bulunmamaktadır")
    {
        return Unauthorized(ApiResponse<T>.ErrorResult(message));
    }

    /// <summary>
    /// Sunucu hatası response döndürür
    /// </summary>
    protected IActionResult ServerError<T>(string message = "Sunucu hatası oluştu")
    {
        return StatusCode(500, ApiResponse<T>.ErrorResult(message));
    }

    /// <summary>
    /// Model state hatalarını liste olarak döndürür
    /// </summary>
    protected List<string> GetModelStateErrors()
    {
        var errors = new List<string>();
        
        foreach (var modelState in ModelState.Values)
        {
            foreach (var error in modelState.Errors)
            {
                errors.Add(error.ErrorMessage);
            }
        }
        
        return errors;
    }

    /// <summary>
    /// Mevcut kullanıcının ID'sini döndürür
    /// </summary>
    protected int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    /// <summary>
    /// Mevcut kullanıcının rolünü döndürür
    /// </summary>
    protected string? GetCurrentUserRole()
    {
        return User.FindFirst("Role")?.Value;
    }

    /// <summary>
    /// Mevcut kullanıcının işletme ID'sini döndürür
    /// </summary>
    protected int? GetCurrentUserIsletmeId()
    {
        var isletmeIdClaim = User.FindFirst("IsletmeId")?.Value;
        return int.TryParse(isletmeIdClaim, out var isletmeId) ? isletmeId : null;
    }

    /// <summary>
    /// Kullanıcının belirtilen role sahip olup olmadığını kontrol eder
    /// </summary>
    protected bool HasRole(string role)
    {
        return User.IsInRole(role);
    }

    /// <summary>
    /// Kullanıcının admin yetkisi olup olmadığını kontrol eder
    /// </summary>
    protected bool IsAdmin()
    {
        return HasRole("SistemAdmin") || HasRole("IsletmeAdmin");
    }

    /// <summary>
    /// Kullanıcının sistem admini olup olmadığını kontrol eder
    /// </summary>
    protected bool IsSistemAdmin()
    {
        return HasRole("SistemAdmin");
    }

    /// <summary>
    /// Kullanıcının işletme admini olup olmadığını kontrol eder
    /// </summary>
    protected bool IsIsletmeAdmin()
    {
        return HasRole("IsletmeAdmin");
    }

    /// <summary>
    /// Kullanıcının kuaför olup olmadığını kontrol eder
    /// </summary>
    protected bool IsKuafor()
    {
        return HasRole("Kuafor");
    }
}
