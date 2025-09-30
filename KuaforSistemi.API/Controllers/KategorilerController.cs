using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Kategori yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class KategorilerController : BaseApiController
{
    /// <summary>
    /// Tüm kategorileri getir
    /// </summary>
    /// <returns>Kategori listesi</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            // Geçici mock data
            var kategoriler = new List<KategoriDto>
            {
                new KategoriDto
                {
                    KategoriId = 1,
                    KategoriAdi = "Saç Bakımı",
                    KategoriSlug = "sac-bakimi",
                    Aciklama = "Saç bakım ürünleri",
                    ResimUrl = "/images/categories/sac-bakimi.jpg",
                    AnasayfadaGoster = true,
                    PopulerMi = true,
                    UrunSayisi = 25,
                    AltKategoriler = new List<KategoriDto>
                    {
                        new KategoriDto
                        {
                            KategoriId = 11,
                            KategoriAdi = "Şampuan",
                            KategoriSlug = "sampuan",
                            UstKategoriId = 1,
                            UrunSayisi = 12
                        },
                        new KategoriDto
                        {
                            KategoriId = 12,
                            KategoriAdi = "Saç Kremi",
                            KategoriSlug = "sac-kremi",
                            UstKategoriId = 1,
                            UrunSayisi = 8
                        }
                    }
                },
                new KategoriDto
                {
                    KategoriId = 2,
                    KategoriAdi = "Cilt Bakımı",
                    KategoriSlug = "cilt-bakimi",
                    Aciklama = "Cilt bakım ürünleri",
                    ResimUrl = "/images/categories/cilt-bakimi.jpg",
                    AnasayfadaGoster = true,
                    PopulerMi = true,
                    UrunSayisi = 18
                },
                new KategoriDto
                {
                    KategoriId = 3,
                    KategoriAdi = "Makyaj",
                    KategoriSlug = "makyaj",
                    Aciklama = "Makyaj ürünleri",
                    ResimUrl = "/images/categories/makyaj.jpg",
                    AnasayfadaGoster = false,
                    PopulerMi = false,
                    UrunSayisi = 32
                }
            };

            return Success(kategoriler);
        }
        catch (Exception ex)
        {
            return ServerError<List<KategoriDto>>("Kategoriler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Kategori detayını getir
    /// </summary>
    /// <param name="id">Kategori ID</param>
    /// <returns>Kategori detayı</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Geçici mock data
            var kategori = new KategoriDto
            {
                KategoriId = id,
                KategoriAdi = "Saç Bakımı",
                KategoriSlug = "sac-bakimi",
                Aciklama = "Saç bakım ürünleri kategorisi",
                ResimUrl = "/images/categories/sac-bakimi.jpg",
                AnasayfadaGoster = true,
                PopulerMi = true,
                MetaTitle = "Saç Bakım Ürünleri",
                MetaDescription = "En kaliteli saç bakım ürünleri burada",
                UrunSayisi = 25
            };

            return Success(kategori);
        }
        catch (Exception ex)
        {
            return ServerError<KategoriDto>("Kategori getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni kategori oluştur
    /// </summary>
    /// <param name="createDto">Kategori bilgileri</param>
    /// <returns>Oluşturulan kategori</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,SistemAdmin")]
    public async Task<IActionResult> Create([FromBody] KategoriCreateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<KategoriDto>(GetModelStateErrors());
        }

        try
        {
            // Slug oluştur
            var slug = createDto.KategoriSlug ?? createDto.KategoriAdi.ToLower()
                .Replace(" ", "-")
                .Replace("ç", "c")
                .Replace("ğ", "g")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ü", "u");

            // Geçici mock response
            var kategori = new KategoriDto
            {
                KategoriId = new Random().Next(1000, 9999),
                KategoriAdi = createDto.KategoriAdi,
                KategoriSlug = slug,
                Aciklama = createDto.Aciklama,
                UstKategoriId = createDto.UstKategoriId,
                ResimUrl = createDto.ResimUrl,
                IconClass = createDto.IconClass,
                SiraNo = createDto.SiraNo,
                AnasayfadaGoster = createDto.AnasayfadaGoster,
                PopulerMi = createDto.PopulerMi,
                MetaTitle = createDto.MetaTitle,
                MetaDescription = createDto.MetaDescription,
                UrunSayisi = 0
            };

            return Success(kategori, "Kategori başarıyla oluşturuldu");
        }
        catch (Exception ex)
        {
            return ServerError<KategoriDto>("Kategori oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// Kategori güncelle
    /// </summary>
    /// <param name="id">Kategori ID</param>
    /// <param name="updateDto">Güncellenmiş kategori bilgileri</param>
    /// <returns>Güncellenmiş kategori</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SistemAdmin")]
    public async Task<IActionResult> Update(int id, [FromBody] KategoriCreateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<KategoriDto>(GetModelStateErrors());
        }

        try
        {
            // Geçici mock response
            var kategori = new KategoriDto
            {
                KategoriId = id,
                KategoriAdi = updateDto.KategoriAdi,
                KategoriSlug = updateDto.KategoriSlug,
                Aciklama = updateDto.Aciklama,
                UstKategoriId = updateDto.UstKategoriId,
                ResimUrl = updateDto.ResimUrl,
                IconClass = updateDto.IconClass,
                SiraNo = updateDto.SiraNo,
                AnasayfadaGoster = updateDto.AnasayfadaGoster,
                PopulerMi = updateDto.PopulerMi,
                MetaTitle = updateDto.MetaTitle,
                MetaDescription = updateDto.MetaDescription,
                UrunSayisi = 15
            };

            return Success(kategori, "Kategori başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<KategoriDto>("Kategori güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Kategori sil
    /// </summary>
    /// <param name="id">Kategori ID</param>
    /// <returns>Silme durumu</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SistemAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            // Geçici mock response
            return Success(true, "Kategori başarıyla silindi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Kategori silinirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Ana sayfa kategorilerini getir
    /// </summary>
    /// <returns>Ana sayfa kategori listesi</returns>
    [HttpGet("homepage")]
    [AllowAnonymous]
    public async Task<IActionResult> GetHomepageCategories()
    {
        try
        {
            // Geçici mock data
            var kategoriler = new List<KategoriDto>
            {
                new KategoriDto
                {
                    KategoriId = 1,
                    KategoriAdi = "Saç Bakımı",
                    KategoriSlug = "sac-bakimi",
                    ResimUrl = "/images/categories/sac-bakimi.jpg",
                    IconClass = "fas fa-cut",
                    UrunSayisi = 25
                },
                new KategoriDto
                {
                    KategoriId = 2,
                    KategoriAdi = "Cilt Bakımı",
                    KategoriSlug = "cilt-bakimi",
                    ResimUrl = "/images/categories/cilt-bakimi.jpg",
                    IconClass = "fas fa-spa",
                    UrunSayisi = 18
                }
            };

            return Success(kategoriler);
        }
        catch (Exception ex)
        {
            return ServerError<List<KategoriDto>>("Ana sayfa kategorileri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Popüler kategorileri getir
    /// </summary>
    /// <returns>Popüler kategori listesi</returns>
    [HttpGet("popular")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPopularCategories()
    {
        try
        {
            // Geçici mock data
            var kategoriler = new List<KategoriDto>
            {
                new KategoriDto
                {
                    KategoriId = 1,
                    KategoriAdi = "Saç Bakımı",
                    KategoriSlug = "sac-bakimi",
                    UrunSayisi = 25
                },
                new KategoriDto
                {
                    KategoriId = 2,
                    KategoriAdi = "Cilt Bakımı",
                    KategoriSlug = "cilt-bakimi",
                    UrunSayisi = 18
                }
            };

            return Success(kategoriler);
        }
        catch (Exception ex)
        {
            return ServerError<List<KategoriDto>>("Popüler kategoriler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Kategori hiyerarşisini getir
    /// </summary>
    /// <returns>Hiyerarşik kategori listesi</returns>
    [HttpGet("hierarchy")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCategoryHierarchy()
    {
        try
        {
            // Geçici mock data - sadece ana kategoriler
            var kategoriler = new List<KategoriDto>
            {
                new KategoriDto
                {
                    KategoriId = 1,
                    KategoriAdi = "Saç Bakımı",
                    KategoriSlug = "sac-bakimi",
                    AltKategoriler = new List<KategoriDto>
                    {
                        new KategoriDto { KategoriId = 11, KategoriAdi = "Şampuan", UstKategoriId = 1 },
                        new KategoriDto { KategoriId = 12, KategoriAdi = "Saç Kremi", UstKategoriId = 1 }
                    }
                },
                new KategoriDto
                {
                    KategoriId = 2,
                    KategoriAdi = "Cilt Bakımı",
                    KategoriSlug = "cilt-bakimi",
                    AltKategoriler = new List<KategoriDto>
                    {
                        new KategoriDto { KategoriId = 21, KategoriAdi = "Temizlik", UstKategoriId = 2 },
                        new KategoriDto { KategoriId = 22, KategoriAdi = "Nemlendirici", UstKategoriId = 2 }
                    }
                }
            };

            return Success(kategoriler);
        }
        catch (Exception ex)
        {
            return ServerError<List<KategoriDto>>("Kategori hiyerarşisi getirilirken bir hata oluştu");
        }
    }
}
