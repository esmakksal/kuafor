using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Stok liste DTO'su
/// </summary>
public class StokListDto : BaseDto
{
    public int StokId { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? VaryantAdi { get; set; }
    public string? IsletmeAdi { get; set; }
    public int MevcutStok { get; set; }
    public int RezerveStok { get; set; }
    public int SatilabirStok { get; set; }
    public int? MinimumStok { get; set; }
    public bool DusukStokUyarisi { get; set; }
}

/// <summary>
/// Stok detay DTO'su
/// </summary>
public class StokDetayDto : BaseDto
{
    public int StokId { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? VaryantAdi { get; set; }
    public string? IsletmeAdi { get; set; }
    public int MevcutStok { get; set; }
    public int RezerveStok { get; set; }
    public int SatilabirStok { get; set; }
    public int? MinimumStok { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public DateTime? SonGuncelleme { get; set; }
}

/// <summary>
/// Stok giriş DTO'su
/// </summary>
public class StokGirisDto
{
    public int StokId { get; set; }
    public int Miktar { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public string? Aciklama { get; set; }
    public string? ReferansNo { get; set; }
}

/// <summary>
/// Stok çıkış DTO'su
/// </summary>
public class StokCikisDto
{
    public int StokId { get; set; }
    public int Miktar { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public string? Aciklama { get; set; }
    public string? ReferansNo { get; set; }
}

/// <summary>
/// Stok hareket DTO'su
/// </summary>
public class StokHareketDto : BaseDto
{
    public int HareketId { get; set; }
    public string? UrunAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public int Miktar { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public DateTime Tarih { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>
/// Stok DTO'su
/// </summary>
public class StokDto : BaseDto
{
    public int StokId { get; set; }
    public int? UrunId { get; set; }
    public int? IsletmeId { get; set; }
    public int? UrunVaryantId { get; set; }
    public int MevcutMiktar { get; set; }
    public int? MinimumStokMiktari { get; set; }
    public int? MaksimumStokMiktari { get; set; }
    public int? RezerveEdilmis { get; set; }
    public int SatilabirStok { get; set; } // Computed: MevcutMiktar - RezerveEdilmis
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; } // Computed: MevcutMiktar * BirimMaliyet
    public string? DepoKonumu { get; set; }
    public string? RafKodu { get; set; }
    public DateTime? SonStokGirisTarihi { get; set; }
    public DateTime? SonStokCikisTarihi { get; set; }
    public DateTime? SonSayimTarihi { get; set; }
    public string? Notlar { get; set; }

    // Navigation Properties
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? VaryantAdi { get; set; }
    public string? IsletmeAdi { get; set; }
    public string? KategoriAdi { get; set; }
    public string? MarkaAdi { get; set; }
    public string? Birim { get; set; }

    // Hesaplanan Özellikler
    public bool DusukStokUyarisi => MevcutMiktar <= (MinimumStokMiktari ?? 0);
    public bool YuksekStokUyarisi => MaksimumStokMiktari.HasValue && MevcutMiktar >= MaksimumStokMiktari;
    public bool StokYok => MevcutMiktar <= 0;
    public decimal StokDolulukOrani => MaksimumStokMiktari.HasValue && MaksimumStokMiktari > 0 
        ? (decimal)MevcutMiktar / MaksimumStokMiktari.Value * 100 : 0;
}

/// <summary>
/// Stok oluşturma DTO'su
/// </summary>
public class StokCreateDto
{
    [Required(ErrorMessage = "Ürün ID gereklidir")]
    public int UrunId { get; set; }

    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    public int? UrunVaryantId { get; set; }

    [Required(ErrorMessage = "Mevcut miktar gereklidir")]
    [Range(0, int.MaxValue, ErrorMessage = "Mevcut miktar 0 veya pozitif olmalıdır")]
    public int MevcutMiktar { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimum stok miktarı 0 veya pozitif olmalıdır")]
    public int? MinimumStokMiktari { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Maksimum stok miktarı 0 veya pozitif olmalıdır")]
    public int? MaksimumStokMiktari { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Rezerve miktar 0 veya pozitif olmalıdır")]
    public int? RezerveEdilmis { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Birim maliyet 0 veya pozitif olmalıdır")]
    public decimal? BirimMaliyet { get; set; }

    [StringLength(50, ErrorMessage = "Depo konumu en fazla 50 karakter olabilir")]
    public string? DepoKonumu { get; set; }

    [StringLength(20, ErrorMessage = "Raf kodu en fazla 20 karakter olabilir")]
    public string? RafKodu { get; set; }

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir")]
    public string? Notlar { get; set; }
}

/// <summary>
/// Stok güncelleme DTO'su
/// </summary>
public class StokUpdateDto
{
    [Required(ErrorMessage = "Stok ID gereklidir")]
    public int StokId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Mevcut miktar 0 veya pozitif olmalıdır")]
    public int? MevcutMiktar { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimum stok miktarı 0 veya pozitif olmalıdır")]
    public int? MinimumStokMiktari { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Maksimum stok miktarı 0 veya pozitif olmalıdır")]
    public int? MaksimumStokMiktari { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Rezerve miktar 0 veya pozitif olmalıdır")]
    public int? RezerveEdilmis { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Birim maliyet 0 veya pozitif olmalıdır")]
    public decimal? BirimMaliyet { get; set; }

    [StringLength(50, ErrorMessage = "Depo konumu en fazla 50 karakter olabilir")]
    public string? DepoKonumu { get; set; }

    [StringLength(20, ErrorMessage = "Raf kodu en fazla 20 karakter olabilir")]
    public string? RafKodu { get; set; }

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir")]
    public string? Notlar { get; set; }
}

/// <summary>
/// Stok arama DTO'su
/// </summary>
public class StokSearchDto : PagedRequest
{
    public int? IsletmeId { get; set; }
    public int? UrunId { get; set; }
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }
    public string? DepoKonumu { get; set; }
    public string? RafKodu { get; set; }
    public bool? DusukStokUyarisi { get; set; }
    public bool? YuksekStokUyarisi { get; set; }
    public bool? StokYok { get; set; }
    public int? MinMiktar { get; set; }
    public int? MaxMiktar { get; set; }
    public decimal? MinMaliyet { get; set; }
    public decimal? MaxMaliyet { get; set; }
}

/// <summary>
/// Stok hareketi DTO'su
/// </summary>
public class StokHareketiDto : BaseDto
{
    public int HareketId { get; set; }
    public int? StokId { get; set; }
    public int? UrunId { get; set; }
    public int? IsletmeId { get; set; }
    public string HareketTipi { get; set; } = string.Empty; // Giriş, Çıkış, Transfer, Sayım, İptal
    public int Miktar { get; set; }
    public int? OncekiMiktar { get; set; }
    public int? YeniMiktar { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamTutar { get; set; }
    public string? ReferansNo { get; set; }
    public string? ReferansTip { get; set; } // Sipariş, Satış, Transfer, Sayım
    public int? ReferansId { get; set; }
    public string? Aciklama { get; set; }
    public DateTime HareketTarihi { get; set; }
    public int? IslemYapanKullaniciId { get; set; }

    // Navigation Properties
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? IsletmeAdi { get; set; }
    public string? IslemYapanKullanici { get; set; }
}

/// <summary>
/// Stok hareketi oluşturma DTO'su
/// </summary>
public class StokHareketiCreateDto
{
    [Required(ErrorMessage = "Stok ID gereklidir")]
    public int StokId { get; set; }

    [Required(ErrorMessage = "Hareket tipi gereklidir")]
    public string HareketTipi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Miktar gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Miktar 1'den büyük olmalıdır")]
    public int Miktar { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Birim maliyet 0 veya pozitif olmalıdır")]
    public decimal? BirimMaliyet { get; set; }

    [StringLength(50, ErrorMessage = "Referans no en fazla 50 karakter olabilir")]
    public string? ReferansNo { get; set; }

    [StringLength(20, ErrorMessage = "Referans tip en fazla 20 karakter olabilir")]
    public string? ReferansTip { get; set; }

    public int? ReferansId { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Aciklama { get; set; }

    public DateTime? HareketTarihi { get; set; }
}

/// <summary>
/// Stok transfer DTO'su
/// </summary>
public class StokTransferDto
{
    [Required(ErrorMessage = "Kaynak işletme ID gereklidir")]
    public int KaynakIsletmeId { get; set; }

    [Required(ErrorMessage = "Hedef işletme ID gereklidir")]
    public int HedefIsletmeId { get; set; }

    [Required(ErrorMessage = "Ürün ID gereklidir")]
    public int UrunId { get; set; }

    public int? UrunVaryantId { get; set; }

    [Required(ErrorMessage = "Transfer miktarı gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Transfer miktarı 1'den büyük olmalıdır")]
    public int TransferMiktari { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Aciklama { get; set; }
}

/// <summary>
/// Stok sayım DTO'su
/// </summary>
public class StokSayimDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    [Required(ErrorMessage = "Sayım tarihi gereklidir")]
    public DateTime SayimTarihi { get; set; }

    [StringLength(100, ErrorMessage = "Sayım yapan en fazla 100 karakter olabilir")]
    public string? SayimYapan { get; set; }

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir")]
    public string? Notlar { get; set; }

    [Required(ErrorMessage = "En az bir ürün sayımı gereklidir")]
    public List<StokSayimDetayDto> SayimDetaylari { get; set; } = new();
}

/// <summary>
/// Stok sayım detay DTO'su
/// </summary>
public class StokSayimDetayDto
{
    [Required(ErrorMessage = "Stok ID gereklidir")]
    public int StokId { get; set; }

    [Required(ErrorMessage = "Sayılan miktar gereklidir")]
    [Range(0, int.MaxValue, ErrorMessage = "Sayılan miktar 0 veya pozitif olmalıdır")]
    public int SayilanMiktar { get; set; }

    public int? MevcutMiktar { get; set; }
    public int? Fark { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunKodu { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>
/// Stok istatistik DTO'su
/// </summary>
public class StokIstatistikDto
{
    public int ToplamUrunSayisi { get; set; }
    public int StokVarUrunSayisi { get; set; }
    public int StokYokUrunSayisi { get; set; }
    public int DusukStokUyarisiSayisi { get; set; }
    public int YuksekStokUyarisiSayisi { get; set; }
    public decimal ToplamStokDegeri { get; set; }
    public decimal OrtalamaBirimMaliyet { get; set; }
    public int ToplamStokMiktari { get; set; }
    public int ToplamRezerveStok { get; set; }
    public int ToplamSatilabirStok { get; set; }
    public List<StokKategoriIstatistikDto> KategoriBazindaIstatistik { get; set; } = new();
    public List<StokDto> DusukStokUrunleri { get; set; } = new();
    public List<StokDto> EnCokSatilanUrunler { get; set; } = new();
}

/// <summary>
/// Stok kategori istatistik DTO'su
/// </summary>
public class StokKategoriIstatistikDto
{
    public int KategoriId { get; set; }
    public string KategoriAdi { get; set; } = string.Empty;
    public int UrunSayisi { get; set; }
    public int ToplamStok { get; set; }
    public decimal ToplamDeger { get; set; }
    public decimal OrtalamaBirimMaliyet { get; set; }
}

/// <summary>
/// Stok uyarı DTO'su
/// </summary>
public class StokUyariDto
{
    public int StokId { get; set; }
    public int? UrunId { get; set; }
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunKodu { get; set; } = string.Empty;
    public int MevcutStok { get; set; }
    public int MevcutMiktar { get; set; }
    public int MinimumStok { get; set; }
    public int? MinimumStokMiktari { get; set; }
    public string UyariTipi { get; set; } = string.Empty; // DusukStok, Tukendi, YuksekStok
    public string UyariMesaji { get; set; } = string.Empty;
    public DateTime UyariTarihi { get; set; }
    public bool Okundu { get; set; }
    public string IsletmeAdi { get; set; } = string.Empty;
}

/// <summary>
/// Stok rapor DTO'su
/// </summary>
public class StokRaporDto
{
    public DateTime RaporTarihi { get; set; }
    public int IsletmeId { get; set; }
    public string IsletmeAdi { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public StokIstatistikDto Istatistikler { get; set; } = new();
    public List<StokHareketiDto> StokHareketleri { get; set; } = new();
    public List<StokDto> MevcutStoklar { get; set; } = new();
}


/// <summary>
/// Toplu stok güncelleme DTO'su
/// </summary>
public class TopluStokGuncellemeDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    [Required(ErrorMessage = "En az bir stok güncellemesi gereklidir")]
    public List<StokGuncellemeDetayDto> StokGuncellemeleri { get; set; } = new();

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Aciklama { get; set; }
}

/// <summary>
/// Stok güncelleme detay DTO'su
/// </summary>
public class StokGuncellemeDetayDto
{
    [Required(ErrorMessage = "Stok ID gereklidir")]
    public int StokId { get; set; }

    [Required(ErrorMessage = "Yeni miktar gereklidir")]
    [Range(0, int.MaxValue, ErrorMessage = "Yeni miktar 0 veya pozitif olmalıdır")]
    public int YeniMiktar { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Birim maliyet 0 veya pozitif olmalıdır")]
    public decimal? BirimMaliyet { get; set; }

    public string? Aciklama { get; set; }
}

/// <summary>
/// Stok rezervasyon DTO'su
/// </summary>
public class StokRezervasyonDto
{
    [Required(ErrorMessage = "Stok ID gereklidir")]
    public int StokId { get; set; }

    [Required(ErrorMessage = "Rezerve miktarı gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Rezerve miktarı 1'den büyük olmalıdır")]
    public int RezerveMiktari { get; set; }

    [StringLength(50, ErrorMessage = "Referans no en fazla 50 karakter olabilir")]
    public string? ReferansNo { get; set; }

    [StringLength(20, ErrorMessage = "Referans tip en fazla 20 karakter olabilir")]
    public string? ReferansTip { get; set; } // Sipariş, Randevu

    public int? ReferansId { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Aciklama { get; set; }
}
