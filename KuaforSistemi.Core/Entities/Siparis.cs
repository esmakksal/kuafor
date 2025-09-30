using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Sipariş bilgileri
/// </summary>
public class Siparis : AuditableEntity
{
    [Required]
    [StringLength(20)]
    public string SiparisNo { get; set; } = string.Empty; // SIP2025001 formatında
    
    [Required]
    public int MusteriId { get; set; }
    
    public DateTime SiparisTarihi { get; set; } = DateTime.Now;
    
    [StringLength(20)]
    public string Durum { get; set; } = "Hazirlaniyor"; // Hazirlaniyor, Onaylandi, Kargoya Verildi, Yolda, Teslim Edildi, Iptal, Iade
    
    [StringLength(200)]
    public string? DurumAciklama { get; set; }
    
    // Tutar bilgileri
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal AraToplam { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal KargoUcreti { get; set; } = 0;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal IndirimTutari { get; set; } = 0;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal KampanyaIndirimi { get; set; } = 0;
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal ToplamTutar { get; set; }
    
    // Teslimat bilgileri
    [StringLength(100)]
    public string? TeslimatAdi { get; set; }
    
    [StringLength(15)]
    public string? TeslimatTelefon { get; set; }
    
    [StringLength(400)]
    public string? TeslimatAdres { get; set; }
    
    [StringLength(50)]
    public string? TeslimatSehir { get; set; }
    
    [StringLength(50)]
    public string? TeslimatIlce { get; set; }
    
    [StringLength(10)]
    public string? TeslimatPostakodu { get; set; }
    
    // Fatura bilgileri
    [StringLength(100)]
    public string? FaturaAdi { get; set; }
    
    [StringLength(15)]
    public string? FaturaTelefon { get; set; }
    
    [StringLength(400)]
    public string? FaturaAdres { get; set; }
    
    [StringLength(50)]
    public string? FaturaSehir { get; set; }
    
    [StringLength(50)]
    public string? FaturaIlce { get; set; }
    
    [StringLength(10)]
    public string? FaturaPostakodu { get; set; }
    
    [StringLength(100)]
    public string? VergiDairesi { get; set; }
    
    [StringLength(20)]
    public string? VergiNo { get; set; }
    
    // Ödeme bilgileri
    [StringLength(20)]
    public string? OdemeYontemi { get; set; } // Kredi Kartı, Havale, Kapıda Ödeme
    
    [StringLength(20)]
    public string OdemeDurumu { get; set; } = "Beklemede"; // Beklemede, Odendi, Basarisiz, Iade
    
    // Kargo bilgileri
    [StringLength(50)]
    public string? KargoFirmasi { get; set; }
    
    [StringLength(50)]
    public string? TakipNo { get; set; }
    
    public DateTime? TahminiTeslimat { get; set; }
    
    public DateTime? TeslimTarihi { get; set; }
    
    [StringLength(100)]
    public string? TeslimAlan { get; set; }
    
    // Notlar
    [StringLength(300)]
    public string? MusteriNotu { get; set; }
    
    [StringLength(300)]
    public string? AdminNotu { get; set; }
    
    // Kampanya
    [StringLength(20)]
    public string? KampanyaKodu { get; set; }
    
    public int? KampanyaId { get; set; }
    
    public int? GuncelleyenKullaniciId { get; set; }
    
    // Navigation Properties
    [ForeignKey("MusteriId")]
    public virtual Musteri Musteri { get; set; } = null!;
    
    [ForeignKey("KampanyaId")]
    public virtual Kampanya? Kampanya { get; set; }
    
    [ForeignKey("GuncelleyenKullaniciId")]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }
    
    public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; } = new List<SiparisDetay>();
    public virtual ICollection<OdemeIslem> OdemeIslemleri { get; set; } = new List<OdemeIslem>();
}
