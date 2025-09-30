using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Müşteri sepeti DTO'su
/// </summary>
public class MusteriSepetiDto : BaseDto
{
    public int SepetId { get; set; }
    public int? MusteriId { get; set; }
    public int? UrunId { get; set; }
    public int? UrunVaryantId { get; set; }
    public int Miktar { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal ToplamFiyat { get; set; }
    public DateTime EklenmeTarihi { get; set; }

    // Navigation Properties
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? UrunAciklama { get; set; }
    public string? VaryantAdi { get; set; }
    public string? UrunResmi { get; set; }
    public string? MarkaAdi { get; set; }
    public bool StokVarMi { get; set; }
    public int MevcutStok { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < BirimFiyat;
    public decimal GecerliFiyat => IndirimFiyat ?? BirimFiyat;
}

/// <summary>
/// Sepete ürün ekleme DTO'su
/// </summary>
public class SepeteEkleDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Ürün ID gereklidir")]
    public int UrunId { get; set; }

    public int? UrunVaryantId { get; set; }

    [Required(ErrorMessage = "Miktar gereklidir")]
    [Range(1, 100, ErrorMessage = "Miktar 1-100 arasında olmalıdır")]
    public int Miktar { get; set; }
}

/// <summary>
/// Sepet güncelleme DTO'su
/// </summary>
public class SepetGuncellemeDto
{
    [Required(ErrorMessage = "Sepet ID gereklidir")]
    public int SepetId { get; set; }

    [Required(ErrorMessage = "Miktar gereklidir")]
    [Range(1, 100, ErrorMessage = "Miktar 1-100 arasında olmalıdır")]
    public int Miktar { get; set; }
}

/// <summary>
/// Sepet özet DTO'su
/// </summary>
public class SepetOzetDto
{
    public int MusteriId { get; set; }
    public int ToplamUrunSayisi { get; set; }
    public int ToplamMiktar { get; set; }
    public decimal AraToplamTutar { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal KargoUcreti { get; set; }
    public decimal ToplamTutar { get; set; }
    public List<MusteriSepetiDto> SepetUrunleri { get; set; } = new();
    public bool UcretsizKargo => AraToplamTutar >= 500; // 500 TL üzeri ücretsiz kargo
    public decimal UcretsizKargoIcinKalanTutar => UcretsizKargo ? 0 : Math.Max(0, 500 - AraToplamTutar);
}

/// <summary>
/// Sipariş DTO'su
/// </summary>
public class SiparisDto : BaseDto
{
    public int SiparisId { get; set; }
    public int? MusteriId { get; set; }
    public string SiparisNo { get; set; } = string.Empty;
    public string? SiparisNumarasi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? TakipNumarasi { get; set; }
    public DateTime SiparisTarihi { get; set; }
    public string SiparisDurumu { get; set; } = string.Empty; // Beklemede, Onaylandi, Hazirlaniyor, Kargoda, Teslim Edildi, İptal Edildi
    public decimal AraToplamTutar { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal KargoUcreti { get; set; }
    public decimal ToplamTutar { get; set; }
    public string? OdemeYontemi { get; set; }
    public string? OdemeDurumu { get; set; } // Beklemede, Odendi, İade Edildi
    public DateTime? OdemeTarihi { get; set; }
    public string? KargoFirmasi { get; set; }
    public string? KargoTakipNo { get; set; }
    public DateTime? KargoTarihi { get; set; }
    public DateTime? TeslimTarihi { get; set; }
    public AdresDto? TeslimatAdresi { get; set; }
    public AdresDto? FaturaAdresi { get; set; }
    public string? Notlar { get; set; }

    // Navigation Properties
    public string? MusteriAdi { get; set; }
    public string? MusteriTelefon { get; set; }
    public string? MusteriEmail { get; set; }
    public List<SiparisDetayDto> SiparisDetaylari { get; set; } = new();
    public int ToplamUrunSayisi => SiparisDetaylari.Sum(d => d.Miktar);
}

/// <summary>
/// Sipariş detay DTO'su
/// </summary>
public class SiparisDetayDto : BaseDto
{
    public int DetayId { get; set; }
    public int? SiparisId { get; set; }
    public int? UrunId { get; set; }
    public int? UrunVaryantId { get; set; }
    public int Miktar { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal ToplamFiyat { get; set; }

    // Navigation Properties
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? VaryantAdi { get; set; }
    public string? UrunResmi { get; set; }
    public string? MarkaAdi { get; set; }
    public string? UrunAciklama { get; set; }
    public string? UrunResimUrl { get; set; }
}

/// <summary>
/// Sipariş oluşturma DTO'su
/// </summary>
public class SiparisOlusturDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Ödeme yöntemi gereklidir")]
    public string OdemeYontemi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Teslimat adresi gereklidir")]
    [StringLength(500, ErrorMessage = "Teslimat adresi en fazla 500 karakter olabilir")]
    public string TeslimatAdresi { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Fatura adresi en fazla 500 karakter olabilir")]
    public string? FaturaAdresi { get; set; }

    [StringLength(1000, ErrorMessage = "Notlar en fazla 1000 karakter olabilir")]
    public string? Notlar { get; set; }

    public bool SepettenOlustur { get; set; } = true;

    // Sepetten oluşturulmuyorsa manuel ürünler
    public List<SiparisDetayOlusturDto>? SiparisDetaylari { get; set; }
}

/// <summary>
/// Sipariş detay oluşturma DTO'su
/// </summary>
public class SiparisDetayOlusturDto
{
    [Required(ErrorMessage = "Ürün ID gereklidir")]
    public int UrunId { get; set; }

