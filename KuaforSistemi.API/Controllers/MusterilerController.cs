using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Müşteri yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MusterilerController : BaseApiController
{
    /// <summary>
    /// Müşteri listesi getir
    /// </summary>
    /// <param name="aramaDto">Arama parametreleri</param>
    /// <returns>Sayfalı müşteri listesi</returns>
    [HttpPost("search")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> GetMusteriler([FromBody] MusteriAramaDto aramaDto)
    {
        try
        {
            // Geçici mock data
            var musteriler = new List<MusteriDto>
            {
                new MusteriDto
                {
                    MusteriId = 1,
                    Ad = "Ahmet",
                    Soyad = "Yılmaz",
                    Email = "ahmet@email.com",
                    Telefon = "0532 123 45 67",
                    DogumTarihi = new DateTime(1985, 5, 15),
                    Cinsiyet = "Erkek",
                    Adres = "Atatürk Mah. Cumhuriyet Cad. No:123",
                    Sehir = "İstanbul",
                    Ilce = "Kadıköy",
                    PostaKodu = "34710",
                    EmailOnaylandiMi = true,
                    TelefonOnaylandiMi = true,
                    SonGirisTarihi = DateTime.Now.AddDays(-2),
                    ToplamSiparisSayisi = 15,
                    ToplamHarcama = 4250.50m,
                    MusteriTipi = "VIP",
                    SadakatPuani = 850,
                    UyelikTarihi = DateTime.Now.AddYears(-2)
                },
                new MusteriDto
                {
                    MusteriId = 2,
                    Ad = "Fatma",
                    Soyad = "Kaya",
                    Email = "fatma@email.com",
                    Telefon = "0533 987 65 43",
                    DogumTarihi = new DateTime(1990, 8, 22),
                    Cinsiyet = "Kadın",
                    Adres = "Barbaros Mah. İnönü Cad. No:456",
                    Sehir = "Ankara",
                    Ilce = "Çankaya",
                    PostaKodu = "06680",
                    EmailOnaylandiMi = true,
                    TelefonOnaylandiMi = false,
                    SonGirisTarihi = DateTime.Now.AddDays(-5),
                    ToplamSiparisSayisi = 8,
                    ToplamHarcama = 1850.75m,
                    MusteriTipi = "Normal",
                    SadakatPuani = 185,
                    UyelikTarihi = DateTime.Now.AddMonths(-8)
                },
                new MusteriDto
                {
                    MusteriId = 3,
                    Ad = "Mehmet",
                    Soyad = "Demir",
                    Email = "mehmet@email.com",
                    Telefon = "0534 555 77 88",
                    DogumTarihi = new DateTime(1995, 12, 10),
                    Cinsiyet = "Erkek",
                    Adres = "Yenişehir Mah. Gazi Cad. No:789",
                    Sehir = "İzmir",
                    Ilce = "Konak",
                    PostaKodu = "35220",
                    EmailOnaylandiMi = false,
                    TelefonOnaylandiMi = true,
                    SonGirisTarihi = DateTime.Now.AddDays(-1),
                    ToplamSiparisSayisi = 3,
                    ToplamHarcama = 650.25m,
                    MusteriTipi = "Yeni",
                    SadakatPuani = 65,
                    UyelikTarihi = DateTime.Now.AddDays(-15)
                }
            };

            // Filtreleme
            if (!string.IsNullOrEmpty(aramaDto.Ad))
                musteriler = musteriler.Where(m => m.Ad.Contains(aramaDto.Ad, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(aramaDto.Email))
                musteriler = musteriler.Where(m => m.Email.Contains(aramaDto.Email, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(aramaDto.Sehir))
                musteriler = musteriler.Where(m => m.Sehir == aramaDto.Sehir).ToList();

            if (!string.IsNullOrEmpty(aramaDto.MusteriTipi))
                musteriler = musteriler.Where(m => m.MusteriTipi == aramaDto.MusteriTipi).ToList();

            if (!string.IsNullOrEmpty(aramaDto.SearchTerm))
                musteriler = musteriler.Where(m => 
                    m.AdSoyad.Contains(aramaDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.Email.Contains(aramaDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (m.Telefon != null && m.Telefon.Contains(aramaDto.SearchTerm))).ToList();

            var pagedResponse = new PagedResponse<MusteriDto>(musteriler, musteriler.Count, aramaDto.PageNumber, aramaDto.PageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<MusteriDto>>("Müşteriler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri detayını getir
    /// </summary>
    /// <param name="id">Müşteri ID</param>
    /// <returns>Müşteri detayı</returns>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan,Customer")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Müşteri sadece kendi profilini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != id)
                {
                    return Unauthorized<MusteriDto>("Bu profil bilgisine erişim yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock data
            var musteri = new MusteriDto
            {
                MusteriId = id,
                Ad = "Test",
                Soyad = "Müşteri",
                Email = "test@email.com",
                Telefon = "0532 123 45 67",
                DogumTarihi = new DateTime(1985, 5, 15),
                Cinsiyet = "Erkek",
                Adres = "Atatürk Mah. Cumhuriyet Cad. No:123",
                Sehir = "İstanbul",
                Ilce = "Kadıköy",
                PostaKodu = "34710",
                ProfilResmi = "/images/profiles/default-avatar.jpg",
                EmailOnaylandiMi = true,
                TelefonOnaylandiMi = true,
                SonGirisTarihi = DateTime.Now.AddHours(-2),
                ToplamSiparisSayisi = 15,
                ToplamHarcama = 4250.50m,
                MusteriTipi = "VIP",
                SadakatPuani = 850,
                UyelikTarihi = DateTime.Now.AddYears(-2)
            };

            return Success(musteri);
        }
        catch (Exception ex)
        {
            return ServerError<MusteriDto>("Müşteri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri profilini güncelle
    /// </summary>
    /// <param name="guncellemeDto">Profil güncelleme bilgileri</param>
    /// <returns>Güncellenmiş müşteri</returns>
    [HttpPut("profile")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> UpdateProfile([FromBody] MusteriProfilGuncellemeDto guncellemeDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MusteriDto>(GetModelStateErrors());
        }

        try
        {
            // Müşteri sadece kendi profilini güncelleyebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != guncellemeDto.MusteriId)
                {
                    return Unauthorized<MusteriDto>("Bu profili güncelleme yetkiniz bulunmamaktadır");
                }
            }

            // Yaş kontrolü
            if (guncellemeDto.DogumTarihi.HasValue)
            {
                var yas = DateTime.Now.Year - guncellemeDto.DogumTarihi.Value.Year;
                if (yas < 13 || yas > 120)
                {
                    return Error<MusteriDto>("Geçersiz doğum tarihi");
                }
            }

            // Geçici mock response
            var musteri = new MusteriDto
            {
                MusteriId = guncellemeDto.MusteriId,
                Ad = guncellemeDto.Ad ?? "Güncellenen",
                Soyad = guncellemeDto.Soyad ?? "Müşteri",
                Email = "test@email.com", // Email güncellenmez
                Telefon = guncellemeDto.Telefon,
                DogumTarihi = guncellemeDto.DogumTarihi,
                Cinsiyet = guncellemeDto.Cinsiyet,
                Adres = guncellemeDto.Adres,
                Sehir = guncellemeDto.Sehir,
                Ilce = guncellemeDto.Ilce,
                PostaKodu = guncellemeDto.PostaKodu,
                ProfilResmi = guncellemeDto.ProfilResmi,
                ToplamSiparisSayisi = 15,
                ToplamHarcama = 4250.50m,
                MusteriTipi = "VIP",
                SadakatPuani = 850
            };

            return Success(musteri, "Profil başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<MusteriDto>("Profil güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri adreslerini getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Müşteri adres listesi</returns>
    [HttpGet("{musteriId}/addresses")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetAddresses(int musteriId)
    {
        try
        {
            // Müşteri sadece kendi adreslerini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != musteriId)
                {
                    return Unauthorized<List<MusteriAdresDto>>("Bu adreslere erişim yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock data
            var adresler = new List<MusteriAdresDto>
            {
                new MusteriAdresDto
                {
                    AdresId = 1,
                    MusteriId = musteriId,
                    AdresBasligi = "Ev",
                    AdSoyad = "Ahmet Yılmaz",
                    Telefon = "0532 123 45 67",
                    Adres = "Atatürk Mah. Cumhuriyet Cad. No:123 Daire:5",
                    Sehir = "İstanbul",
                    Ilce = "Kadıköy",
                    Mahalle = "Atatürk",
                    PostaKodu = "34710",
                    AdresTarifi = "Apartman girişi sağ tarafta",
                    VarsayilanMi = true
                },
                new MusteriAdresDto
                {
                    AdresId = 2,
                    MusteriId = musteriId,
                    AdresBasligi = "İş",
                    AdSoyad = "Ahmet Yılmaz",
                    Telefon = "0532 123 45 67",
                    Adres = "Barbaros Mah. İş Merkezi A Blok Kat:8 No:15",
                    Sehir = "İstanbul",
                    Ilce = "Beşiktaş",
                    Mahalle = "Barbaros",
                    PostaKodu = "34353",
                    AdresTarifi = "Resepsiyon'a bırakabilirsiniz",
                    VarsayilanMi = false
                }
            };

            return Success(adresler);
        }
        catch (Exception ex)
        {
            return ServerError<List<MusteriAdresDto>>("Müşteri adresleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri adresi ekle
    /// </summary>
    /// <param name="olusturDto">Adres bilgileri</param>
    /// <returns>Oluşturulan adres</returns>
    [HttpPost("addresses")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> AddAddress([FromBody] MusteriAdresOlusturDto olusturDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MusteriAdresDto>(GetModelStateErrors());
        }

        try
        {
            // Müşteri sadece kendi adına adres ekleyebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != olusturDto.MusteriId)
                {
                    return Unauthorized<MusteriAdresDto>("Bu müşteri için adres ekleme yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock response
            var adres = new MusteriAdresDto
            {
                AdresId = new Random().Next(1000, 9999),
                MusteriId = olusturDto.MusteriId,
                AdresBasligi = olusturDto.AdresBasligi,
                AdSoyad = olusturDto.AdSoyad,
                Telefon = olusturDto.Telefon,
                Adres = olusturDto.Adres,
                Sehir = olusturDto.Sehir,
                Ilce = olusturDto.Ilce,
                Mahalle = olusturDto.Mahalle,
                PostaKodu = olusturDto.PostaKodu,
                AdresTarifi = olusturDto.AdresTarifi,
                VarsayilanMi = olusturDto.VarsayilanMi
            };

            return Success(adres, "Adres başarıyla eklendi");
        }
        catch (Exception ex)
        {
            return ServerError<MusteriAdresDto>("Adres eklenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri adresini sil
    /// </summary>
    /// <param name="adresId">Adres ID</param>
    /// <returns>Silme durumu</returns>
    [HttpDelete("addresses/{adresId}")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> DeleteAddress(int adresId)
    {
        try
        {
            // Geçici mock response
            return Success(true, "Adres başarıyla silindi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Adres silinirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri yorumlarını getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <param name="pageNumber">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <returns>Müşteri yorum listesi</returns>
    [HttpGet("{musteriId}/reviews")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetReviews(int musteriId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            // Müşteri sadece kendi yorumlarını görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != musteriId)
                {
                    return Unauthorized<PagedResponse<MusteriYorumDto>>("Bu yorumlara erişim yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock data
            var yorumlar = new List<MusteriYorumDto>
            {
                new MusteriYorumDto
                {
                    YorumId = 1,
                    MusteriId = musteriId,
                    UrunId = 1,
                    Puan = 5,
                    Baslik = "Mükemmel ürün",
                    Yorum = "Çok kaliteli bir ürün, kesinlikle tavsiye ederim. Hızlı teslimat ve güvenli paketleme.",
                    YorumTarihi = DateTime.Now.AddDays(-10),
                    Onaylandi = true,
                    OnayTarihi = DateTime.Now.AddDays(-9),
                    BegeniSayisi = 15,
                    SikayetSayisi = 0,
                    UrunAdi = "L'Oreal Şampuan"
                },
                new MusteriYorumDto
                {
                    YorumId = 2,
                    MusteriId = musteriId,
                    HizmetId = 1,
                    Puan = 4,
                    Baslik = "İyi hizmet",
                    Yorum = "Kuaför çok profesyonel, saçım çok güzel oldu. Sadece randevu saati biraz gecikti.",
                    YorumTarihi = DateTime.Now.AddDays(-5),
                    Onaylandi = true,
                    OnayTarihi = DateTime.Now.AddDays(-4),
                    BegeniSayisi = 8,
                    SikayetSayisi = 1,
                    HizmetAdi = "Saç Kesimi"
                }
            };

            var pagedResponse = new PagedResponse<MusteriYorumDto>(yorumlar, yorumlar.Count, pageNumber, pageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<MusteriYorumDto>>("Müşteri yorumları getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri yorumu ekle
    /// </summary>
    /// <param name="olusturDto">Yorum bilgileri</param>
    /// <returns>Oluşturulan yorum</returns>
    [HttpPost("reviews")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> AddReview([FromBody] MusteriYorumOlusturDto olusturDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<MusteriYorumDto>(GetModelStateErrors());
        }

        try
        {
            // Müşteri sadece kendi adına yorum yapabilir
            var currentUserId = GetCurrentUserId();
            if (currentUserId != olusturDto.MusteriId)
            {
                return Unauthorized<MusteriYorumDto>("Bu müşteri adına yorum yapma yetkiniz bulunmamaktadır");
            }

            // En az bir referans olmalı
            if (!olusturDto.UrunId.HasValue && !olusturDto.HizmetId.HasValue && 
                !olusturDto.IsletmeId.HasValue && !olusturDto.RandevuId.HasValue && !olusturDto.SiparisId.HasValue)
            {
                return Error<MusteriYorumDto>("Yorum için en az bir referans (ürün, hizmet, işletme, randevu veya sipariş) belirtilmelidir");
            }

            // Geçici mock response
            var yorum = new MusteriYorumDto
            {
                YorumId = new Random().Next(1000, 9999),
                MusteriId = olusturDto.MusteriId,
                UrunId = olusturDto.UrunId,
                HizmetId = olusturDto.HizmetId,
                IsletmeId = olusturDto.IsletmeId,
                RandevuId = olusturDto.RandevuId,
                SiparisId = olusturDto.SiparisId,
                Puan = olusturDto.Puan,
                Baslik = olusturDto.Baslik,
                Yorum = olusturDto.Yorum,
                YorumTarihi = DateTime.Now,
                Onaylandi = false, // Onay bekliyor
                BegeniSayisi = 0,
                SikayetSayisi = 0,
                MusteriAdi = "Test Müşteri"
            };

            return Success(yorum, "Yorumunuz başarıyla kaydedildi. Onay sonrası yayınlanacaktır.");
        }
        catch (Exception ex)
        {
            return ServerError<MusteriYorumDto>("Yorum eklenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri bildirimlerini getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <param name="pageNumber">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <returns>Müşteri bildirim listesi</returns>
    [HttpGet("{musteriId}/notifications")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetNotifications(int musteriId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            // Müşteri sadece kendi bildirimlerini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != musteriId)
                {
                    return Unauthorized<PagedResponse<MusteriBildirimDto>>("Bu bildirimlere erişim yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock data
            var bildirimler = new List<MusteriBildirimDto>
            {
                new MusteriBildirimDto
                {
                    BildirimId = 1,
                    MusteriId = musteriId,
                    BildirimTipi = "Siparis",
                    Baslik = "Siparişiniz Kargoya Verildi",
                    Mesaj = "SIP-2024-001 numaralı siparişiniz kargoya verilmiştir. Takip numarası: 123456789",
                    GonderimTarihi = DateTime.Now.AddHours(-2),
                    Okundu = false,
                    DeepLink = "/orders/1"
                },
                new MusteriBildirimDto
                {
                    BildirimId = 2,
                    MusteriId = musteriId,
                    BildirimTipi = "Kampanya",
                    Baslik = "Özel İndirim Fırsatı",
                    Mesaj = "Size özel %20 indirim kuponu! Kupon kodu: OZEL20",
                    GonderimTarihi = DateTime.Now.AddDays(-1),
                    Okundu = true,
                    OkunmaTarihi = DateTime.Now.AddHours(-12),
                    DeepLink = "/campaigns/special"
                }
            };

            var pagedResponse = new PagedResponse<MusteriBildirimDto>(bildirimler, bildirimler.Count, pageNumber, pageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<MusteriBildirimDto>>("Müşteri bildirimleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Bildirimi okundu olarak işaretle
    /// </summary>
    /// <param name="bildirimId">Bildirim ID</param>
    /// <returns>İşaretleme durumu</returns>
    [HttpPost("notifications/{bildirimId}/mark-read")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> MarkNotificationAsRead(int bildirimId)
    {
        try
        {
            // Geçici mock response
            return Success(true, "Bildirim okundu olarak işaretlendi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Bildirim işaretlenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri sadakat bilgilerini getir
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <returns>Sadakat bilgileri</returns>
    [HttpGet("{musteriId}/loyalty")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetLoyaltyInfo(int musteriId)
    {
        try
        {
            // Müşteri sadece kendi sadakat bilgilerini görebilir
            if (HasRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId != musteriId)
                {
                    return Unauthorized<MusteriSadakatDto>("Bu sadakat bilgilerine erişim yetkiniz bulunmamaktadır");
                }
            }

            // Geçici mock data
            var sadakat = new MusteriSadakatDto
            {
                MusteriId = musteriId,
                MusteriAdi = "Test Müşteri",
                ToplamPuan = 1250,
                KullanilabilirPuan = 850,
                KullanilanPuan = 400,
                SeviyeAdi = "Altın",
                SeviyePuani = 850,
                SonrakiSeviyeIcinGerekenPuan = 150, // Platin için 1000 puan gerekiyor
                ToplamHarcama = 4250.50m,
                SonPuanKazanmaTarihi = DateTime.Now.AddDays(-3),
                SonHareketler = new List<SadakatHareketDto>
                {
                    new SadakatHareketDto
                    {
                        HareketId = 1,
                        HareketTipi = "Kazanma",
                        Puan = 50,
                        Aciklama = "Sipariş tamamlandı - SIP-2024-001",
                        HareketTarihi = DateTime.Now.AddDays(-3),
                        ReferansNo = "SIP-2024-001"
                    },
                    new SadakatHareketDto
                    {
                        HareketId = 2,
                        HareketTipi = "Kullanma",
                        Puan = -100,
                        Aciklama = "İndirim kuponu kullanıldı",
                        HareketTarihi = DateTime.Now.AddDays(-7),
                        ReferansNo = "KUPON-100"
                    }
                }
            };

            return Success(sadakat);
        }
        catch (Exception ex)
        {
            return ServerError<MusteriSadakatDto>("Müşteri sadakat bilgileri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri istatistikleri
    /// </summary>
    /// <returns>Müşteri istatistikleri</returns>
    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetStatistics()
    {
        try
        {
            // Geçici mock data
            var istatistik = new MusteriIstatistikDto
            {
                ToplamMusteriSayisi = 2450,
                AktifMusteriSayisi = 1850,
                YeniMusteriSayisi = 125, // Son 30 gün
                VIPMusteriSayisi = 185,
                EmailOnayliMusteriSayisi = 2100,
                TelefonOnayliMusteriSayisi = 1950,
                OrtalamaMusteriYasi = 32.5m,
                OrtalamaMusteriHarcamasi = 485.75m,
                ToplamMusteriHarcamasi = 1190187.50m,
                SehirBazindaDagilim = new List<MusteriSehirIstatistikDto>
                {
                    new MusteriSehirIstatistikDto
                    {
                        Sehir = "İstanbul",
                        MusteriSayisi = 850,
                        ToplamHarcama = 425750.00m,
                        OrtalamHarcama = 500.88m
                    },
                    new MusteriSehirIstatistikDto
                    {
                        Sehir = "Ankara",
                        MusteriSayisi = 425,
                        ToplamHarcama = 195250.00m,
                        OrtalamHarcama = 459.41m
                    },
                    new MusteriSehirIstatistikDto
                    {
                        Sehir = "İzmir",
                        MusteriSayisi = 320,
                        ToplamHarcama = 142500.00m,
                        OrtalamHarcama = 445.31m
                    }
                },
                YasGrubuDagilimi = new List<MusteriYasGrubuDto>
                {
                    new MusteriYasGrubuDto { YasGrubu = "18-25", MusteriSayisi = 485, Yuzde = 19.8m },
                    new MusteriYasGrubuDto { YasGrubu = "26-35", MusteriSayisi = 920, Yuzde = 37.6m },
                    new MusteriYasGrubuDto { YasGrubu = "36-45", MusteriSayisi = 685, Yuzde = 28.0m },
                    new MusteriYasGrubuDto { YasGrubu = "46-55", MusteriSayisi = 285, Yuzde = 11.6m },
                    new MusteriYasGrubuDto { YasGrubu = "55+", MusteriSayisi = 75, Yuzde = 3.0m }
                }
            };

            return Success(istatistik);
        }
        catch (Exception ex)
        {
            return ServerError<MusteriIstatistikDto>("Müşteri istatistikleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri segmentasyonu
    /// </summary>
    /// <returns>Müşteri segment listesi</returns>
    [HttpGet("segments")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetSegments()
    {
        try
        {
            // Geçici mock data
            var segmentler = new List<MusteriSegmentDto>
            {
                new MusteriSegmentDto
                {
                    SegmentAdi = "VIP Müşteriler",
                    Aciklama = "Yüksek harcama yapan sadık müşteriler",
                    MusteriSayisi = 185,
                    OrtalamHarcama = 2850.50m,
                    ToplamHarcama = 527342.50m
                },
                new MusteriSegmentDto
                {
                    SegmentAdi = "Aktif Müşteriler",
                    Aciklama = "Düzenli alışveriş yapan müşteriler",
                    MusteriSayisi = 850,
                    OrtalamHarcama = 685.25m,
                    ToplamHarcama = 582462.50m
                },
                new MusteriSegmentDto
                {
                    SegmentAdi = "Yeni Müşteriler",
                    Aciklama = "Son 3 ay içinde kayıt olan müşteriler",
                    MusteriSayisi = 285,
                    OrtalamHarcama = 125.75m,
                    ToplamHarcama = 35838.75m
                },
                new MusteriSegmentDto
                {
                    SegmentAdi = "Pasif Müşteriler",
                    Aciklama = "Son 6 aydır alışveriş yapmayan müşteriler",
                    MusteriSayisi = 425,
                    OrtalamHarcama = 0.00m,
                    ToplamHarcama = 0.00m
                }
            };

            return Success(segmentler);
        }
        catch (Exception ex)
        {
            return ServerError<List<MusteriSegmentDto>>("Müşteri segmentleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri geri kazanma listesi
    /// </summary>
    /// <param name="gunSayisi">Kaç gün önce son sipariş (varsayılan: 90)</param>
    /// <returns>Geri kazanılabilir müşteri listesi</returns>
    [HttpGet("win-back")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetWinBackCustomers([FromQuery] int gunSayisi = 90)
    {
        try
        {
            // Geçici mock data
            var geriKazanmaMusterileri = new List<MusteriGeriKazanmaDto>
            {
                new MusteriGeriKazanmaDto
                {
                    MusteriId = 15,
                    MusteriAdi = "Ayşe Demir",
                    Email = "ayse@email.com",
                    Telefon = "0532 111 22 33",
                    SonSiparisTarihi = DateTime.Now.AddDays(-120),
                    GunSayisi = 120,
                    SonSiparisTutari = 285.50m,
                    ToplamHarcama = 1850.75m,
                    ToplamSiparisSayisi = 8,
                    OnerilenAksiyon = "Özel indirim kuponu gönder",
                    KampanyaOnerisi = "%25 indirim + ücretsiz kargo"
                },
                new MusteriGeriKazanmaDto
                {
                    MusteriId = 28,
                    MusteriAdi = "Mehmet Kaya",
                    Email = "mehmet@email.com",
                    Telefon = "0533 444 55 66",
                    SonSiparisTarihi = DateTime.Now.AddDays(-95),
                    GunSayisi = 95,
                    SonSiparisTutari = 450.00m,
                    ToplamHarcama = 3250.25m,
                    ToplamSiparisSayisi = 12,
                    OnerilenAksiyon = "Kişiselleştirilmiş ürün önerisi",
                    KampanyaOnerisi = "Favori kategorilerinde %20 indirim"
                }
            };

            return Success(geriKazanmaMusterileri);
        }
        catch (Exception ex)
        {
            return ServerError<List<MusteriGeriKazanmaDto>>("Geri kazanma müşteri listesi getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Müşteri aktivite geçmişi
    /// </summary>
    /// <param name="musteriId">Müşteri ID</param>
    /// <param name="pageNumber">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <returns>Müşteri aktivite listesi</returns>
    [HttpGet("{musteriId}/activities")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetActivities(int musteriId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            // Geçici mock data
            var aktiviteler = new List<MusteriAktiviteDto>
            {
                new MusteriAktiviteDto
                {
                    AktiviteId = 1,
                    MusteriId = musteriId,
                    AktiviteTipi = "Giris",
                    Aciklama = "Müşteri sisteme giriş yaptı",
                    AktiviteTarihi = DateTime.Now.AddHours(-2),
                    IPAdresi = "192.168.1.100",
                    Cihaz = "Mobile",
                    Tarayici = "Chrome Mobile"
                },
                new MusteriAktiviteDto
                {
                    AktiviteId = 2,
                    MusteriId = musteriId,
                    AktiviteTipi = "Siparis",
                    Aciklama = "Yeni sipariş oluşturdu - SIP-2024-001",
                    AktiviteTarihi = DateTime.Now.AddDays(-3),
                    IPAdresi = "192.168.1.100",
                    Cihaz = "Desktop",
                    Tarayici = "Chrome"
                }
            };

            var pagedResponse = new PagedResponse<MusteriAktiviteDto>(aktiviteler, aktiviteler.Count, pageNumber, pageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<MusteriAktiviteDto>>("Müşteri aktiviteleri getirilirken bir hata oluştu");
        }
    }
}
