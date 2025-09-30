using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Randevu kayıtları
/// </summary>
public class Randevu : AuditableEntity
{
    [Required]
    public int IsletmeId { get; set; }
    
    [Required]
    public int MusteriId { get; set; }
    
    [Required]
    public int KuaforId { get; set; }
    
    [Required]
    public int HizmetId { get; set; }
    
    [Required]
    public DateTime RandevuTarihi { get; set; }
    
    [Required]
    public TimeSpan RandevuSaati { get; set; }
    
    public TimeSpan? BitisSaati { get; set; }
    
    [StringLength(20)]
    public string Durum { get; set; } = "Beklemede"; // Beklemede, Onaylandi, Basladi, Tamamlandi, Iptal, Gelmedi
    
    [StringLength(200)]
    public string? IptalNedeni { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? Fiyat { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal IndirimTutari { get; set; } = 0;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? ToplamTutar { get; set; }
    
    [StringLength(20)]
    public string OdemeDurumu { get; set; } = "Beklemede"; // Beklemede, Odendi, KismiOdendi
    
    [StringLength(20)]
    public string? OdemeYontemi { get; set; } // Nakit, Kart, Online
    
    [StringLength(500)]
    public string? Notlar { get; set; }
    
    [StringLength(300)]
    public string? MusteriNotu { get; set; }
    
    [StringLength(300)]
    public string? KuaforNotu { get; set; }
    
    // Hatırlatma sistemi
    public bool SmsGonderildi { get; set; } = false;
    
    public bool EmailGonderildi { get; set; } = false;
    
    public DateTime? HatirlatmaTarihi { get; set; }
    
    // Online randevu
    public bool OnlineRandevuMu { get; set; } = false;
    
    [StringLength(10)]
    public string? OnayKodu { get; set; }
    
    public int? KaydedenKullaniciId { get; set; }
    
    // Navigation Properties
    [ForeignKey("IsletmeId")]
    public virtual Isletme Isletme { get; set; } = null!;
    
    [ForeignKey("MusteriId")]
    public virtual Musteri Musteri { get; set; } = null!;
    
    [ForeignKey("KuaforId")]
    public virtual Kullanici Kuafor { get; set; } = null!;
    
    [ForeignKey("HizmetId")]
    public virtual Hizmet Hizmet { get; set; } = null!;
    
    [ForeignKey("KaydedenKullaniciId")]
    public virtual Kullanici? KaydedenKullanici { get; set; }
    
    public virtual ICollection<RandevuEkHizmet> EkHizmetler { get; set; } = new List<RandevuEkHizmet>();
    public virtual ICollection<OdemeIslem> OdemeIslemleri { get; set; } = new List<OdemeIslem>();
    public virtual ICollection<HizmetDegerlendirme> Degerlendirmeler { get; set; } = new List<HizmetDegerlendirme>();
}
