using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Sepet yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SepetController : BaseApiController
{
    /// <summary>
    /// Müşteri sepetini getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Sepet özeti</returns>
    [HttpGet("{musteriId}")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetSepet(int musteriId)
    {
        try
        {
            // Yetki kontrolü - müşteri sadece kendi sepetini görebilir
            var currentUserId = GetCurrentUserId();
            if (!IsSistemAdmin() && currentUserId != musteriId)
            {
                return Unauthorized<SepetOzetDto>("Bu sepete erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock data
            var sepetUrunleri = new List<MusteriSepetiDto>
            {
                new MusteriSepetiDto
                {
                    SepetId = 1,
                    MusteriId = musteriId,
                    UrunId = 1,
                    Miktar = 2,
                    BirimFiyat = 150.00m,
                    ToplamFiyat = 300.00m,
                    EklenmeTarihi = DateTime.Now.AddDays(-2),
                    UrunAdi = "L'Oreal Şampuan",
                    UrunKodu = "LOR-SMP-001",
                    UrunResmi = "/images/products/loreal-sampuan.jpg",
                    MarkaAdi = "L'Oreal",
                    StokVarMi = true,
                    MevcutStok = 25,
                    IndirimFiyat = 120.00m
                },
                new MusteriSepetiDto
                {
                    SepetId = 2,
                    MusteriId = musteriId,
                    UrunId = 2,
                    Miktar = 1,
                    BirimFiyat = 300.00m,
                    ToplamFiyat = 300.00m,
                    EklenmeTarihi = DateTime.Now.AddDays(-1),
                    UrunAdi = "Wella Saç Boyası",
                    UrunKodu = "WEL-BOY-002",
                    UrunResmi = "/images/products/wella-boya.jpg",
                    MarkaAdi = "Wella",
                    StokVarMi = true,
                    MevcutStok = 15
                }
            };

            var araToplamTutar = sepetUrunleri.Sum(s => s.GecerliFiyat * s.Miktar);
            var indirimTutari = sepetUrunleri.Sum(s => s.IndirimVarMi ? (s.BirimFiyat - s.GecerliFiyat) * s.Miktar : 0);
            var kargoUcreti = araToplamTutar >= 500 ? 0 : 29.90m;

            var sepetOzet = new SepetOzetDto
            {
                MusteriId = musteriId,
                ToplamUrunSayisi = sepetUrunleri.Count,
                ToplamMiktar = sepetUrunleri.Sum(s => s.Miktar),
                AraToplamTutar = araToplamTutar,
                IndirimTutari = indirimTutari,
                KargoUcreti = kargoUcreti,
                ToplamTutar = araToplamTutar + kargoUcreti,
                SepetUrunleri = sepetUrunleri
            };

            return Success(sepetOzet);
        }
        catch (Exception ex)
        {
            return ServerError<SepetOzetDto>("Sepet getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepete ürün ekle
    /// </summary>
    /// <param name="ekleDto">Sepete ekleme bilgileri</param>
    /// <returns>Güncellenmiş sepet</returns>
    [HttpPost("add")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> SepeteEkle([FromBody] SepeteEkleDto ekleDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MusteriSepetiDto>(GetModelStateErrors());
        }

        try
        {
            // Yetki kontrolü
            var currentUserId = GetCurrentUserId();
            if (currentUserId != ekleDto.MusteriId)
            {
                return Unauthorized<MusteriSepetiDto>("Bu sepete ürün ekleme yetkiniz bulunmamaktadır");
            }

            // Geçici mock response
            var sepetUrunu = new MusteriSepetiDto
            {
                SepetId = new Random().Next(1000, 9999),
                MusteriId = ekleDto.MusteriId,
                UrunId = ekleDto.UrunId,
                UrunVaryantId = ekleDto.UrunVaryantId,
                Miktar = ekleDto.Miktar,
                BirimFiyat = 150.00m,
                ToplamFiyat = 150.00m * ekleDto.Miktar,
                EklenmeTarihi = DateTime.Now,
                UrunAdi = "Yeni Ürün",
                UrunKodu = "YEN-001",
                UrunResmi = "/images/products/default.jpg",
                MarkaAdi = "Test Marka",
                StokVarMi = true,
                MevcutStok = 50
            };

            return Success(sepetUrunu, "Ürün sepete başarıyla eklendi");
        }
        catch (Exception ex)
        {
            return ServerError<MusteriSepetiDto>("Ürün sepete eklenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepet ürün miktarını güncelle
    /// </summary>
    /// <param name="guncellemeDto">Güncelleme bilgileri</param>
    /// <returns>Güncellenmiş sepet ürünü</returns>
    [HttpPut("update")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> SepetGuncelle([FromBody] SepetGuncellemeDto guncellemeDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MusteriSepetiDto>(GetModelStateErrors());
        }

        try
        {
            // Geçici mock response
            var sepetUrunu = new MusteriSepetiDto
            {
                SepetId = guncellemeDto.SepetId,
                MusteriId = 1,
                UrunId = 1,
                Miktar = guncellemeDto.Miktar,
                BirimFiyat = 150.00m,
                ToplamFiyat = 150.00m * guncellemeDto.Miktar,
                EklenmeTarihi = DateTime.Now.AddDays(-1),
                UrunAdi = "Güncellenen Ürün",
                UrunKodu = "GUN-001",
                StokVarMi = true,
                MevcutStok = 50
            };

            return Success(sepetUrunu, "Sepet başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<MusteriSepetiDto>("Sepet güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepetten ürün çıkar
    /// </summary>
    /// <param name="sepetId">Sepet ID</param>
    /// <returns>Silme durumu</returns>
    [HttpDelete("{sepetId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> SepettenCikar(int sepetId)
    {
        try
        {
            // Geçici mock response
            return Success(true, "Ürün sepetten başarıyla çıkarıldı");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Ürün sepetten çıkarılırken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepeti temizle
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Temizleme durumu</returns>
    [HttpDelete("clear/{musteriId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> SepetTemizle(int musteriId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserId = GetCurrentUserId();
            if (currentUserId != musteriId)
            {
                return Unauthorized<bool>("Bu sepeti temizleme yetkiniz bulunmamaktadır");
            }

            // Geçici mock response
            return Success(true, "Sepet başarıyla temizlendi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Sepet temizlenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepet ürün sayısını getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Sepet ürün sayısı</returns>
    [HttpGet("count/{musteriId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetSepetUrunSayisi(int musteriId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserId = GetCurrentUserId();
            if (currentUserId != musteriId)
            {
                return Unauthorized<int>("Bu sepet bilgisine erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock response
            var urunSayisi = 3;
            return Success(urunSayisi);
        }
        catch (Exception ex)
        {
            return ServerError<int>("Sepet ürün sayısı getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepetteki ürünlerin stok durumunu kontrol et
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Stok kontrol sonucu</returns>
    [HttpGet("check-stock/{musteriId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> StokKontrolEt(int musteriId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserId = GetCurrentUserId();
            if (currentUserId != musteriId)
            {
                return Unauthorized<List<string>>("Bu sepet bilgisine erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock response - stok uyarıları
            var stokUyarilari = new List<string>
            {
                "Wella Saç Boyası ürününden sadece 2 adet kaldı",
                "Schwarzkopf Maske ürünü stokta bulunmuyor"
            };

            return Success(stokUyarilari);
        }
        catch (Exception ex)
        {
            return ServerError<List<string>>("Stok kontrolü yapılırken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepete hızlı ürün ekleme (tek tıkla)
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <param name="urunId">Ürün ID</param>
    /// <returns>Ekleme durumu</returns>
    [HttpPost("quick-add/{musteriId}/{urunId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> HizliSepeteEkle(int musteriId, int urunId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserId = GetCurrentUserId();
            if (currentUserId != musteriId)
            {
                return Unauthorized<bool>("Bu sepete ürün ekleme yetkiniz bulunmamaktadır");
            }

            // Geçici mock response
            return Success(true, "Ürün sepete başarıyla eklendi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Ürün sepete eklenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sepetteki benzer ürünleri öner
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Önerilen ürünler</returns>
    [HttpGet("recommendations/{musteriId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetOnerilenUrunler(int musteriId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserId = GetCurrentUserId();
            if (currentUserId != musteriId)
            {
                return Unauthorized<List<PopulerUrunDto>>("Bu önerilere erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock data
            var onerilenUrunler = new List<PopulerUrunDto>
            {
                new PopulerUrunDto
                {
                    UrunId = 10,
                    UrunAdi = "L'Oreal Saç Kremi",
                    UrunKodu = "LOR-KRM-001",
                    UrunResmi = "/images/products/loreal-krem.jpg",
                    MarkaAdi = "L'Oreal",
                    Fiyat = 85.00m,
                    IndirimFiyat = 68.00m,
                    SatisMiktari = 245,
                    FavoriSayisi = 89
                },
                new PopulerUrunDto
                {
                    UrunId = 11,
                    UrunAdi = "Wella Saç Spreyi",
                    UrunKodu = "WEL-SPR-001",
                    UrunResmi = "/images/products/wella-sprey.jpg",
                    MarkaAdi = "Wella",
                    Fiyat = 120.00m,
                    SatisMiktari = 156,
                    FavoriSayisi = 67
                }
            };

            return Success(onerilenUrunler);
        }
        catch (Exception ex)
        {
            return ServerError<List<PopulerUrunDto>>("Önerilen ürünler getirilirken bir hata oluştu");
        }
    }
}
