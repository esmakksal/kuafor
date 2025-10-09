using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Core.DTOs;
using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.API.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    public class RaporlarController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;

        public RaporlarController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Dashboard istatistikleri
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var stats = new DashboardStatsDto();

                // Toplam müşteri sayısı
                stats.ToplamMusteri = await _unitOfWork.Musteriler.CountAsync();

                // Toplam randevu sayısı
                stats.ToplamRandevu = await _unitOfWork.Randevular.CountAsync();

                // Toplam sipariş sayısı
                stats.ToplamSiparis = await _unitOfWork.Siparisler.CountAsync();

                // Toplam gelir (siparişlerden)
                var siparisler = await _unitOfWork.Siparisler.GetAllAsync();
                stats.ToplamGelir = siparisler?.Sum(s => s.ToplamTutar) ?? 0;

                // Bu ayki gelir
                var buAyBaslangic = DateTime.Now.AddDays(-DateTime.Now.Day + 1);
                var buAySiparisler = siparisler?.Where(s => s.SiparisTarihi >= buAyBaslangic);
                stats.BuAyGelir = buAySiparisler?.Sum(s => s.ToplamTutar) ?? 0;

                // Aktif kampanya sayısı
                stats.AktifKampanya = await _unitOfWork.Kampanyalar.CountAsync(k => k.Aktif);

                // Toplam ürün sayısı
                stats.ToplamUrun = await _unitOfWork.Urunler.CountAsync();

                // Düşük stoklu ürünler
                var stoklar = await _unitOfWork.Stok.GetAllAsync();
                stats.DusukStok = stoklar?.Count(s => s.MevcutStok < 10) ?? 0;

                return Ok(ApiResponse<DashboardStatsDto>.Success(stats));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<DashboardStatsDto>.Error($"Dashboard istatistikleri alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Aylık gelir raporu
        /// </summary>
        [HttpGet("gelir/aylik")]
        public async Task<IActionResult> GetAylikGelirRaporu([FromQuery] int yil = 0)
        {
            try
            {
                if (yil == 0) yil = DateTime.Now.Year;

                var siparisler = await _unitOfWork.Siparisler.GetAllAsync();
                var aylikGelirler = new List<AylikGelirDto>();

                for (int ay = 1; ay <= 12; ay++)
                {
                    var ayBaslangic = new DateTime(yil, ay, 1);
                    var aySonu = ayBaslangic.AddMonths(1).AddDays(-1);

                    var aySiparisleri = siparisler?.Where(s => 
                        s.SiparisTarihi >= ayBaslangic && 
                        s.SiparisTarihi <= aySonu);

                    var toplamGelir = aySiparisleri?.Sum(s => s.ToplamTutar) ?? 0;
                    var siparisSayisi = aySiparisleri?.Count() ?? 0;

                    aylikGelirler.Add(new AylikGelirDto
                    {
                        Ay = ay,
                        AyAdi = ayBaslangic.ToString("MMMM"),
                        ToplamGelir = toplamGelir,
                        SiparisSayisi = siparisSayisi,
                        OrtalamaSiparisTutari = siparisSayisi > 0 ? toplamGelir / siparisSayisi : 0
                    });
                }

                return Ok(ApiResponse<List<AylikGelirDto>>.Success(aylikGelirler));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<AylikGelirDto>>.Error($"Aylık gelir raporu alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Müşteri analiz raporu
        /// </summary>
        [HttpGet("musteri/analiz")]
        public async Task<IActionResult> GetMusteriAnalizRaporu()
        {
            try
            {
                var musteriler = await _unitOfWork.Musteriler.GetAllAsync();
                var randevular = await _unitOfWork.Randevular.GetAllAsync();
                var siparisler = await _unitOfWork.Siparisler.GetAllAsync();

                var analiz = new MusteriAnalizDto
                {
                    ToplamMusteri = musteriler?.Count() ?? 0,
                    AktifMusteri = musteriler?.Count(m => m.Aktif) ?? 0,
                    VipMusteri = musteriler?.Count(m => m.MusteriTipi == "VIP") ?? 0,
                    YeniMusteri = musteriler?.Count(m => m.KayitTarihi >= DateTime.Now.AddMonths(-1)) ?? 0,
                    OrtalamaHarcama = musteriler?.Average(m => m.ToplamHarcama) ?? 0,
                    EnCokHarcayanMusteri = musteriler?.OrderByDescending(m => m.ToplamHarcama).FirstOrDefault()?.AdSoyad ?? "Yok",
                    EnCokHarcayanTutar = musteriler?.Max(m => m.ToplamHarcama) ?? 0
                };

                // Şehir bazında dağılım
                analiz.SehirDagilimi = musteriler?.GroupBy(m => m.Sehir)
                    .Select(g => new SehirDagilimDto
                    {
                        Sehir = g.Key ?? "Belirtilmemiş",
                        MusteriSayisi = g.Count(),
                        ToplamHarcama = g.Sum(m => m.ToplamHarcama)
                    })
                    .OrderByDescending(s => s.MusteriSayisi)
                    .ToList() ?? new List<SehirDagilimDto>();

                return Ok(ApiResponse<MusteriAnalizDto>.Success(analiz));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<MusteriAnalizDto>.Error($"Müşteri analiz raporu alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Hizmet performans raporu
        /// </summary>
        [HttpGet("hizmet/performans")]
        public async Task<IActionResult> GetHizmetPerformansRaporu([FromQuery] DateTime? baslangicTarihi = null, [FromQuery] DateTime? bitisTarihi = null)
        {
            try
            {
                if (!baslangicTarihi.HasValue) baslangicTarihi = DateTime.Now.AddMonths(-1);
                if (!bitisTarihi.HasValue) bitisTarihi = DateTime.Now;

                var hizmetler = await _unitOfWork.Hizmetler.GetAllAsync();
                var randevular = await _unitOfWork.Randevular.GetAllAsync();

                var hizmetRandevulari = randevular?.Where(r => 
                    r.RandevuTarihi >= baslangicTarihi && 
                    r.RandevuTarihi <= bitisTarihi);

                var performansRaporu = hizmetler?.Select(h => new HizmetPerformansDto
                {
                    HizmetId = h.HizmetId,
                    HizmetAdi = h.HizmetAdi,
                    Kategori = h.Kategori,
                    Fiyat = h.Fiyat,
                    RandevuSayisi = hizmetRandevulari?.Count(r => r.HizmetId == h.HizmetId) ?? 0,
                    ToplamGelir = hizmetRandevulari?.Where(r => r.HizmetId == h.HizmetId).Sum(r => r.ToplamTutar) ?? 0,
                    OrtalamaPuan = 4.5 // Bu değer HizmetDegerlendirme tablosundan gelecek
                })
                .OrderByDescending(h => h.RandevuSayisi)
                .ToList() ?? new List<HizmetPerformansDto>();

                return Ok(ApiResponse<List<HizmetPerformansDto>>.Success(performansRaporu));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<HizmetPerformansDto>>.Error($"Hizmet performans raporu alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Ürün satış raporu
        /// </summary>
        [HttpGet("urun/satis")]
        public async Task<IActionResult> GetUrunSatisRaporu([FromQuery] DateTime? baslangicTarihi = null, [FromQuery] DateTime? bitisTarihi = null)
        {
            try
            {
                if (!baslangicTarihi.HasValue) baslangicTarihi = DateTime.Now.AddMonths(-1);
                if (!bitisTarihi.HasValue) bitisTarihi = DateTime.Now;

                var urunler = await _unitOfWork.Urunler.GetAllAsync();
                var siparisDetaylari = await _unitOfWork.SiparisDetaylari.GetAllAsync();
                var siparisler = await _unitOfWork.Siparisler.GetAllAsync();

                var donemSiparisleri = siparisler?.Where(s => 
                    s.SiparisTarihi >= baslangicTarihi && 
                    s.SiparisTarihi <= bitisTarihi);

                var donemSiparisIds = donemSiparisleri?.Select(s => s.SiparisId).ToList() ?? new List<int>();

                var satisRaporu = urunler?.Select(u => new UrunSatisDto
                {
                    UrunId = u.UrunId,
                    UrunAdi = u.UrunAdi,
                    Kategori = u.Kategori?.KategoriAdi ?? "Belirtilmemiş",
                    Marka = u.Marka?.MarkaAdi ?? "Belirtilmemiş",
                    SatisFiyati = u.SatisFiyati,
                    SatilanMiktar = siparisDetaylari?.Where(sd => 
                        donemSiparisIds.Contains(sd.SiparisId) && 
                        sd.UrunId == u.UrunId).Sum(sd => sd.Miktar) ?? 0,
                    ToplamGelir = siparisDetaylari?.Where(sd => 
                        donemSiparisIds.Contains(sd.SiparisId) && 
                        sd.UrunId == u.UrunId).Sum(sd => sd.Miktar * sd.BirimFiyat) ?? 0
                })
                .Where(u => u.SatilanMiktar > 0)
                .OrderByDescending(u => u.SatilanMiktar)
                .ToList() ?? new List<UrunSatisDto>();

                return Ok(ApiResponse<List<UrunSatisDto>>.Success(satisRaporu));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<UrunSatisDto>>.Error($"Ürün satış raporu alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Stok durumu raporu
        /// </summary>
        [HttpGet("stok/durum")]
        public async Task<IActionResult> GetStokDurumRaporu()
        {
            try
            {
                var stoklar = await _unitOfWork.Stok.GetAllAsync();
                var urunler = await _unitOfWork.Urunler.GetAllAsync();

                var stokRaporu = stoklar?.Select(s => new StokDurumDto
                {
                    StokId = s.StokId,
                    UrunAdi = urunler?.FirstOrDefault(u => u.UrunId == s.UrunId)?.UrunAdi ?? "Bilinmeyen Ürün",
                    MevcutStok = s.MevcutStok,
                    RezerveStok = s.RezerveStok,
                    KullanilabilirStok = s.MevcutStok - s.RezerveStok,
                    SonGirisTarihi = s.SonGirisTarihi,
                    SonCikisTarihi = s.SonCikisTarihi,
                    Durum = s.MevcutStok < 10 ? "Düşük" : s.MevcutStok < 50 ? "Orta" : "Yeterli"
                })
                .OrderBy(s => s.MevcutStok)
                .ToList() ?? new List<StokDurumDto>();

                return Ok(ApiResponse<List<StokDurumDto>>.Success(stokRaporu));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<StokDurumDto>>.Error($"Stok durumu raporu alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Randevu analiz raporu
        /// </summary>
        [HttpGet("randevu/analiz")]
        public async Task<IActionResult> GetRandevuAnalizRaporu([FromQuery] DateTime? baslangicTarihi = null, [FromQuery] DateTime? bitisTarihi = null)
        {
            try
            {
                if (!baslangicTarihi.HasValue) baslangicTarihi = DateTime.Now.AddMonths(-1);
                if (!bitisTarihi.HasValue) bitisTarihi = DateTime.Now;

                var randevular = await _unitOfWork.Randevular.GetAllAsync();
                var donemRandevulari = randevular?.Where(r => 
                    r.RandevuTarihi >= baslangicTarihi && 
                    r.RandevuTarihi <= bitisTarihi);

                var analiz = new RandevuAnalizDto
                {
                    ToplamRandevu = donemRandevulari?.Count() ?? 0,
                    TamamlananRandevu = donemRandevulari?.Count(r => r.Durum == "Tamamlandi") ?? 0,
                    IptalEdilenRandevu = donemRandevulari?.Count(r => r.Durum == "Iptal") ?? 0,
                    BekleyenRandevu = donemRandevulari?.Count(r => r.Durum == "Beklemede") ?? 0,
                    ToplamGelir = donemRandevulari?.Sum(r => r.ToplamTutar) ?? 0,
                    OrtalamaRandevuTutari = donemRandevulari?.Average(r => r.ToplamTutar) ?? 0
                };

                // Günlük dağılım
                analiz.GunlukDagilim = donemRandevulari?.GroupBy(r => r.RandevuTarihi.Date)
                    .Select(g => new GunlukDagilimDto
                    {
                        Tarih = g.Key,
                        RandevuSayisi = g.Count(),
                        ToplamGelir = g.Sum(r => r.ToplamTutar)
                    })
                    .OrderBy(g => g.Tarih)
                    .ToList() ?? new List<GunlukDagilimDto>();

                return Ok(ApiResponse<RandevuAnalizDto>.Success(analiz));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<RandevuAnalizDto>.Error($"Randevu analiz raporu alınırken hata oluştu: {ex.Message}"));
            }
        }

        /// <summary>
        /// Kampanya performans raporu
        /// </summary>
        [HttpGet("kampanya/performans")]
        public async Task<IActionResult> GetKampanyaPerformansRaporu()
        {
            try
            {
                var kampanyalar = await _unitOfWork.Kampanyalar.GetAllAsync();
                var siparisler = await _unitOfWork.Siparisler.GetAllAsync();

                var performansRaporu = kampanyalar?.Select(k => new KampanyaPerformansDto
                {
                    KampanyaId = k.KampanyaId,
                    KampanyaAdi = k.KampanyaAdi,
                    IndirimOrani = k.IndirimOrani,
                    IndirimTutari = k.IndirimTutari,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    Aktif = k.Aktif,
                    // Bu değerler siparişlerde kampanya bilgisi tutulduğunda hesaplanacak
                    KullanilmaSayisi = 0,
                    ToplamTasarruf = 0,
                    ToplamGelir = 0
                })
                .OrderByDescending(k => k.KullanilmaSayisi)
                .ToList() ?? new List<KampanyaPerformansDto>();

                return Ok(ApiResponse<List<KampanyaPerformansDto>>.Success(performansRaporu));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<KampanyaPerformansDto>>.Error($"Kampanya performans raporu alınırken hata oluştu: {ex.Message}"));
            }
        }
    }

    // DTO Sınıfları
    public class AylikGelirDto
    {
        public int Ay { get; set; }
        public string AyAdi { get; set; } = string.Empty;
        public decimal ToplamGelir { get; set; }
        public int SiparisSayisi { get; set; }
        public decimal OrtalamaSiparisTutari { get; set; }
    }

    public class MusteriAnalizDto
    {
        public int ToplamMusteri { get; set; }
        public int AktifMusteri { get; set; }
        public int VipMusteri { get; set; }
        public int YeniMusteri { get; set; }
        public decimal OrtalamaHarcama { get; set; }
        public string EnCokHarcayanMusteri { get; set; } = string.Empty;
        public decimal EnCokHarcayanTutar { get; set; }
        public List<SehirDagilimDto> SehirDagilimi { get; set; } = new List<SehirDagilimDto>();
    }

    public class SehirDagilimDto
    {
        public string Sehir { get; set; } = string.Empty;
        public int MusteriSayisi { get; set; }
        public decimal ToplamHarcama { get; set; }
    }

    public class HizmetPerformansDto
    {
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public int RandevuSayisi { get; set; }
        public decimal ToplamGelir { get; set; }
        public decimal OrtalamaPuan { get; set; }
    }

    public class UrunSatisDto
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public decimal SatisFiyati { get; set; }
        public int SatilanMiktar { get; set; }
        public decimal ToplamGelir { get; set; }
    }

    public class StokDurumDto
    {
        public int StokId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public int MevcutStok { get; set; }
        public int RezerveStok { get; set; }
        public int KullanilabilirStok { get; set; }
        public DateTime? SonGirisTarihi { get; set; }
        public DateTime? SonCikisTarihi { get; set; }
        public string Durum { get; set; } = string.Empty;
    }

    public class RandevuAnalizDto
    {
        public int ToplamRandevu { get; set; }
        public int TamamlananRandevu { get; set; }
        public int IptalEdilenRandevu { get; set; }
        public int BekleyenRandevu { get; set; }
        public decimal ToplamGelir { get; set; }
        public decimal OrtalamaRandevuTutari { get; set; }
        public List<GunlukDagilimDto> GunlukDagilim { get; set; } = new List<GunlukDagilimDto>();
    }

    public class GunlukDagilimDto
    {
        public DateTime Tarih { get; set; }
        public int RandevuSayisi { get; set; }
        public decimal ToplamGelir { get; set; }
    }

    public class KampanyaPerformansDto
    {
        public int KampanyaId { get; set; }
        public string KampanyaAdi { get; set; } = string.Empty;
        public decimal? IndirimOrani { get; set; }
        public decimal? IndirimTutari { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool Aktif { get; set; }
        public int KullanilmaSayisi { get; set; }
        public decimal ToplamTasarruf { get; set; }
        public decimal ToplamGelir { get; set; }
    }
}
