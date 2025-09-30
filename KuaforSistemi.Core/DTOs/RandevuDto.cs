using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Randevu liste DTO'su
/// </summary>
public class RandevuListDto : BaseDto
{
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public string? MusteriAdi { get; set; }
    public string? KuaforAdi { get; set; }
    public string? HizmetAdi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public decimal? ToplamTutar { get; set; }
}

/// <summary>
/// Randevu detay DTO'su
/// </summary>
public class RandevuDetayDto : BaseDto
{
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public TimeSpan? BitisSaati { get; set; }
    public string? MusteriAdi { get; set; }
    public string? KuaforAdi { get; set; }
    public string? HizmetAdi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public decimal? ToplamTutar { get; set; }
    public string? Notlar { get; set; }
}

/// <summary>
/// Randevu takvim DTO'su
/// </summary>
public class RandevuCalendarDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string? Color { get; set; }
    public string? MusteriAdi { get; set; }
    public string? KuaforAdi { get; set; }
}

/// <summary>
/// Randevu DTO'su
/// </summary>
public class RandevuDto : BaseDto
{
    public int RandevuId { get; set; }
    public int? IsletmeId { get; set; }
    public int? MusteriId { get; set; }
    public int? KuaforId { get; set; }
    public int? HizmetId { get; set; }
    public int? SalonId { get; set; }
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public TimeSpan? BitisSaati { get; set; }
    public List<int>? HizmetIds { get; set; } = new();
    public string? MusteriNotu { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? IptalNedeni { get; set; }
    public decimal? Fiyat { get; set; }
    public decimal? IndirimTutari { get; set; }
    public decimal? ToplamTutar { get; set; }
    public string? OdemeDurumu { get; set; }
    public string? OdemeYontemi { get; set; }
    public string? Notlar { get; set; }
    public string? KuaforNotu { get; set; }
    public bool? OnlineRandevuMu { get; set; }
    public string? OnayKodu { get; set; }

    // Navigation Properties
    public string? IsletmeAdi { get; set; }
    public string? MusteriAdi { get; set; }
    public string? KuaforAdi { get; set; }
    public string? HizmetAdi { get; set; }
}

/// <summary>
/// Randevu oluşturma DTO'su
/// </summary>
public class RandevuCreateDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Kuaför ID gereklidir")]
    public int KuaforId { get; set; }

    [Required(ErrorMessage = "Hizmet ID gereklidir")]
    public int HizmetId { get; set; }

    [Required(ErrorMessage = "Randevu tarihi gereklidir")]
    public DateTime RandevuTarihi { get; set; }

    [Required(ErrorMessage = "Randevu saati gereklidir")]
    public TimeSpan RandevuSaati { get; set; }

    public decimal? Fiyat { get; set; }
    public decimal? IndirimTutari { get; set; }
    public string? MusteriNotu { get; set; }
    public string? Notlar { get; set; }
    public bool OnlineRandevuMu { get; set; } = true;
}

/// <summary>
/// Randevu güncelleme DTO'su
/// </summary>
public class RandevuUpdateDto
{
    [Required(ErrorMessage = "Randevu ID gereklidir")]
    public int RandevuId { get; set; }

    public int? KuaforId { get; set; }
    public int? HizmetId { get; set; }
    public DateTime? RandevuTarihi { get; set; }
    public TimeSpan? RandevuSaati { get; set; }
    public string? Durum { get; set; }
    public string? IptalNedeni { get; set; }
    public decimal? Fiyat { get; set; }
    public decimal? IndirimTutari { get; set; }
    public string? OdemeDurumu { get; set; }
    public string? OdemeYontemi { get; set; }
    public string? Notlar { get; set; }
    public string? MusteriNotu { get; set; }
    public string? KuaforNotu { get; set; }
}

/// <summary>
/// Randevu durumu değiştirme DTO'su
/// </summary>
public class RandevuDurumDto
{
    [Required(ErrorMessage = "Randevu ID gereklidir")]
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Durum gereklidir")]
    public string Durum { get; set; } = string.Empty;

    public string? IptalNedeni { get; set; }
    public string? Notlar { get; set; }
}

/// <summary>
/// Randevu slot DTO'su
/// </summary>
public class RandevuSlotDto : BaseDto
{
    public int SlotId { get; set; }
    public int? IsletmeId { get; set; }
    public int? KuaforId { get; set; }
    public DateTime SlotTarihi { get; set; }
    public TimeSpan SlotSaati { get; set; }
    public int? SlotSuresi { get; set; }
    public bool? Musait { get; set; }
    public string? OzelDurum { get; set; }

