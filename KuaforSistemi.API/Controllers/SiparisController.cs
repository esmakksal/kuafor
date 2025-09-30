using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Sipariş yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SiparisController : BaseApiController
{
    /// <summary>
    /// Sipariş listesi getir
    /// </summary>
    /// <param name="aramaDto">Arama parametreleri</param>
    /// <returns>Sayfalı sipariş listesi</returns>
    [HttpPost("search")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan,Customer")]
    public async Task<IActionResult> GetSiparisler([FromBody] SiparisAramaDto aramaDto)
    {
        try
        {
            // Müşteri sadece kendi siparişlerini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                aramaDto.MusteriId = currentUserId;
            }

            // Geçici mock data
            var siparisler = new List<SiparisDto>
            {
                new SiparisDto
                {
                    SiparisId = 1,
                    MusteriId = aramaDto.MusteriId ?? 1,
                    SiparisNo = "SIP-2024-001",
                    SiparisTarihi = DateTime.Now.AddDays(-5),
                    SiparisDurumu = "Teslim Edildi",
                    AraToplamTutar = 450.00m,
                    IndirimTutari = 50.00m,
                    KargoUcreti = 29.90m,
                    ToplamTutar = 429.90m,
                    OdemeYontemi = "Kredi Kartı",
                    OdemeDurumu = "Odendi",
                    OdemeTarihi = DateTime.Now.AddDays(-5),
                    KargoFirmasi = "MNG Kargo",
                    KargoTakipNo = "123456789",
                    TeslimTarihi = DateTime.Now.AddDays(-2),
                    MusteriAdi = "Ahmet Yılmaz",
                    MusteriTelefon = "0532 123 45 67",
                    MusteriEmail = "ahmet@email.com",
                    SiparisDetaylari = new List<SiparisDetayDto>
                    {
                        new SiparisDetayDto
                        {
                            DetayId = 1,
                            UrunId = 1,
                            Miktar = 2,
                            BirimFiyat = 150.00m,
                            ToplamFiyat = 300.00m,
                            UrunAdi = "L'Oreal Şampuan",
                            UrunKodu = "LOR-SMP-001",
                            MarkaAdi = "L'Oreal"
                        },
                        new SiparisDetayDto
                        {
                            DetayId = 2,
                            UrunId = 2,
                            Miktar = 1,
                            BirimFiyat = 200.00m,
                            ToplamFiyat = 200.00m,
                            UrunAdi = "Wella Saç Boyası",
                            UrunKodu = "WEL-BOY-002",
                            MarkaAdi = "Wella"
                        }
                    }
                },
                new SiparisDto
                {
                    SiparisId = 2,
                    MusteriId = aramaDto.MusteriId ?? 1,
                    SiparisNo = "SIP-2024-002",
                    SiparisTarihi = DateTime.Now.AddDays(-2),
                    SiparisDurumu = "Kargoda",
                    AraToplamTutar = 320.00m,
                    IndirimTutari = 0.00m,
                    KargoUcreti = 29.90m,
                    ToplamTutar = 349.90m,
                    OdemeYontemi = "Kredi Kartı",
                    OdemeDurumu = "Odendi",
                    OdemeTarihi = DateTime.Now.AddDays(-2),
                    KargoFirmasi = "Yurtiçi Kargo",
                    KargoTakipNo = "987654321",
                    KargoTarihi = DateTime.Now.AddDays(-1),
                    MusteriAdi = "Fatma Kaya",
                    MusteriTelefon = "0533 987 65 43",
                    MusteriEmail = "fatma@email.com"
                }
            };

            // Filtreleme
            if (!string.IsNullOrEmpty(aramaDto.SiparisNo))
                siparisler = siparisler.Where(s => s.SiparisNo.Contains(aramaDto.SiparisNo, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(aramaDto.SiparisDurumu))
                siparisler = siparisler.Where(s => s.SiparisDurumu == aramaDto.SiparisDurumu).ToList();

            if (aramaDto.BaslangicTarihi.HasValue)
                siparisler = siparisler.Where(s => s.SiparisTarihi >= aramaDto.BaslangicTarihi).ToList();

            if (aramaDto.BitisTarihi.HasValue)
                siparisler = siparisler.Where(s => s.SiparisTarihi <= aramaDto.BitisTarihi).ToList();

            var pagedResponse = new PagedResponse<SiparisDto>(siparisler, siparisler.Count, aramaDto.PageNumber, aramaDto.PageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<SiparisDto>>("Siparişler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sipariş detayını getir
    /// </summary>
    /// <param name="id">Sipariş ID</param>
    /// <returns>Sipariş detayı</returns>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan,Customer")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Geçici mock data
            var siparis = new SiparisDto
            {
                SiparisId = id,
                MusteriId = 1,
                SiparisNo = $"SIP-2024-{id:000}",
                SiparisTarihi = DateTime.Now.AddDays(-3),
                SiparisDurumu = "Hazirlaniyor",
                AraToplamTutar = 450.00m,
                IndirimTutari = 50.00m,
                KargoUcreti = 29.90m,
                ToplamTutar = 429.90m,
                OdemeYontemi = "Kredi Kartı",
                OdemeDurumu = "Odendi",
                OdemeTarihi = DateTime.Now.AddDays(-3),
                TeslimatAdresi = new AdresDto
                {
                    AdSoyad = "Test Müşteri",
                    Telefon = "0532 123 45 67",
                    Adres = "Atatürk Mah. Cumhuriyet Cad. No:123",
                    Ilce = "Kadıköy",
                    Sehir = "İstanbul",
                    PostaKodu = "34710"
                },
                FaturaAdresi = new AdresDto
                {
                    AdSoyad = "Test Müşteri",
                    Telefon = "0532 123 45 67",
                    Adres = "Atatürk Mah. Cumhuriyet Cad. No:123",
                    Ilce = "Kadıköy",
                    Sehir = "İstanbul",
                    PostaKodu = "34710"
                },
                Notlar = "Kapıda teslim edilsin",
                MusteriAdi = "Test Müşteri",
                MusteriTelefon = "0532 123 45 67",
                MusteriEmail = "test@email.com",
                SiparisDetaylari = new List<SiparisDetayDto>
                {
                    new SiparisDetayDto
                    {
                        DetayId = 1,
                        SiparisId = id,
                        UrunId = 1,
                        Miktar = 2,
                        BirimFiyat = 150.00m,
                        ToplamFiyat = 300.00m,
                        UrunAdi = "L'Oreal Şampuan",
                        UrunKodu = "LOR-SMP-001",
                        UrunResmi = "/images/products/loreal-sampuan.jpg",
                        MarkaAdi = "L'Oreal"
                    },
                    new SiparisDetayDto
                    {
                        DetayId = 2,
                        SiparisId = id,
                        UrunId = 2,
                        Miktar = 1,
                        BirimFiyat = 200.00m,
                        ToplamFiyat = 200.00m,
                        UrunAdi = "Wella Saç Boyası",
                        UrunKodu = "WEL-BOY-002",
                        UrunResmi = "/images/products/wella-boya.jpg",
                        MarkaAdi = "Wella"
                    }
                }
            };

            // Müşteri sadece kendi siparişini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (siparis.MusteriId != currentUserId)
                {
                    return Unauthorized<SiparisDto>("Bu siparişe erişim yetkiniz bulunmamaktadır");
                }
            }

            return Success(siparis);
        }
        catch (Exception ex)
        {
            return ServerError<SiparisDto>("Sipariş getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni sipariş oluştur
    /// </summary>
    /// <param name="olusturDto">Sipariş bilgileri</param>
    /// <returns>Oluşturulan sipariş</returns>
    [HttpPost]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> Create([FromBody] SiparisOlusturDto olusturDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<SiparisDto>(GetModelStateErrors());
        }

        try
        {
            // Müşteri sadece kendi adına sipariş verebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (olusturDto.MusteriId != currentUserId)
                {
                    return Unauthorized<SiparisDto>("Bu müşteri adına sipariş verme yetkiniz bulunmamaktadır");
                }
            }

            // Ödeme yöntemi kontrolü
            var gecerliOdemeYontemleri = new[] { "Kredi Kartı", "Nakit", "Havale", "Kapıda Ödeme" };
            if (!gecerliOdemeYontemleri.Contains(olusturDto.OdemeYontemi))
            {
                return Error<SiparisDto>("Geçersiz ödeme yöntemi");
            }

            // Geçici mock response
            var siparis = new SiparisDto
            {
                SiparisId = new Random().Next(1000, 9999),
                MusteriId = olusturDto.MusteriId,
                SiparisNo = $"SIP-{DateTime.Now:yyyy}-{new Random().Next(1000, 9999)}",
                SiparisTarihi = DateTime.Now,
                SiparisDurumu = "Beklemede",
                AraToplamTutar = 450.00m,
                IndirimTutari = 0.00m,
                KargoUcreti = 29.90m,
                ToplamTutar = 479.90m,
                OdemeYontemi = olusturDto.OdemeYontemi,
                OdemeDurumu = olusturDto.OdemeYontemi == "Kapıda Ödeme" ? "Beklemede" : "Odendi",
                OdemeTarihi = olusturDto.OdemeYontemi != "Kapıda Ödeme" ? DateTime.Now : null,
                TeslimatAdresi = new AdresDto
                {
                    AdSoyad = "Test Müşteri",
                    Telefon = "0532 123 45 67",
                    Adres = olusturDto.TeslimatAdresi,
                    Ilce = "Test İlçe",
                    Sehir = "Test Şehir",
                    PostaKodu = "12345"
                },
                FaturaAdresi = new AdresDto
                {
                    AdSoyad = "Test Müşteri",
                    Telefon = "0532 123 45 67",
                    Adres = olusturDto.FaturaAdresi ?? olusturDto.TeslimatAdresi,
                    Ilce = "Test İlçe",
                    Sehir = "Test Şehir",
                    PostaKodu = "12345"
                },
                Notlar = olusturDto.Notlar,
                MusteriAdi = "Test Müşteri",
                MusteriTelefon = "0532 123 45 67",
                MusteriEmail = "test@email.com"
            };

            return Success(siparis, "Sipariş başarıyla oluşturuldu");
        }
        catch (Exception ex)
        {
            return ServerError<SiparisDto>("Sipariş oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sipariş durumunu güncelle
    /// </summary>
    /// <param name="guncellemeDto">Durum güncelleme bilgileri</param>
    /// <returns>Güncellenmiş sipariş</returns>
    [HttpPut("update-status")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> UpdateStatus([FromBody] SiparisDurumGuncellemeDto guncellemeDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<SiparisDto>(GetModelStateErrors());
        }

        try
        {
            // Durum kontrolü
            var gecerliDurumlar = new[] { "Beklemede", "Onaylandi", "Hazirlaniyor", "Kargoda", "Teslim Edildi", "İptal Edildi" };
            if (!gecerliDurumlar.Contains(guncellemeDto.YeniDurum))
            {
                return Error<SiparisDto>("Geçersiz sipariş durumu");
            }

            // Geçici mock response
            var siparis = new SiparisDto
            {
                SiparisId = guncellemeDto.SiparisId,
                SiparisNo = $"SIP-2024-{guncellemeDto.SiparisId:000}",
                SiparisDurumu = guncellemeDto.YeniDurum,
                KargoFirmasi = guncellemeDto.KargoFirmasi,
                KargoTakipNo = guncellemeDto.KargoTakipNo,
                KargoTarihi = guncellemeDto.YeniDurum == "Kargoda" ? DateTime.Now : null,
                TeslimTarihi = guncellemeDto.YeniDurum == "Teslim Edildi" ? DateTime.Now : null
            };

            return Success(siparis, $"Sipariş durumu '{guncellemeDto.YeniDurum}' olarak güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<SiparisDto>("Sipariş durumu güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Siparişi iptal et
    /// </summary>
    /// <param name="id">Sipariş ID</param>
    /// <param name="iptalNedeni">İptal nedeni</param>
    /// <returns>İptal durumu</returns>
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Customer")]
    public async Task<IActionResult> Cancel(int id, [FromBody] string? iptalNedeni = null)
    {
        try
        {
            // Müşteri sadece kendi siparişini iptal edebilir
            if (HasRole("Customer"))
            {
                // Burada sipariş sahibi kontrolü yapılacak
                // Mock olarak geçiyoruz
            }

            // Geçici mock response
            return Success(true, "Sipariş başarıyla iptal edildi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Sipariş iptal edilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri siparişlerini getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <param name="pageNumber">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <returns>Müşteri sipariş listesi</returns>
    [HttpGet("customer/{musteriId}")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetCustomerOrders(int musteriId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            // Müşteri sadece kendi siparişlerini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (musteriId != currentUserId)
                {
                    return Unauthorized<PagedResponse<SiparisDto>>("Bu siparişlere erişim yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock data
            var siparisler = new List<SiparisDto>
            {
                new SiparisDto
                {
                    SiparisId = 1,
                    SiparisNo = "SIP-2024-001",
                    SiparisTarihi = DateTime.Now.AddDays(-5),
                    SiparisDurumu = "Teslim Edildi",
                    ToplamTutar = 429.90m,
                    OdemeYontemi = "Kredi Kartı",
                    OdemeDurumu = "Odendi"
                },
                new SiparisDto
                {
                    SiparisId = 2,
                    SiparisNo = "SIP-2024-002",
                    SiparisTarihi = DateTime.Now.AddDays(-2),
                    SiparisDurumu = "Kargoda",
                    ToplamTutar = 349.90m,
                    OdemeYontemi = "Kredi Kartı",
                    OdemeDurumu = "Odendi",
                    KargoTakipNo = "987654321"
                }
            };

            var pagedResponse = new PagedResponse<SiparisDto>(siparisler, siparisler.Count, pageNumber, pageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<SiparisDto>>("Müşteri siparişleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sipariş durumlarını getir
    /// </summary>
    /// <returns>Sipariş durum listesi</returns>
    [HttpGet("statuses")]
    [AllowAnonymous]
    public async Task<IActionResult> GetOrderStatuses()
    {
        try
        {
            var durumlar = new[]
            {
                "Beklemede",
                "Onaylandi",
                "Hazirlaniyor",
                "Kargoda",
                "Teslim Edildi",
                "İptal Edildi"
            };

            return Success(durumlar);
        }
        catch (Exception ex)
        {
            return ServerError<string[]>("Sipariş durumları getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sipariş istatistikleri
    /// </summary>
    /// <param name="baslangicTarihi">Başlangıç tarihi</param>
    /// <param name="bitisTarihi">Bitiş tarihi</param>
    /// <returns>Sipariş istatistikleri</returns>
    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetStatistics([FromQuery] DateTime? baslangicTarihi = null, [FromQuery] DateTime? bitisTarihi = null)
    {
        try
        {
            var baslangic = baslangicTarihi ?? DateTime.Now.AddDays(-30);
            var bitis = bitisTarihi ?? DateTime.Now;

            // Geçici mock data
            var istatistik = new EticaretIstatistikDto
            {
                ToplamSiparisSayisi = 1250,
                BeklemedeSiparisSayisi = 45,
                OnaylanmisSiparisSayisi = 125,
                TeslimEdilmisSiparisSayisi = 980,
                IptalEdilmisSiparisSayisi = 100,
                ToplamSatisTutari = 485750.50m,
                OrtalamaSepetTutari = 388.60m,
                ToplamIndirimTutari = 24287.75m,
                ToplamMusteriSayisi = 850,
                AktifSepetSayisi = 156,
                ToplamFavoriSayisi = 2340
            };

            return Success(istatistik);
        }
        catch (Exception ex)
        {
            return ServerError<EticaretIstatistikDto>("Sipariş istatistikleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Aylık satış raporu
    /// </summary>
    /// <param name="yil">Yıl</param>
    /// <param name="ay">Ay</param>
    /// <returns>Aylık satış raporu</returns>
    [HttpGet("monthly-report/{yil}/{ay}")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetMonthlyReport(int yil, int ay)
    {
        try
        {
            if (ay < 1 || ay > 12)
            {
                return Error<AylikSatisRaporuDto>("Geçersiz ay değeri");
            }

            // Geçici mock data
            var rapor = new AylikSatisRaporuDto
            {
                Yil = yil,
                Ay = ay,
                AyAdi = new DateTime(yil, ay, 1).ToString("MMMM"),
                SiparisSayisi = 125,
                ToplamSatisTutari = 48575.50m,
                OrtalamaSepetTutari = 388.60m,
                YeniMusteriSayisi = 25,
                GunlukOzetler = new List<SiparisOzetDto>
                {
                    new SiparisOzetDto
                    {
                        Tarih = new DateTime(yil, ay, 1),
                        SiparisSayisi = 8,
                        ToplamTutar = 3250.00m,
                        OrtalamaTutar = 406.25m
                    },
                    new SiparisOzetDto
                    {
                        Tarih = new DateTime(yil, ay, 2),
                        SiparisSayisi = 12,
                        ToplamTutar = 4680.00m,
                        OrtalamaTutar = 390.00m
                    }
                }
            };

            return Success(rapor);
        }
        catch (Exception ex)
        {
            return ServerError<AylikSatisRaporuDto>("Aylık satış raporu getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sipariş kargo takip
    /// </summary>
    /// <param name="takipNo">Kargo takip numarası</param>
    /// <returns>Kargo durumu</returns>
    [HttpGet("track/{takipNo}")]
    [AllowAnonymous]
    public async Task<IActionResult> TrackOrder(string takipNo)
    {
        try
        {
            // Geçici mock data
            var kargoDurumu = new
            {
                TakipNo = takipNo,
                Durum = "Kargoda",
                SonKonum = "İstanbul Dağıtım Merkezi",
                TahminiTeslimTarihi = DateTime.Now.AddDays(1),
                Hareketler = new[]
                {
                    new { Tarih = DateTime.Now.AddDays(-2), Durum = "Kargo alındı", Konum = "Ankara" },
                    new { Tarih = DateTime.Now.AddDays(-1), Durum = "Transfer merkezinde", Konum = "Ankara Transfer" },
                    new { Tarih = DateTime.Now, Durum = "Dağıtım merkezinde", Konum = "İstanbul Dağıtım" }
                }
            };

            return Success(kargoDurumu);
        }
        catch (Exception ex)
        {
            return ServerError<object>("Kargo takip bilgisi getirilirken bir hata oluştu");
        }
    }
}
