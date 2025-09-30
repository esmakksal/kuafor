using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Stok yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StokController : BaseApiController
{
    /// <summary>
    /// Stok listesi getir
    /// </summary>
    /// <param name="searchDto">Arama parametreleri</param>
    /// <returns>Sayfalı stok listesi</returns>
    [HttpPost("search")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> GetStoklar([FromBody] StokSearchDto searchDto)
    {
        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && searchDto.IsletmeId != currentUserIsletmeId)
            {
                return Unauthorized<PagedResponse<StokDto>>("Bu işletme stoklarına erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock data
            var stoklar = new List<StokDto>
            {
                new StokDto
                {
                    StokId = 1,
                    UrunId = 1,
                    IsletmeId = searchDto.IsletmeId ?? 1,
                    MevcutMiktar = 25,
                    MinimumStokMiktari = 10,
                    MaksimumStokMiktari = 100,
                    RezerveEdilmis = 5,
                    SatilabirStok = 20,
                    BirimMaliyet = 45.50m,
                    ToplamMaliyet = 1137.50m,
                    DepoKonumu = "Ana Depo",
                    RafKodu = "A1-B2",
                    SonStokGirisTarihi = DateTime.Now.AddDays(-3),
                    UrunAdi = "L'Oreal Şampuan",
                    UrunKodu = "LOR-SMP-001",
                    KategoriAdi = "Saç Bakım",
                    MarkaAdi = "L'Oreal",
                    Birim = "Adet"
                },
                new StokDto
                {
                    StokId = 2,
                    UrunId = 2,
                    IsletmeId = searchDto.IsletmeId ?? 1,
                    MevcutMiktar = 5,
                    MinimumStokMiktari = 15,
                    MaksimumStokMiktari = 50,
                    RezerveEdilmis = 2,
                    SatilabirStok = 3,
                    BirimMaliyet = 125.00m,
                    ToplamMaliyet = 625.00m,
                    DepoKonumu = "Ana Depo",
                    RafKodu = "B2-C1",
                    SonStokCikisTarihi = DateTime.Now.AddDays(-1),
                    UrunAdi = "Wella Saç Boyası",
                    UrunKodu = "WEL-BOY-002",
                    KategoriAdi = "Saç Boyası",
                    MarkaAdi = "Wella",
                    Birim = "Adet"
                },
                new StokDto
                {
                    StokId = 3,
                    UrunId = 3,
                    IsletmeId = searchDto.IsletmeId ?? 1,
                    MevcutMiktar = 0,
                    MinimumStokMiktari = 5,
                    MaksimumStokMiktari = 30,
                    RezerveEdilmis = 0,
                    SatilabirStok = 0,
                    BirimMaliyet = 85.00m,
                    ToplamMaliyet = 0.00m,
                    DepoKonumu = "Ana Depo",
                    RafKodu = "C1-D2",
                    SonStokCikisTarihi = DateTime.Now.AddDays(-2),
                    UrunAdi = "Schwarzkopf Maske",
                    UrunKodu = "SCH-MSK-003",
                    KategoriAdi = "Saç Bakım",
                    MarkaAdi = "Schwarzkopf",
                    Birim = "Adet"
                }
            };

            // Filtreleme
            if (searchDto.DusukStokUyarisi == true)
                stoklar = stoklar.Where(s => s.DusukStokUyarisi).ToList();

            if (searchDto.StokYok == true)
                stoklar = stoklar.Where(s => s.StokYok).ToList();

            if (!string.IsNullOrEmpty(searchDto.DepoKonumu))
                stoklar = stoklar.Where(s => s.DepoKonumu == searchDto.DepoKonumu).ToList();

            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
                stoklar = stoklar.Where(s => s.UrunAdi.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                           s.UrunKodu.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase)).ToList();

            var pagedResponse = new PagedResponse<StokDto>(stoklar, stoklar.Count, searchDto.PageNumber, searchDto.PageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<StokDto>>("Stoklar getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok detayını getir
    /// </summary>
    /// <param name="id">Stok ID</param>
    /// <returns>Stok detayı</returns>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Geçici mock data
            var stok = new StokDto
            {
                StokId = id,
                UrunId = 1,
                IsletmeId = 1,
                MevcutMiktar = 25,
                MinimumStokMiktari = 10,
                MaksimumStokMiktari = 100,
                RezerveEdilmis = 5,
                SatilabirStok = 20,
                BirimMaliyet = 45.50m,
                ToplamMaliyet = 1137.50m,
                DepoKonumu = "Ana Depo",
                RafKodu = "A1-B2",
                SonStokGirisTarihi = DateTime.Now.AddDays(-3),
                SonSayimTarihi = DateTime.Now.AddDays(-30),
                UrunAdi = "L'Oreal Şampuan",
                UrunKodu = "LOR-SMP-001",
                KategoriAdi = "Saç Bakım",
                MarkaAdi = "L'Oreal",
                Birim = "Adet",
                Notlar = "Popüler ürün, sık satılıyor"
            };

            return Success(stok);
        }
        catch (Exception ex)
        {
            return ServerError<StokDto>("Stok getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni stok kaydı oluştur
    /// </summary>
    /// <param name="createDto">Stok bilgileri</param>
    /// <returns>Oluşturulan stok</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> Create([FromBody] StokCreateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<StokDto>(GetModelStateErrors());
        }

        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != createDto.IsletmeId)
            {
                return Unauthorized<StokDto>("Bu işletmeye stok ekleme yetkiniz bulunmamaktadır");
            }

            // Stok limiti kontrolü
            if (createDto.MinimumStokMiktari.HasValue && createDto.MaksimumStokMiktari.HasValue && 
                createDto.MinimumStokMiktari > createDto.MaksimumStokMiktari)
            {
                return Error<StokDto>("Minimum stok miktarı maksimum stok miktarından büyük olamaz");
            }

            // Rezerve miktar kontrolü
            if (createDto.RezerveEdilmis.HasValue && createDto.RezerveEdilmis > createDto.MevcutMiktar)
            {
                return Error<StokDto>("Rezerve miktar mevcut miktardan büyük olamaz");
            }

            // Geçici mock response
            var stok = new StokDto
            {
                StokId = new Random().Next(1000, 9999),
                UrunId = createDto.UrunId,
                IsletmeId = createDto.IsletmeId,
                UrunVaryantId = createDto.UrunVaryantId,
                MevcutMiktar = createDto.MevcutMiktar,
                MinimumStokMiktari = createDto.MinimumStokMiktari,
                MaksimumStokMiktari = createDto.MaksimumStokMiktari,
                RezerveEdilmis = createDto.RezerveEdilmis ?? 0,
                SatilabirStok = createDto.MevcutMiktar - (createDto.RezerveEdilmis ?? 0),
                BirimMaliyet = createDto.BirimMaliyet,
                ToplamMaliyet = createDto.BirimMaliyet * createDto.MevcutMiktar,
                DepoKonumu = createDto.DepoKonumu,
                RafKodu = createDto.RafKodu,
                SonStokGirisTarihi = DateTime.Now,
                Notlar = createDto.Notlar,
                UrunAdi = "Yeni Ürün",
                UrunKodu = "YEN-URN-001"
            };

            return Success(stok, "Stok kaydı başarıyla oluşturuldu");
        }
        catch (Exception ex)
        {
            return ServerError<StokDto>("Stok oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok güncelle
    /// </summary>
    /// <param name="id">Stok ID</param>
    /// <param name="updateDto">Güncellenmiş stok bilgileri</param>
    /// <returns>Güncellenmiş stok</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> Update(int id, [FromBody] StokUpdateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<StokDto>(GetModelStateErrors());
        }

        try
        {
            updateDto.StokId = id;

            // Stok limiti kontrolü
            if (updateDto.MinimumStokMiktari.HasValue && updateDto.MaksimumStokMiktari.HasValue && 
                updateDto.MinimumStokMiktari > updateDto.MaksimumStokMiktari)
            {
                return Error<StokDto>("Minimum stok miktarı maksimum stok miktarından büyük olamaz");
            }

            // Rezerve miktar kontrolü
            if (updateDto.RezerveEdilmis.HasValue && updateDto.MevcutMiktar.HasValue && 
                updateDto.RezerveEdilmis > updateDto.MevcutMiktar)
            {
                return Error<StokDto>("Rezerve miktar mevcut miktardan büyük olamaz");
            }

            // Geçici mock response
            var stok = new StokDto
            {
                StokId = id,
                UrunId = 1,
                IsletmeId = 1,
                MevcutMiktar = updateDto.MevcutMiktar ?? 25,
                MinimumStokMiktari = updateDto.MinimumStokMiktari,
                MaksimumStokMiktari = updateDto.MaksimumStokMiktari,
                RezerveEdilmis = updateDto.RezerveEdilmis,
                SatilabirStok = (updateDto.MevcutMiktar ?? 25) - (updateDto.RezerveEdilmis ?? 0),
                BirimMaliyet = updateDto.BirimMaliyet,
                ToplamMaliyet = updateDto.BirimMaliyet * (updateDto.MevcutMiktar ?? 25),
                DepoKonumu = updateDto.DepoKonumu,
                RafKodu = updateDto.RafKodu,
                Notlar = updateDto.Notlar,
                UrunAdi = "Güncellenen Ürün",
                UrunKodu = "GUN-URN-001"
            };

            return Success(stok, "Stok başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<StokDto>("Stok güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok sil
    /// </summary>
    /// <param name="id">Stok ID</param>
    /// <returns>Silme durumu</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            // Geçici mock response
            return Success(true, "Stok kaydı başarıyla silindi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Stok silinirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok hareketi ekle
    /// </summary>
    /// <param name="createDto">Stok hareketi bilgileri</param>
    /// <returns>Oluşturulan stok hareketi</returns>
    [HttpPost("movements")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> AddMovement([FromBody] StokHareketiCreateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<StokHareketiDto>(GetModelStateErrors());
        }

        try
        {
            // Hareket tipi kontrolü
            var gecerliHareketTipleri = new[] { "Giriş", "Çıkış", "Transfer", "Sayım", "İptal" };
            if (!gecerliHareketTipleri.Contains(createDto.HareketTipi))
            {
                return Error<StokHareketiDto>("Geçersiz hareket tipi");
            }

            // Geçici mock response
            var hareket = new StokHareketiDto
            {
                HareketId = new Random().Next(1000, 9999),
                StokId = createDto.StokId,
                UrunId = 1,
                IsletmeId = 1,
                HareketTipi = createDto.HareketTipi,
                Miktar = createDto.Miktar,
                OncekiMiktar = 25,
                YeniMiktar = createDto.HareketTipi == "Giriş" ? 25 + createDto.Miktar : 25 - createDto.Miktar,
                BirimMaliyet = createDto.BirimMaliyet,
                ToplamTutar = createDto.BirimMaliyet * createDto.Miktar,
                ReferansNo = createDto.ReferansNo,
                ReferansTip = createDto.ReferansTip,
                ReferansId = createDto.ReferansId,
                Aciklama = createDto.Aciklama,
                HareketTarihi = createDto.HareketTarihi ?? DateTime.Now,
                IslemYapanKullaniciId = GetCurrentUserId(),
                UrunAdi = "Test Ürün",
                UrunKodu = "TST-001",
                IsletmeAdi = "Test İşletme",
                IslemYapanKullanici = "Test Kullanıcı"
            };

            return Success(hareket, "Stok hareketi başarıyla kaydedildi");
        }
        catch (Exception ex)
        {
            return ServerError<StokHareketiDto>("Stok hareketi eklenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok hareketlerini getir
    /// </summary>
    /// <param name="stokId">Stok ID</param>
    /// <param name="pageNumber">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <returns>Stok hareket listesi</returns>
    [HttpGet("{stokId}/movements")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> GetMovements(int stokId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            // Geçici mock data
            var hareketler = new List<StokHareketiDto>
            {
                new StokHareketiDto
                {
                    HareketId = 1,
                    StokId = stokId,
                    HareketTipi = "Giriş",
                    Miktar = 50,
                    OncekiMiktar = 0,
                    YeniMiktar = 50,
                    BirimMaliyet = 45.50m,
                    ToplamTutar = 2275.00m,
                    ReferansNo = "AL-001",
                    ReferansTip = "Alım",
                    Aciklama = "İlk stok girişi",
                    HareketTarihi = DateTime.Now.AddDays(-30),
                    UrunAdi = "Test Ürün",
                    IslemYapanKullanici = "Admin"
                },
                new StokHareketiDto
                {
                    HareketId = 2,
                    StokId = stokId,
                    HareketTipi = "Çıkış",
                    Miktar = 15,
                    OncekiMiktar = 50,
                    YeniMiktar = 35,
                    BirimMaliyet = 45.50m,
                    ToplamTutar = 682.50m,
                    ReferansNo = "SAT-001",
                    ReferansTip = "Satış",
                    Aciklama = "Müşteri satışı",
                    HareketTarihi = DateTime.Now.AddDays(-15),
                    UrunAdi = "Test Ürün",
                    IslemYapanKullanici = "Kasiyer"
                }
            };

            var pagedResponse = new PagedResponse<StokHareketiDto>(hareketler, hareketler.Count, pageNumber, pageSize);
            return Success(pagedResponse);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResponse<StokHareketiDto>>("Stok hareketleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok transfer et
    /// </summary>
    /// <param name="transferDto">Transfer bilgileri</param>
    /// <returns>Transfer durumu</returns>
    [HttpPost("transfer")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> Transfer([FromBody] StokTransferDto transferDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<bool>(GetModelStateErrors());
        }

        try
        {
            // Aynı işletme kontrolü
            if (transferDto.KaynakIsletmeId == transferDto.HedefIsletmeId)
            {
                return Error<bool>("Kaynak ve hedef işletme aynı olamaz");
            }

            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != transferDto.KaynakIsletmeId)
            {
                return Unauthorized<bool>("Bu işletmeden transfer yapma yetkiniz bulunmamaktadır");
            }

            // Geçici mock response
            return Success(true, "Stok transferi başarıyla gerçekleştirildi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Stok transferi sırasında bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok sayımı yap
    /// </summary>
    /// <param name="sayimDto">Sayım bilgileri</param>
    /// <returns>Sayım sonucu</returns>
    [HttpPost("count")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> StockCount([FromBody] StokSayimDto sayimDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<List<StokSayimDetayDto>>(GetModelStateErrors());
        }

        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != sayimDto.IsletmeId)
            {
                return Unauthorized<List<StokSayimDetayDto>>("Bu işletmede sayım yapma yetkiniz bulunmamaktadır");
            }

            // Geçici mock response - farkları hesapla
            foreach (var detay in sayimDto.SayimDetaylari)
            {
                detay.MevcutMiktar = 25; // Mock mevcut miktar
                detay.Fark = detay.SayilanMiktar - detay.MevcutMiktar;
            }

            return Success(sayimDto.SayimDetaylari, "Stok sayımı başarıyla tamamlandı");
        }
        catch (Exception ex)
        {
            return ServerError<List<StokSayimDetayDto>>("Stok sayımı sırasında bir hata oluştu");
        }
    }

    /// <summary>
    /// Düşük stok uyarıları
    /// </summary>
    /// <param name="isletmeId">İşletme ID</param>
    /// <returns>Düşük stok uyarı listesi</returns>
    [HttpGet("low-stock-alerts/{isletmeId}")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> GetLowStockAlerts(int isletmeId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != isletmeId)
            {
                return Unauthorized<List<StokUyariDto>>("Bu işletme uyarılarına erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock data
            var uyarilar = new List<StokUyariDto>
            {
                new StokUyariDto
                {
                    StokId = 2,
                    UrunId = 2,
                    UrunAdi = "Wella Saç Boyası",
                    UrunKodu = "WEL-BOY-002",
                    MevcutMiktar = 5,
                    MinimumStokMiktari = 15,
                    UyariTipi = "DusukStok",
                    UyariMesaji = "Stok seviyesi minimum limitin altında",
                    UyariTarihi = DateTime.Now.AddHours(-2),
                    Okundu = false
                },
                new StokUyariDto
                {
                    StokId = 3,
                    UrunId = 3,
                    UrunAdi = "Schwarzkopf Maske",
                    UrunKodu = "SCH-MSK-003",
                    MevcutMiktar = 0,
                    MinimumStokMiktari = 5,
                    UyariTipi = "StokYok",
                    UyariMesaji = "Ürün stokta bulunmuyor",
                    UyariTarihi = DateTime.Now.AddHours(-1),
                    Okundu = false
                }
            };

            return Success(uyarilar);
        }
        catch (Exception ex)
        {
            return ServerError<List<StokUyariDto>>("Stok uyarıları getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok istatistikleri
    /// </summary>
    /// <param name="isletmeId">İşletme ID</param>
    /// <returns>Stok istatistikleri</returns>
    [HttpGet("statistics/{isletmeId}")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> GetStatistics(int isletmeId)
    {
        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != isletmeId)
            {
                return Unauthorized<StokIstatistikDto>("Bu işletme istatistiklerine erişim yetkiniz bulunmamaktadır");
            }

            // Geçici mock data
            var istatistik = new StokIstatistikDto
            {
                ToplamUrunSayisi = 156,
                StokVarUrunSayisi = 142,
                StokYokUrunSayisi = 14,
                DusukStokUyarisiSayisi = 8,
                YuksekStokUyarisiSayisi = 3,
                ToplamStokDegeri = 125750.50m,
                OrtalamaBirimMaliyet = 85.25m,
                ToplamStokMiktari = 1475,
                ToplamRezerveStok = 125,
                ToplamSatilabirStok = 1350,
                KategoriBazindaIstatistik = new List<StokKategoriIstatistikDto>
                {
                    new StokKategoriIstatistikDto
                    {
                        KategoriId = 1,
                        KategoriAdi = "Saç Bakım",
                        UrunSayisi = 45,
                        ToplamStok = 520,
                        ToplamDeger = 42500.00m,
                        OrtalamaBirimMaliyet = 81.73m
                    },
                    new StokKategoriIstatistikDto
                    {
                        KategoriId = 2,
                        KategoriAdi = "Saç Boyası",
                        UrunSayisi = 32,
                        ToplamStok = 285,
                        ToplamDeger = 35750.00m,
                        OrtalamaBirimMaliyet = 125.44m
                    }
                }
            };

            return Success(istatistik);
        }
        catch (Exception ex)
        {
            return ServerError<StokIstatistikDto>("Stok istatistikleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Toplu stok güncelleme
    /// </summary>
    /// <param name="guncellemeDto">Toplu güncelleme bilgileri</param>
    /// <returns>Güncelleme sonucu</returns>
    [HttpPost("bulk-update")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> BulkUpdate([FromBody] TopluStokGuncellemeDto guncellemeDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<List<StokDto>>(GetModelStateErrors());
        }

        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != guncellemeDto.IsletmeId)
            {
                return Unauthorized<List<StokDto>>("Bu işletmede toplu güncelleme yapma yetkiniz bulunmamaktadır");
            }

            // Geçici mock response
            var guncellenenStoklar = guncellemeDto.StokGuncellemeleri.Select(g => new StokDto
            {
                StokId = g.StokId,
                MevcutMiktar = g.YeniMiktar,
                BirimMaliyet = g.BirimMaliyet,
                ToplamMaliyet = g.BirimMaliyet * g.YeniMiktar,
                UrunAdi = $"Ürün {g.StokId}",
                UrunKodu = $"URN-{g.StokId:000}"
            }).ToList();

            return Success(guncellenenStoklar, $"{guncellemeDto.StokGuncellemeleri.Count} stok kaydı başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<List<StokDto>>("Toplu stok güncellemesi sırasında bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok rezerve et
    /// </summary>
    /// <param name="rezervasyonDto">Rezervasyon bilgileri</param>
    /// <returns>Rezervasyon durumu</returns>
    [HttpPost("reserve")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> ReserveStock([FromBody] StokRezervasyonDto rezervasyonDto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<bool>(GetModelStateErrors());
        }

        try
        {
            // Geçici mock response
            return Success(true, $"{rezervasyonDto.RezerveMiktari} adet ürün başarıyla rezerve edildi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Stok rezervasyonu sırasında bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok rezervasyonunu iptal et
    /// </summary>
    /// <param name="stokId">Stok ID</param>
    /// <param name="miktar">İptal edilecek miktar</param>
    /// <param name="referansNo">Referans numarası</param>
    /// <returns>İptal durumu</returns>
    [HttpPost("{stokId}/cancel-reservation")]
    [Authorize(Roles = "Admin,IsletmeAdmin,Calisan")]
    public async Task<IActionResult> CancelReservation(int stokId, [FromQuery] int miktar, [FromQuery] string? referansNo = null)
    {
        try
        {
            if (miktar <= 0)
            {
                return Error<bool>("İptal edilecek miktar 0'dan büyük olmalıdır");
            }

            // Geçici mock response
            return Success(true, $"{miktar} adet rezervasyon başarıyla iptal edildi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Rezervasyon iptali sırasında bir hata oluştu");
        }
    }

    /// <summary>
    /// Stok raporu oluştur
    /// </summary>
    /// <param name="isletmeId">İşletme ID</param>
    /// <param name="baslangicTarihi">Başlangıç tarihi</param>
    /// <param name="bitisTarihi">Bitiş tarihi</param>
    /// <returns>Stok raporu</returns>
    [HttpGet("report/{isletmeId}")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> GetStockReport(int isletmeId, [FromQuery] DateTime? baslangicTarihi = null, [FromQuery] DateTime? bitisTarihi = null)
    {
        try
        {
            // Yetki kontrolü
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != isletmeId)
            {
                return Unauthorized<StokRaporDto>("Bu işletme raporlarına erişim yetkiniz bulunmamaktadır");
            }

            var baslangic = baslangicTarihi ?? DateTime.Now.AddDays(-30);
            var bitis = bitisTarihi ?? DateTime.Now;

            // Geçici mock data
            var rapor = new StokRaporDto
            {
                RaporTarihi = DateTime.Now,
                IsletmeId = isletmeId,
                IsletmeAdi = "Test İşletme",
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis,
                Istatistikler = new StokIstatistikDto
                {
                    ToplamUrunSayisi = 156,
                    StokVarUrunSayisi = 142,
                    ToplamStokDegeri = 125750.50m,
                    ToplamStokMiktari = 1475
                }
            };

            return Success(rapor);
        }
        catch (Exception ex)
        {
            return ServerError<StokRaporDto>("Stok raporu oluşturulurken bir hata oluştu");
        }
    }
}