    public int? UrunVaryantId { get; set; }

    [Required(ErrorMessage = "Miktar gereklidir")]
    [Range(1, 100, ErrorMessage = "Miktar 1-100 arasında olmalıdır")]
    public int Miktar { get; set; }
}

/// <summary>
/// Sipariş durum güncelleme DTO'su
/// </summary>
public class SiparisDurumGuncellemeDto
{
    [Required(ErrorMessage = "Sipariş ID gereklidir")]
    public int SiparisId { get; set; }

    [Required(ErrorMessage = "Yeni durum gereklidir")]
    public string YeniDurum { get; set; } = string.Empty;

    public string? KargoFirmasi { get; set; }
    public string? KargoTakipNo { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>
/// Sipariş arama DTO'su
/// </summary>
public class SiparisAramaDto : PagedRequest
{
    public int? MusteriId { get; set; }
    public string? SiparisNo { get; set; }
    public string? SiparisDurumu { get; set; }
    public string? OdemeDurumu { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public decimal? MinTutar { get; set; }
    public decimal? MaxTutar { get; set; }
}

/// <summary>
/// Ödeme işlem DTO'su
/// </summary>
public class OdemeIslemDto : BaseDto
{
    public int IslemId { get; set; }
    public int? SiparisId { get; set; }
    public int? MusteriId { get; set; }
    public string IslemTipi { get; set; } = string.Empty; // Odeme, İade, İptal
    public decimal Tutar { get; set; }
    public string OdemeYontemi { get; set; } = string.Empty; // Kredi Kartı, Nakit, Havale
    public string IslemDurumu { get; set; } = string.Empty; // Basarili, Basarisiz, Beklemede
    public DateTime IslemTarihi { get; set; }
    public string? ReferansNo { get; set; }
    public string? BankaReferansNo { get; set; }
    public string? HataMesaji { get; set; }
    public string? Aciklama { get; set; }

    // Navigation Properties
    public string? SiparisNo { get; set; }
    public string? MusteriAdi { get; set; }
}

/// <summary>
/// Ödeme işlem oluşturma DTO'su
/// </summary>
public class OdemeIslemOlusturDto
{
    [Required(ErrorMessage = "Sipariş ID gereklidir")]
    public int SiparisId { get; set; }

    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "İşlem tipi gereklidir")]
    public string IslemTipi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tutar gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır")]
    public decimal Tutar { get; set; }

    [Required(ErrorMessage = "Ödeme yöntemi gereklidir")]
    public string OdemeYontemi { get; set; } = string.Empty;

    public string? ReferansNo { get; set; }
    public string? Aciklama { get; set; }

    // Kredi kartı bilgileri (güvenlik için şifrelenmeli)
    public string? KartNumarasi { get; set; }
    public string? KartSahibi { get; set; }
    public string? SonKullanmaTarihi { get; set; }
    public string? CVV { get; set; }
}

/// <summary>
/// Kampanya DTO'su
/// </summary>
public class KampanyaDto : BaseDto
{
    public int KampanyaId { get; set; }
    public string KampanyaAdi { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public string KampanyaTipi { get; set; } = string.Empty; // Yuzde, Tutar, UcretsizKargo
    public decimal IndirimDegeri { get; set; }
    public decimal? MinimumSepetTutari { get; set; }
    public decimal? MaksimumIndirimTutari { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public int? KullanımLimiti { get; set; }
    public int KullanımSayisi { get; set; }
    public string? KuponKodu { get; set; }
    public bool? YeniMusteriMi { get; set; }
    public string? HedefKategori { get; set; }
    public string? HedefMarka { get; set; }

    // Hesaplanan Özellikler
    public bool AktifMi => DateTime.Now >= BaslangicTarihi && DateTime.Now <= BitisTarihi && Aktif == true;
    public bool KullanılabilirMi => AktifMi && (KullanımLimiti == null || KullanımSayisi < KullanımLimiti);
    public int KalanKullanim => KullanımLimiti.HasValue ? Math.Max(0, KullanımLimiti.Value - KullanımSayisi) : int.MaxValue;
}

/// <summary>
/// Kampanya oluşturma DTO'su
/// </summary>
public class KampanyaOlusturDto
{
    [Required(ErrorMessage = "Kampanya adı gereklidir")]
    [StringLength(100, ErrorMessage = "Kampanya adı en fazla 100 karakter olabilir")]
    public string KampanyaAdi { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "Kampanya tipi gereklidir")]
    public string KampanyaTipi { get; set; } = string.Empty;

    [Required(ErrorMessage = "İndirim değeri gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "İndirim değeri 0'dan büyük olmalıdır")]
    public decimal IndirimDegeri { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Minimum sepet tutarı 0 veya pozitif olmalıdır")]
    public decimal? MinimumSepetTutari { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Maksimum indirim tutarı 0 veya pozitif olmalıdır")]
    public decimal? MaksimumIndirimTutari { get; set; }

    [Required(ErrorMessage = "Başlangıç tarihi gereklidir")]
    public DateTime BaslangicTarihi { get; set; }

    [Required(ErrorMessage = "Bitiş tarihi gereklidir")]
    public DateTime BitisTarihi { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kullanım limiti 1'den büyük olmalıdır")]
    public int? KullanımLimiti { get; set; }

    [StringLength(20, ErrorMessage = "Kupon kodu en fazla 20 karakter olabilir")]
    public string? KuponKodu { get; set; }

    public bool? YeniMusteriMi { get; set; }
    public string? HedefKategori { get; set; }
    public string? HedefMarka { get; set; }
}

/// <summary>
/// Kupon uygulama DTO'su
/// </summary>
public class KuponUygulamaDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Kupon kodu gereklidir")]
    [StringLength(20, ErrorMessage = "Kupon kodu en fazla 20 karakter olabilir")]
    public string KuponKodu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sepet tutarı gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Sepet tutarı 0'dan büyük olmalıdır")]
    public decimal SepetTutari { get; set; }
}

/// <summary>
/// Kupon uygulama sonuç DTO'su
/// </summary>
public class KuponUygulaSonucDto
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public decimal IndirimTutari { get; set; }
    public decimal YeniSepetTutari { get; set; }
    public KampanyaDto? UygulananKampanya { get; set; }
}

/// <summary>
/// Müşteri favori DTO'su
/// </summary>
public class MusteriFavoriDto : BaseDto
{
    public int FavoriId { get; set; }
    public int? MusteriId { get; set; }
    public int? UrunId { get; set; }
    public DateTime EklenmeTarihi { get; set; }

    // Navigation Properties
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? UrunResmi { get; set; }
    public string? MarkaAdi { get; set; }
    public decimal Fiyat { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public bool StokVarMi { get; set; }
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < Fiyat;
    public decimal GecerliFiyat => IndirimFiyat ?? Fiyat;
}

/// <summary>
/// Favori ekleme DTO'su
/// </summary>
public class FavoriEkleDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Ürün ID gereklidir")]
    public int UrunId { get; set; }
}

/// <summary>
/// E-ticaret istatistik DTO'su
/// </summary>
public class EticaretIstatistikDto
{
    public int ToplamSiparisSayisi { get; set; }
    public int BeklemedeSiparisSayisi { get; set; }
    public int OnaylanmisSiparisSayisi { get; set; }
    public int TeslimEdilmisSiparisSayisi { get; set; }
    public int IptalEdilmisSiparisSayisi { get; set; }
    public decimal ToplamSatisTutari { get; set; }
    public decimal OrtalamaSepetTutari { get; set; }
    public decimal ToplamIndirimTutari { get; set; }
    public int ToplamMusteriSayisi { get; set; }
    public int AktifSepetSayisi { get; set; }
    public int ToplamFavoriSayisi { get; set; }
    public List<PopulerUrunDto> EnCokSatilanUrunler { get; set; } = new();
    public List<KampanyaDto> AktifKampanyalar { get; set; } = new();
}

/// <summary>
/// Popüler ürün DTO'su
/// </summary>
public class PopulerUrunDto
{
    public int UrunId { get; set; }
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunKodu { get; set; } = string.Empty;
    public string? UrunResmi { get; set; }
    public string? MarkaAdi { get; set; }
    public decimal Fiyat { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public int SatisMiktari { get; set; }
    public decimal SatisTutari { get; set; }
    public int FavoriSayisi { get; set; }
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < Fiyat;
    public decimal GecerliFiyat => IndirimFiyat ?? Fiyat;
}

/// <summary>
/// Sipariş özet DTO'su
/// </summary>
public class SiparisOzetDto
{
    public DateTime Tarih { get; set; }
    public int SiparisSayisi { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal OrtalamaTutar { get; set; }
}

/// <summary>
/// Aylık satış raporu DTO'su
/// </summary>
public class AylikSatisRaporuDto
{
    public int Yil { get; set; }
    public int Ay { get; set; }
    public string AyAdi { get; set; } = string.Empty;
    public int SiparisSayisi { get; set; }
    public decimal ToplamSatisTutari { get; set; }
    public decimal OrtalamaSepetTutari { get; set; }
    public int YeniMusteriSayisi { get; set; }
    public List<SiparisOzetDto> GunlukOzetler { get; set; } = new();
    public List<PopulerUrunDto> EnCokSatilanUrunler { get; set; } = new();
}
