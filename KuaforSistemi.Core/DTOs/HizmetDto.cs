using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Hizmet liste DTO'su
/// </summary>
public class HizmetListDto : BaseDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public decimal Fiyat { get; set; }
    public int Sure { get; set; }
    public string? ResimUrl { get; set; }
    public string? KategoriAdi { get; set; }
    public string? IsletmeAdi { get; set; }
    public decimal? OrtalamaPuan { get; set; }
    public int DegerlendirmeSayisi { get; set; }
    public bool PopulerMi { get; set; }
}

/// <summary>
/// Hizmet detay DTO'su
/// </summary>
public class HizmetDetayDto : BaseDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public string? DetayliAciklama { get; set; }
    public decimal Fiyat { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public int Sure { get; set; }
    public int? HazirlikSuresi { get; set; }
    public string? ResimUrl { get; set; }
    public bool PopulerMi { get; set; }
    public bool YeniMi { get; set; }
    public bool OnlineRezervasyonAktif { get; set; }
    public int? MinYas { get; set; }
    public int? MaxYas { get; set; }
    public string? Cinsiyet { get; set; }
    public int? SiraNo { get; set; }
    public int IsletmeId { get; set; }
    public string? IsletmeAdi { get; set; }
    public int? KategoriId { get; set; }
    public string? KategoriAdi { get; set; }
    public decimal? OrtalamaPuan { get; set; }
    public int DegerlendirmeSayisi { get; set; }
    public int RandevuSayisi { get; set; }
    public List<HizmetDegerlendirmeDto> Degerlendirmeler { get; set; } = new();
}