    // Navigation Properties
    public string? IsletmeAdi { get; set; }
    public string? KuaforAdi { get; set; }
}

/// <summary>
/// Randevu slot oluşturma DTO'su
/// </summary>
public class RandevuSlotCreateDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    [Required(ErrorMessage = "Kuaför ID gereklidir")]
    public int KuaforId { get; set; }

    [Required(ErrorMessage = "Slot tarihi gereklidir")]
    public DateTime SlotTarihi { get; set; }

    [Required(ErrorMessage = "Slot saati gereklidir")]
    public TimeSpan SlotSaati { get; set; }

    [Range(15, 480, ErrorMessage = "Slot süresi 15-480 dakika arasında olmalıdır")]
    public int SlotSuresi { get; set; } = 60;

    public string? OzelDurum { get; set; }
}

/// <summary>
/// Kuaför çalışma saati DTO'su
/// </summary>
public class KuaforCalismaSaatiDto : BaseDto
{
    public int Id { get; set; }
    public int? KuaforId { get; set; }
    public byte? Gun { get; set; } // 0: Pazar, 1: Pazartesi ... 6: Cumartesi
    public TimeSpan? BaslangicSaati { get; set; }
    public TimeSpan? BitisSaati { get; set; }
    public TimeSpan? MolaBasi { get; set; }
    public TimeSpan? MolaSonu { get; set; }

    // Navigation Properties
    public string? KuaforAdi { get; set; }
    public string? GunAdi { get; set; }
}

/// <summary>
/// Kuaför çalışma saati oluşturma/güncelleme DTO'su
/// </summary>
public class KuaforCalismaSaatiCreateDto
{
    [Required(ErrorMessage = "Kuaför ID gereklidir")]
    public int KuaforId { get; set; }

    [Required(ErrorMessage = "Gün gereklidir")]
    [Range(0, 6, ErrorMessage = "Gün 0-6 arasında olmalıdır")]
    public byte Gun { get; set; }

    [Required(ErrorMessage = "Başlangıç saati gereklidir")]
    public TimeSpan BaslangicSaati { get; set; }

    [Required(ErrorMessage = "Bitiş saati gereklidir")]
    public TimeSpan BitisSaati { get; set; }

    public TimeSpan? MolaBasi { get; set; }
    public TimeSpan? MolaSonu { get; set; }
}

/// <summary>
/// Randevu arama DTO'su
/// </summary>
public class RandevuSearchDto : PagedRequest
{
    public int? IsletmeId { get; set; }
    public int? MusteriId { get; set; }
    public int? KuaforId { get; set; }
    public int? HizmetId { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public string? Durum { get; set; }
    public string? OdemeDurumu { get; set; }
    public bool? OnlineRandevuMu { get; set; }
}

/// <summary>
/// Randevu takvim DTO'su
/// </summary>
public class RandevuTakvimDto
{
    public DateTime Tarih { get; set; }
    public List<RandevuDto> Randevular { get; set; } = new();
    public List<RandevuSlotDto> MusaitSlotlar { get; set; } = new();
    public int ToplamRandevu { get; set; }
    public int MusaitSlotSayisi { get; set; }
}

/// <summary>
/// Randevu istatistik DTO'su
/// </summary>
public class RandevuIstatistikDto
{
    public int ToplamRandevu { get; set; }
    public int BekleyenRandevu { get; set; }
    public int OnaylananRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public int IptalEdilenRandevu { get; set; }
    public int GelmeyanRandevu { get; set; }
    public decimal ToplamGelir { get; set; }
    public decimal OrtalamaTutar { get; set; }
    public double DolulukOrani { get; set; }
}

/// <summary>
/// Müsait slot arama DTO'su
/// </summary>
public class MusaitSlotSearchDto
{
    [Required(ErrorMessage = "İşletme ID gereklidir")]
    public int IsletmeId { get; set; }

    public int? KuaforId { get; set; }

    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Başlangıç tarihi gereklidir")]
    public DateTime BaslangicTarihi { get; set; }

    [Required(ErrorMessage = "Bitiş tarihi gereklidir")]
    public DateTime BitisTarihi { get; set; }

    public int? MinSure { get; set; } = 60; // Dakika
}

/// <summary>
/// Müsait slot sonuç DTO'su
/// </summary>
public class MusaitSlotDto
{
    public DateTime Tarih { get; set; }
    public TimeSpan Saat { get; set; }
    public int KuaforId { get; set; }
    public string KuaforAdi { get; set; } = string.Empty;
    public int Sure { get; set; } // Dakika
    public bool Musait { get; set; }
}
