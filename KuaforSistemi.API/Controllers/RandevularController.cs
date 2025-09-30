using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Randevu yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RandevularController : BaseApiController
{
    /// <summary>
    /// Randevu detayını getir
    /// </summary>
    /// <param name="id">Randevu ID</param>
    /// <returns>Randevu detayı</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRandevu(int id)
    {
        try
        {
            // Geçici mock data
            var randevu = new RandevuDto
            {
                RandevuId = id,
                IsletmeId = 1,
                MusteriId = 1,
                KuaforId = 1,
                HizmetId = 1,
                RandevuTarihi = DateTime.Today.AddDays(1),
                RandevuSaati = new TimeSpan(10, 0, 0),
                BitisSaati = new TimeSpan(11, 0, 0),
                Durum = "Onaylandi",
                Fiyat = 150.00m,
                ToplamTutar = 150.00m,
                OdemeDurumu = "Beklemede",
                OnlineRandevuMu = true,
                IsletmeAdi = "Test Kuaför",
                MusteriAdi = "Test Müşteri",
                KuaforAdi = "Test Kuaför",
                HizmetAdi = "Saç Kesimi"
            };

            return Success(randevu);
        }
        catch (Exception ex)
        {
            return ServerError<RandevuDto>("Randevu getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Randevu listesi getir (sayfalı)
    /// </summary>
    /// <param name="searchDto">Arama parametreleri</param>
    /// <returns>Sayfalı randevu listesi</returns>
    [HttpPost("search")]
    public async Task<IActionResult> GetRandevular([FromBody] RandevuSearchDto searchDto)
    {
        try
        {
            // Geçici mock data
            var randevular = new List<RandevuDto>
            {
                new RandevuDto
                {
                    RandevuId = 1,
                    IsletmeId = 1,
                    MusteriId = 1,
                    KuaforId = 1,
                    HizmetId = 1,
                    RandevuTarihi = DateTime.Today.AddDays(1),
                    RandevuSaati = new TimeSpan(10, 0, 0),
                    BitisSaati = new TimeSpan(11, 0, 0),
                    Durum = "Onaylandi",
                    Fiyat = 150.00m,
                    ToplamTutar = 150.00m,
                    OdemeDurumu = "Beklemede",
                    OnlineRandevuMu = true,
                    IsletmeAdi = "Test Kuaför",
                    MusteriAdi = "Test Müşteri",
                    KuaforAdi = "Test Kuaför",
                    HizmetAdi = "Saç Kesimi"
                }
            };

            var result = new PagedResult<RandevuDto>
            {
                Items = randevular,
                TotalCount = randevular.Count
            };

            return Success(result);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResult<RandevuDto>>("Randevular getirilirken bir hata oluştu");
        }
    }
}