/// <summary>
/// Hizmet DTO'su
/// </summary>
public class HizmetDto : BaseDto
{
    public int HizmetId { get; set; }
    public int? IsletmeId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public string? Kategori { get; set; }
    public string? Aciklama { get; set; }
    public string? DetayliAciklama { get; set; }
    public decimal Fiyat { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public int Sure { get; set; } // Dakika cinsinden
    public int? HazirlikSuresi { get; set; }
    public string? ResimUrl { get; set; }
    public bool? PopulerMi { get; set; }
    public bool? YeniMi { get; set; }
    public bool? OnlineRezervasyonAktif { get; set; }
    public int? MinYas { get; set; }
    public int? MaxYas { get; set; }
    public string? Cinsiyet { get; set; }
    public int? SiraNo { get; set; }

    // Navigation Properties
    public string? IsletmeAdi { get; set; }
    public int RandevuSayisi { get; set; }
    public decimal? OrtalamaPuan { get; set; }
    public int DegerlendirmeSayisi { get; set; }
    public decimal? IndirimliFiyat => IndirimFiyat ?? Fiyat;
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < Fiyat;
    public int ToplamSure => Sure + (HazirlikSuresi ?? 0);
}

/// <summary>
/// Hizmet oluşturma DTO'su
/// </summary>
public class HizmetCreateDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    [Required(ErrorMessage = "Hizmet adı gereklidir")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir")]
    public string HizmetAdi { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Kategori en fazla 50 karakter olabilir")]
    public string? Kategori { get; set; }

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir")]
    public string? Aciklama { get; set; }

    [StringLength(1000, ErrorMessage = "Detaylı açıklama en fazla 1000 karakter olabilir")]
    public string? DetayliAciklama { get; set; }

    [Required(ErrorMessage = "Fiyat gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
    public decimal Fiyat { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "İndirim fiyatı 0'dan büyük olmalıdır")]
    public decimal? IndirimFiyat { get; set; }

    [Required(ErrorMessage = "Süre gereklidir")]
    [Range(5, 480, ErrorMessage = "Süre 5-480 dakika arasında olmalıdır")]
    public int Sure { get; set; }

    [Range(0, 120, ErrorMessage = "Hazırlık süresi 0-120 dakika arasında olmalıdır")]
    public int? HazirlikSuresi { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? ResimUrl { get; set; }

    public bool PopulerMi { get; set; } = false;
    public bool YeniMi { get; set; } = false;
    public bool OnlineRezervasyonAktif { get; set; } = true;

    [Range(0, 100, ErrorMessage = "Minimum yaş 0-100 arasında olmalıdır")]
    public int? MinYas { get; set; }

    [Range(0, 100, ErrorMessage = "Maksimum yaş 0-100 arasında olmalıdır")]
    public int? MaxYas { get; set; }

    public string? Cinsiyet { get; set; } // Kadın, Erkek, Unisex
    public int? SiraNo { get; set; }
}

/// <summary>
/// Hizmet güncelleme DTO'su
/// </summary>
public class HizmetUpdateDto
{
    [Required(ErrorMessage = "Hizmet ID gereklidir")]
    public int HizmetId { get; set; }

    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir")]
    public string? HizmetAdi { get; set; }

    [StringLength(50, ErrorMessage = "Kategori en fazla 50 karakter olabilir")]
    public string? Kategori { get; set; }

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir")]
    public string? Aciklama { get; set; }

    [StringLength(1000, ErrorMessage = "Detaylı açıklama en fazla 1000 karakter olabilir")]
    public string? DetayliAciklama { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
    public decimal? Fiyat { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "İndirim fiyatı 0'dan büyük olmalıdır")]
    public decimal? IndirimFiyat { get; set; }

    [Range(5, 480, ErrorMessage = "Süre 5-480 dakika arasında olmalıdır")]
    public int? Sure { get; set; }

    [Range(0, 120, ErrorMessage = "Hazırlık süresi 0-120 dakika arasında olmalıdır")]
    public int? HazirlikSuresi { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? ResimUrl { get; set; }

    public bool? PopulerMi { get; set; }
    public bool? YeniMi { get; set; }
    public bool? OnlineRezervasyonAktif { get; set; }

    [Range(0, 100, ErrorMessage = "Minimum yaş 0-100 arasında olmalıdır")]
    public int? MinYas { get; set; }

    [Range(0, 100, ErrorMessage = "Maksimum yaş 0-100 arasında olmalıdır")]
    public int? MaxYas { get; set; }

    public string? Cinsiyet { get; set; }
    public int? SiraNo { get; set; }
}

/// <summary>
/// Hizmet arama DTO'su
/// </summary>
public class HizmetSearchDto : PagedRequest
{
    public int? IsletmeId { get; set; }
    public string? Kategori { get; set; }
    public decimal? MinFiyat { get; set; }
    public decimal? MaxFiyat { get; set; }
    public int? MinSure { get; set; }
    public int? MaxSure { get; set; }
    public bool? PopulerMi { get; set; }
    public bool? YeniMi { get; set; }
    public bool? OnlineRezervasyonAktif { get; set; }
    public string? Cinsiyet { get; set; }
    public int? MinYas { get; set; }
    public int? MaxYas { get; set; }
}

/// <summary>
/// Hizmet kategori DTO'su
/// </summary>
public class HizmetKategoriDto
{
    public string KategoriAdi { get; set; } = string.Empty;
    public int HizmetSayisi { get; set; }
    public decimal OrtalamaSure { get; set; }
    public decimal OrtalamaTutar { get; set; }
    public List<HizmetDto> Hizmetler { get; set; } = new();
}

/// <summary>
/// Hizmet istatistik DTO'su
/// </summary>
public class HizmetIstatistikDto
{
    public int ToplamHizmet { get; set; }
    public int AktifHizmet { get; set; }
    public int PopulerHizmet { get; set; }
    public int YeniHizmet { get; set; }
    public int OnlineRezervasyonAktifHizmet { get; set; }
    public decimal OrtalamaSure { get; set; }
    public decimal OrtalamaTutar { get; set; }
    public decimal EnYuksekTutar { get; set; }
    public decimal EnDusukTutar { get; set; }
    public List<HizmetKategoriDto> KategoriBazindaIstatistik { get; set; } = new();
    public List<HizmetDto> EnPopulerHizmetler { get; set; } = new();
}

/// <summary>
/// Hizmet değerlendirme DTO'su
/// </summary>
public class HizmetDegerlendirmeDto : BaseDto
{
    public int Id { get; set; }
    public int? RandevuId { get; set; }
    public int? MusteriId { get; set; }
    public int? HizmetId { get; set; }
    public int? Puan { get; set; } // 1-5 arası
    public string? Yorum { get; set; }
    public DateTime? DegerlendirmeTarihi { get; set; }
    public bool? Onaylandi { get; set; }

    // Navigation Properties
    public string? MusteriAdi { get; set; }
    public string? HizmetAdi { get; set; }
    public DateTime? RandevuTarihi { get; set; }
}

/// <summary>
/// Hizmet değerlendirme oluşturma DTO'su
/// </summary>
public class HizmetDegerlendirmeCreateDto
{
    [Required(ErrorMessage = "Randevu ID gereklidir")]
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Hizmet ID gereklidir")]
    public int HizmetId { get; set; }

    [Required(ErrorMessage = "Puan gereklidir")]
    [Range(1, 5, ErrorMessage = "Puan 1-5 arasında olmalıdır")]
    public int Puan { get; set; }

    [StringLength(500, ErrorMessage = "Yorum en fazla 500 karakter olabilir")]
    public string? Yorum { get; set; }
}

/// <summary>
/// Hizmet fiyat geçmişi DTO'su
/// </summary>
public class HizmetFiyatGecmisiDto
{
    public int Id { get; set; }
    public int HizmetId { get; set; }
    public decimal EskiFiyat { get; set; }
    public decimal YeniFiyat { get; set; }
    public DateTime DegisimTarihi { get; set; }
    public string? Aciklama { get; set; }
    public string? DegistirenKullanici { get; set; }
}

/// <summary>
/// Hizmet paket DTO'su
/// </summary>
public class HizmetPaketDto : BaseDto
{
    public int PaketId { get; set; }
    public int? IsletmeId { get; set; }
    public string PaketAdi { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public decimal ToplamFiyat { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public int ToplamSure { get; set; }
    public bool? PopulerMi { get; set; }
    public List<HizmetDto> Hizmetler { get; set; } = new();
    public decimal? IndirimliFiyat => IndirimFiyat ?? ToplamFiyat;
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < ToplamFiyat;
}

/// <summary>
/// Hizmet paket oluşturma DTO'su
/// </summary>
public class HizmetPaketCreateDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    [Required(ErrorMessage = "Paket adı gereklidir")]
    [StringLength(100, ErrorMessage = "Paket adı en fazla 100 karakter olabilir")]
    public string PaketAdi { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "En az bir hizmet seçilmelidir")]
    public List<int> HizmetIdleri { get; set; } = new();

    [Range(0, double.MaxValue, ErrorMessage = "İndirim fiyatı 0'dan büyük olmalıdır")]
    public decimal? IndirimFiyat { get; set; }

    public bool PopulerMi { get; set; } = false;
}

/// <summary>
/// Popüler hizmet DTO'su
/// </summary>
public class PopulerHizmetDto
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public int Sure { get; set; }
    public string? ResimUrl { get; set; }
    public int RandevuSayisi { get; set; }
    public decimal? OrtalamaPuan { get; set; }
    public int DegerlendirmeSayisi { get; set; }
    public string? IsletmeAdi { get; set; }
}
