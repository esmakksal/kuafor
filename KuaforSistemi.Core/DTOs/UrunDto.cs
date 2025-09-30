using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Kategori DTO'su
/// </summary>
public class KategoriDto : BaseDto
{
    public int KategoriId { get; set; }
    public string KategoriAdi { get; set; } = string.Empty;
    public string? KategoriSlug { get; set; }
    public string? Aciklama { get; set; }
    public int? UstKategoriId { get; set; }
    public string? ResimUrl { get; set; }
    public string? IconClass { get; set; }
    public int? SiraNo { get; set; }
    public bool? AnasayfadaGoster { get; set; }
    public bool? PopulerMi { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    // Navigation Properties
    public string? UstKategoriAdi { get; set; }
    public List<KategoriDto> AltKategoriler { get; set; } = new();
    public int UrunSayisi { get; set; }
}

/// <summary>
/// Kategori oluşturma DTO'su
/// </summary>
public class KategoriCreateDto
{
    [Required(ErrorMessage = "Kategori adı gereklidir")]
    [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir")]
    public string KategoriAdi { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Kategori slug en fazla 100 karakter olabilir")]
    public string? KategoriSlug { get; set; }

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir")]
    public string? Aciklama { get; set; }

    public int? UstKategoriId { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? ResimUrl { get; set; }

    public string? IconClass { get; set; }
    public int? SiraNo { get; set; }
    public bool AnasayfadaGoster { get; set; } = false;
    public bool PopulerMi { get; set; } = false;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}

/// <summary>
/// Marka DTO'su
/// </summary>
public class MarkaDto : BaseDto
{
    public int MarkaId { get; set; }
    public string MarkaAdi { get; set; } = string.Empty;
    public string? MarkaSlug { get; set; }
    public string? Aciklama { get; set; }
    public string? LogoUrl { get; set; }
    public string? Website { get; set; }
    public string? Ulke { get; set; }
    public bool? PopulerMi { get; set; }
    public int? SiraNo { get; set; }

    // Navigation Properties
    public int UrunSayisi { get; set; }
}

/// <summary>
/// Marka oluşturma DTO'su
/// </summary>
public class MarkaCreateDto
{
    [Required(ErrorMessage = "Marka adı gereklidir")]
    [StringLength(100, ErrorMessage = "Marka adı en fazla 100 karakter olabilir")]
    public string MarkaAdi { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Marka slug en fazla 100 karakter olabilir")]
    public string? MarkaSlug { get; set; }

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir")]
    public string? Aciklama { get; set; }

    [Url(ErrorMessage = "Geçerli bir logo URL'si giriniz")]
    public string? LogoUrl { get; set; }

    [Url(ErrorMessage = "Geçerli bir website URL'si giriniz")]
    public string? Website { get; set; }

    [StringLength(50, ErrorMessage = "Ülke en fazla 50 karakter olabilir")]
    public string? Ulke { get; set; }

    public bool PopulerMi { get; set; } = false;
    public int? SiraNo { get; set; }
}

/// <summary>
/// Ürün DTO'su
/// </summary>
public class UrunDto : BaseDto
{
    public int UrunId { get; set; }
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }
    public string UrunAdi { get; set; } = string.Empty;
    public string? UrunSlug { get; set; }
    public string? KisaAciklama { get; set; }
    public string? DetayliAciklama { get; set; }
    public string? Ozellikler { get; set; }
    public string? KullanimAlanlari { get; set; }
    public string? Icerik { get; set; }
    public string? KullanimTalimati { get; set; }
    public decimal SatisFiyati { get; set; }
    public decimal? AlisFiyati { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public DateTime? IndirimBaslangic { get; set; }
    public DateTime? IndirimBitis { get; set; }
    public string? Barkod { get; set; }
    public string? UrunKodu { get; set; }
    public decimal? Agirlik { get; set; }
    public decimal? Hacim { get; set; }
    public string? Renk { get; set; }
    public string? Aroma { get; set; }
    public int? MinimumStok { get; set; }
    public int? KritikStok { get; set; }
    public string? AnaResimUrl { get; set; }
    public string? GaleriResimleri { get; set; }
    public string? VideoUrl { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? Etiketler { get; set; }
    public bool? PopulerMi { get; set; }
    public bool? YeniMi { get; set; }
    public bool? IndirimliMi { get; set; }
    public bool? UcretsizKargoMu { get; set; }
    public decimal? OrtalamaPuan { get; set; }
    public int? YorumSayisi { get; set; }
    public int? SatisSayisi { get; set; }
    public int? GoruntulenmeSayisi { get; set; }
    public string? OnayDurumu { get; set; }

    // Navigation Properties
    public string? KategoriAdi { get; set; }
    public string? MarkaAdi { get; set; }
    public List<UrunVaryantDto> Varyantlar { get; set; } = new();
    public int ToplamStok { get; set; }
    public decimal? IndirimliFiyat => IndirimFiyat ?? SatisFiyati;
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < SatisFiyati;
}

/// <summary>
/// Ürün oluşturma DTO'su
/// </summary>
public class UrunCreateDto
{
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }

    [Required(ErrorMessage = "Ürün adı gereklidir")]
    [StringLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir")]
    public string UrunAdi { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Ürün slug en fazla 150 karakter olabilir")]
    public string? UrunSlug { get; set; }

    [StringLength(300, ErrorMessage = "Kısa açıklama en fazla 300 karakter olabilir")]
    public string? KisaAciklama { get; set; }

    [StringLength(2000, ErrorMessage = "Detaylı açıklama en fazla 2000 karakter olabilir")]
    public string? DetayliAciklama { get; set; }

    [StringLength(1000, ErrorMessage = "Özellikler en fazla 1000 karakter olabilir")]
    public string? Ozellikler { get; set; }

    [StringLength(500, ErrorMessage = "Kullanım alanları en fazla 500 karakter olabilir")]
    public string? KullanimAlanlari { get; set; }

    [StringLength(500, ErrorMessage = "İçerik en fazla 500 karakter olabilir")]
    public string? Icerik { get; set; }

    [StringLength(1000, ErrorMessage = "Kullanım talimatı en fazla 1000 karakter olabilir")]
    public string? KullanimTalimati { get; set; }

    [Required(ErrorMessage = "Satış fiyatı gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Satış fiyatı 0'dan büyük olmalıdır")]
    public decimal SatisFiyati { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Alış fiyatı 0'dan büyük olmalıdır")]
    public decimal? AlisFiyati { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "İndirim fiyatı 0'dan büyük olmalıdır")]
    public decimal? IndirimFiyat { get; set; }

    public DateTime? IndirimBaslangic { get; set; }
    public DateTime? IndirimBitis { get; set; }

    [StringLength(50, ErrorMessage = "Barkod en fazla 50 karakter olabilir")]
    public string? Barkod { get; set; }

    [StringLength(50, ErrorMessage = "Ürün kodu en fazla 50 karakter olabilir")]
    public string? UrunKodu { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Ağırlık 0'dan büyük olmalıdır")]
    public decimal? Agirlik { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Hacim 0'dan büyük olmalıdır")]
    public decimal? Hacim { get; set; }

    [StringLength(50, ErrorMessage = "Renk en fazla 50 karakter olabilir")]
    public string? Renk { get; set; }

    [StringLength(50, ErrorMessage = "Aroma en fazla 50 karakter olabilir")]
    public string? Aroma { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimum stok 0'dan büyük olmalıdır")]
    public int? MinimumStok { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kritik stok 0'dan büyük olmalıdır")]
    public int? KritikStok { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? AnaResimUrl { get; set; }

    public string? GaleriResimleri { get; set; }

    [Url(ErrorMessage = "Geçerli bir video URL'si giriniz")]
    public string? VideoUrl { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? Etiketler { get; set; }
    public bool PopulerMi { get; set; } = false;
    public bool YeniMi { get; set; } = false;
    public bool UcretsizKargoMu { get; set; } = false;
}

/// <summary>
/// Ürün varyant DTO'su
/// </summary>
public class UrunVaryantDto : BaseDto
{
    public int VaryantId { get; set; }
    public int? UrunId { get; set; }
    public string VaryantAdi { get; set; } = string.Empty;
    public string? VaryantTipi { get; set; }
    public decimal? EkFiyat { get; set; }
    public string? Barkod { get; set; }
    public string? UrunKodu { get; set; }
    public string? ResimUrl { get; set; }
    public int? SiraNo { get; set; }

    // Navigation Properties
    public string? UrunAdi { get; set; }
    public int StokMiktari { get; set; }
}

/// <summary>
/// Ürün varyant oluşturma DTO'su
/// </summary>
public class UrunVaryantCreateDto
{
    [Required(ErrorMessage = "Ürün ID gereklidir")]
    public int UrunId { get; set; }

    [Required(ErrorMessage = "Varyant adı gereklidir")]
    [StringLength(100, ErrorMessage = "Varyant adı en fazla 100 karakter olabilir")]
    public string VaryantAdi { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Varyant tipi en fazla 50 karakter olabilir")]
    public string? VaryantTipi { get; set; }

    public decimal? EkFiyat { get; set; }

    [StringLength(50, ErrorMessage = "Barkod en fazla 50 karakter olabilir")]
    public string? Barkod { get; set; }

    [StringLength(50, ErrorMessage = "Ürün kodu en fazla 50 karakter olabilir")]
    public string? UrunKodu { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? ResimUrl { get; set; }

    public int? SiraNo { get; set; }
}

/// <summary>
/// Ürün istatistik DTO'su
/// </summary>
public class UrunIstatistikDto
{
    public int ToplamUrun { get; set; }
    public int AktifUrun { get; set; }
    public int PasifUrun { get; set; }
    public decimal OrtalamaPiyat { get; set; }
    public decimal EnYuksekFiyat { get; set; }
    public decimal EnDusukFiyat { get; set; }
}

/// <summary>
/// Ürün arama DTO'su
/// </summary>
public class UrunSearchDto : PagedRequest
{
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }
    public decimal? MinFiyat { get; set; }
    public decimal? MaxFiyat { get; set; }
    public bool? PopulerMi { get; set; }
    public bool? YeniMi { get; set; }
    public bool? IndirimliMi { get; set; }
    public bool? StokVarMi { get; set; }
    public string? OnayDurumu { get; set; }
    public List<string> Etiketler { get; set; } = new();
    
    // Backward compatibility property
    public int Page 
    { 
        get => PageNumber; 
        set => PageNumber = value; 
    }
}

/// <summary>
/// Ürün liste DTO'su (liste görünümü için)
/// </summary>
public class UrunListDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? KisaAciklama { get; set; }
    public decimal Fiyat { get; set; }
    public decimal? IndirimFiyat { get; set; }
    public string? ResimUrl { get; set; }
    public string? KategoriAdi { get; set; }
    public string? MarkaAdi { get; set; }
    public int StokMiktari { get; set; }
    public bool Aktif { get; set; }
    public bool YeniUrun { get; set; }
    public bool Populer { get; set; }
    public decimal? OrtalamaPuan { get; set; }
    public int YorumSayisi { get; set; }
    public DateTime KayitTarihi { get; set; }
    public bool IndirimVarMi => IndirimFiyat.HasValue && IndirimFiyat < Fiyat;
    public decimal GecerliFiyat => IndirimFiyat ?? Fiyat;
}

/// <summary>
/// Ürün detay DTO'su (detay görünümü için)
/// </summary>
public class UrunDetayDto : UrunListDto
{
    public string? DetayliAciklama { get; set; }
    public string? Ozellikler { get; set; }
    public string? KullanimAlanlari { get; set; }
    public string? Icerik { get; set; }
    public string? KullanimTalimati { get; set; }
    public decimal? AlisFiyati { get; set; }
    public DateTime? IndirimBaslangic { get; set; }
    public DateTime? IndirimBitis { get; set; }
    public string? Barkod { get; set; }
    public string? UrunKodu { get; set; }
    public decimal? Agirlik { get; set; }
    public decimal? Hacim { get; set; }
    public string? Renk { get; set; }
    public string? Aroma { get; set; }
    public int? MinimumStok { get; set; }
    public int? KritikStok { get; set; }
    public List<string> GaleriResimleri { get; set; } = new();
    public string? VideoUrl { get; set; }
    public string? Etiketler { get; set; }
    public bool UcretsizKargoMu { get; set; }
    public int SatisSayisi { get; set; }
    public int GoruntulenmeSayisi { get; set; }
    public List<UrunVaryantDto> Varyantlar { get; set; } = new();
}

/// <summary>
/// Ürün güncelleme DTO'su
/// </summary>
public class UrunUpdateDto
{
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }

    [Required(ErrorMessage = "Ürün adı gereklidir")]
    [StringLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir")]
    public string UrunAdi { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Kısa açıklama en fazla 300 karakter olabilir")]
    public string? KisaAciklama { get; set; }

    [StringLength(2000, ErrorMessage = "Detaylı açıklama en fazla 2000 karakter olabilir")]
    public string? DetayliAciklama { get; set; }

    [StringLength(1000, ErrorMessage = "Özellikler en fazla 1000 karakter olabilir")]
    public string? Ozellikler { get; set; }

    [StringLength(500, ErrorMessage = "Kullanım alanları en fazla 500 karakter olabilir")]
    public string? KullanimAlanlari { get; set; }

    [StringLength(500, ErrorMessage = "İçerik en fazla 500 karakter olabilir")]
    public string? Icerik { get; set; }

    [StringLength(1000, ErrorMessage = "Kullanım talimatı en fazla 1000 karakter olabilir")]
    public string? KullanimTalimati { get; set; }

    [Required(ErrorMessage = "Satış fiyatı gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Satış fiyatı 0'dan büyük olmalıdır")]
    public decimal SatisFiyati { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Alış fiyatı 0'dan büyük olmalıdır")]
    public decimal? AlisFiyati { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "İndirim fiyatı 0'dan büyük olmalıdır")]
    public decimal? IndirimFiyat { get; set; }

    public DateTime? IndirimBaslangic { get; set; }
    public DateTime? IndirimBitis { get; set; }

    [StringLength(50, ErrorMessage = "Barkod en fazla 50 karakter olabilir")]
    public string? Barkod { get; set; }

    [StringLength(50, ErrorMessage = "Ürün kodu en fazla 50 karakter olabilir")]
    public string? UrunKodu { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Ağırlık 0'dan büyük olmalıdır")]
    public decimal? Agirlik { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Hacim 0'dan büyük olmalıdır")]
    public decimal? Hacim { get; set; }

    [StringLength(50, ErrorMessage = "Renk en fazla 50 karakter olabilir")]
    public string? Renk { get; set; }

    [StringLength(50, ErrorMessage = "Aroma en fazla 50 karakter olabilir")]
    public string? Aroma { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimum stok 0'dan büyük olmalıdır")]
    public int? MinimumStok { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kritik stok 0'dan büyük olmalıdır")]
    public int? KritikStok { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? AnaResimUrl { get; set; }

    public List<string> GaleriResimleri { get; set; } = new();

    [Url(ErrorMessage = "Geçerli bir video URL'si giriniz")]
    public string? VideoUrl { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? Etiketler { get; set; }
    public bool PopulerMi { get; set; }
    public bool YeniMi { get; set; }
    public bool UcretsizKargoMu { get; set; }
    public bool Aktif { get; set; } = true;
}

/// <summary>
/// Toplu ürün işlem DTO'su
/// </summary>
public class TopluUrunIslemDto
{
    [Required(ErrorMessage = "Ürün ID'leri gereklidir")]
    public List<int> UrunIdleri { get; set; } = new();

    [Required(ErrorMessage = "İşlem tipi gereklidir")]
    public string IslemTipi { get; set; } = string.Empty; // "aktif", "pasif", "sil", "kategori-degistir", "fiyat-guncelle"

    public object? IslemVerisi { get; set; } // İşleme göre farklı veri
}

/// <summary>
/// Toplu işlem sonuç DTO'su
/// </summary>
public class TopluIslemSonucDto
{
    public int ToplamIslem { get; set; }
    public int BasariliIslem { get; set; }
    public int BasarisizIslem { get; set; }
    public List<string> Hatalar { get; set; } = new();
    public string Mesaj { get; set; } = string.Empty;
}

