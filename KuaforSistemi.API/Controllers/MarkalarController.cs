using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Marka yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MarkalarController : BaseApiController
{
    /// <summary>
    /// Tüm markaları getir
    /// </summary>
    /// <returns>Marka listesi</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            // Geçici mock data
            var markalar = new List<MarkaDto>
            {
                new MarkaDto
                {
                    MarkaId = 1,
                    MarkaAdi = "L'Oréal",
                    MarkaSlug = "loreal",
                    Aciklama = "Dünyaca ünlü kozmetik markası",
                    LogoUrl = "/images/brands/loreal.jpg",
                    Website = "https://www.loreal.com",
                    Ulke = "Fransa",
                    PopulerMi = true,
                    SiraNo = 1,
                    UrunSayisi = 45
                },
                new MarkaDto
                {
                    MarkaId = 2,
                    MarkaAdi = "Garnier",
                    MarkaSlug = "garnier",
                    Aciklama = "Doğal güzellik ürünleri",
                    LogoUrl = "/images/brands/garnier.jpg",
                    Website = "https://www.garnier.com",
                    Ulke = "Fransa",
                    PopulerMi = true,
                    SiraNo = 2,
                    UrunSayisi = 32
                },
                new MarkaDto
                {
                    MarkaId = 3,
                    MarkaAdi = "Nivea",
                    MarkaSlug = "nivea",
                    Aciklama = "Cilt bakım uzmanı",
                    LogoUrl = "/images/brands/nivea.jpg",
                    Website = "https://www.nivea.com",
                    Ulke = "Almanya",
                    PopulerMi = true,
                    SiraNo = 3,
                    UrunSayisi = 28
                },
                new MarkaDto
                {
                    MarkaId = 4,
                    MarkaAdi = "Schwarzkopf",
                    MarkaSlug = "schwarzkopf",
                    Aciklama = "Profesyonel saç bakımı",
                    LogoUrl = "/images/brands/schwarzkopf.jpg",
                    Website = "https://www.schwarzkopf.com",
                    Ulke = "Almanya",
                    PopulerMi = false,
                    SiraNo = 4,
                    UrunSayisi = 22
                }
            };

            return Success(markalar);
        }
        catch (Exception ex)
        {
            return ServerError<List<MarkaDto>>("Markalar getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Marka detayını getir
    /// </summary>
    /// <param name="id">Marka ID</param>
    /// <returns>Marka detayı</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Geçici mock data
            var marka = new MarkaDto
            {
                MarkaId = id,
                MarkaAdi = "L'Oréal",
                MarkaSlug = "loreal",
                Aciklama = "Dünyaca ünlü kozmetik markası. 1909 yılından beri güzellik dünyasında öncü.",
                LogoUrl = "/images/brands/loreal.jpg",
                Website = "https://www.loreal.com",
                Ulke = "Fransa",
                PopulerMi = true,
                SiraNo = 1,
                UrunSayisi = 45
            };

            return Success(marka);
        }
        catch (Exception ex)
        {
            return ServerError<MarkaDto>("Marka getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni marka oluştur
    /// </summary>
    /// <param name="createDto">Marka bilgileri</param>
    /// <returns>Oluşturulan marka</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,SistemAdmin")]
    public async Task<IActionResult> Create([FromBody] MarkaCreateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MarkaDto>(GetModelStateErrors());
        }

        try
        {
            // Slug oluştur
            var slug = createDto.MarkaSlug ?? createDto.MarkaAdi.ToLower()
                .Replace(" ", "-")
                .Replace("'", "")
                .Replace("ç", "c")
                .Replace("ğ", "g")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ü", "u");

            // Geçici mock response
            var marka = new MarkaDto
            {
                MarkaId = new Random().Next(1000, 9999),
                MarkaAdi = createDto.MarkaAdi,
                MarkaSlug = slug,
                Aciklama = createDto.Aciklama,
                LogoUrl = createDto.LogoUrl,
                Website = createDto.Website,
                Ulke = createDto.Ulke,
                PopulerMi = createDto.PopulerMi,
                SiraNo = createDto.SiraNo,
                UrunSayisi = 0
            };

            return Success(marka, "Marka başarıyla oluşturuldu");
        }
        catch (Exception ex)
        {
            return ServerError<MarkaDto>("Marka oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// Marka güncelle
    /// </summary>
    /// <param name="id">Marka ID</param>
    /// <param name="updateDto">Güncellenmiş marka bilgileri</param>
    /// <returns>Güncellenmiş marka</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SistemAdmin")]
    public async Task<IActionResult> Update(int id, [FromBody] MarkaCreateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MarkaDto>(GetModelStateErrors());
        }

        try
        {
            // Geçici mock response
            var marka = new MarkaDto
            {
                MarkaId = id,
                MarkaAdi = updateDto.MarkaAdi,
                MarkaSlug = updateDto.MarkaSlug,
                Aciklama = updateDto.Aciklama,
                LogoUrl = updateDto.LogoUrl,
                Website = updateDto.Website,
                Ulke = updateDto.Ulke,
                PopulerMi = updateDto.PopulerMi,
                SiraNo = updateDto.SiraNo,
                UrunSayisi = 25
            };

            return Success(marka, "Marka başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<MarkaDto>("Marka güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Marka sil
    /// </summary>
    /// <param name="id">Marka ID</param>
    /// <returns>Silme durumu</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SistemAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            // Geçici mock response
            return Success(true, "Marka başarıyla silindi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Marka silinirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Popüler markaları getir
    /// </summary>
    /// <returns>Popüler marka listesi</returns>
    [HttpGet("popular")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPopularBrands()
    {
        try
        {
            // Geçici mock data
            var markalar = new List<MarkaDto>
            {
                new MarkaDto
                {
                    MarkaId = 1,
                    MarkaAdi = "L'Oréal",
                    MarkaSlug = "loreal",
                    LogoUrl = "/images/brands/loreal.jpg",
                    UrunSayisi = 45
                },
                new MarkaDto
                {
                    MarkaId = 2,
                    MarkaAdi = "Garnier",
                    MarkaSlug = "garnier",
                    LogoUrl = "/images/brands/garnier.jpg",
                    UrunSayisi = 32
                },
                new MarkaDto
                {
                    MarkaId = 3,
                    MarkaAdi = "Nivea",
                    MarkaSlug = "nivea",
                    LogoUrl = "/images/brands/nivea.jpg",
                    UrunSayisi = 28
                }
            };

            return Success(markalar);
        }
        catch (Exception ex)
        {
            return ServerError<List<MarkaDto>>("Popüler markalar getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Ülkeye göre markaları getir
    /// </summary>
    /// <param name="ulke">Ülke adı</param>
    /// <returns>Ülkeye göre marka listesi</returns>
    [HttpGet("by-country/{ulke}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCountry(string ulke)
    {
        try
        {
            // Geçici mock data
            var markalar = new List<MarkaDto>();

            if (ulke.ToLower() == "fransa")
            {
                markalar.AddRange(new[]
                {
                    new MarkaDto
                    {
                        MarkaId = 1,
                        MarkaAdi = "L'Oréal",
                        MarkaSlug = "loreal",
                        Ulke = "Fransa",
                        UrunSayisi = 45
                    },
                    new MarkaDto
                    {
                        MarkaId = 2,
                        MarkaAdi = "Garnier",
                        MarkaSlug = "garnier",
                        Ulke = "Fransa",
                        UrunSayisi = 32
                    }
                });
            }
            else if (ulke.ToLower() == "almanya")
            {
                markalar.AddRange(new[]
                {
                    new MarkaDto
                    {
                        MarkaId = 3,
                        MarkaAdi = "Nivea",
                        MarkaSlug = "nivea",
                        Ulke = "Almanya",
                        UrunSayisi = 28
                    },
                    new MarkaDto
                    {
                        MarkaId = 4,
                        MarkaAdi = "Schwarzkopf",
                        MarkaSlug = "schwarzkopf",
                        Ulke = "Almanya",
                        UrunSayisi = 22
                    }
                });
            }

            return Success(markalar);
        }
        catch (Exception ex)
        {
            return ServerError<List<MarkaDto>>("Ülkeye göre markalar getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Marka arama
    /// </summary>
    /// <param name="searchTerm">Arama terimi</param>
    /// <returns>Arama sonuçları</returns>
    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
        {
            return Error<List<MarkaDto>>("Arama terimi gereklidir");
        }

        try
        {
            // Geçici mock data
            var tumMarkalar = new List<MarkaDto>
            {
                new MarkaDto { MarkaId = 1, MarkaAdi = "L'Oréal", MarkaSlug = "loreal" },
                new MarkaDto { MarkaId = 2, MarkaAdi = "Garnier", MarkaSlug = "garnier" },
                new MarkaDto { MarkaId = 3, MarkaAdi = "Nivea", MarkaSlug = "nivea" },
                new MarkaDto { MarkaId = 4, MarkaAdi = "Schwarzkopf", MarkaSlug = "schwarzkopf" }
            };

            var filtreliMarkalar = tumMarkalar
                .Where(m => m.MarkaAdi.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Success(filtreliMarkalar);
        }
        catch (Exception ex)
        {
            return ServerError<List<MarkaDto>>("Marka arama yapılırken bir hata oluştu");
        }
    }
}
