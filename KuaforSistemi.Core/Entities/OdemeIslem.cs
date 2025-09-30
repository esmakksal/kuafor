using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Ödeme işlemleri
/// </summary>
public class OdemeIslem : BaseEntity
{
    public int? SiparisId { get; set; }
    
    public int? RandevuId { get; set; }
    
    [StringLength(20)]
    public string? IslemTipi { get; set; } // Siparis, Randevu, Iade
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal OdemeTutari { get; set; }
    
    [Required]
    [StringLength(20)]
    public string OdemeYontemi { get; set; } = string.Empty; // Kredi Kartı, Nakit, Havale, Online
    
    public DateTime OdemeTarihi { get; set; } = DateTime.Now;
    
    // Kredi kartı bilgileri (güvenli)
    [StringLength(4)]
    public string? KartSonDortHane { get; set; }
    
    [StringLength(20)]
    public string? KartTipi { get; set; } // Visa, MasterCard
    
    public int TaksitSayisi { get; set; } = 1;
    
    // İşlem bilgileri
    [StringLength(50)]
    public string? IslemNo { get; set; }
    
    [StringLength(20)]
    public string? OnayKodu { get; set; }
    
    [StringLength(50)]
    public string? ReferansNo { get; set; }
    
    [StringLength(50)]
    public string? BankaReferansNo { get; set; }
    
    // Durum
    [StringLength(20)]
    public string Durum { get; set; } = "Basarili"; // Basarili, Basarisiz, Beklemede, Iptal, Iade
    
    [StringLength(200)]
    public string? HataMesaji { get; set; }
    
    // Komisyon bilgileri
    [Column(TypeName = "decimal(5,2)")]
    public decimal? KomisyonOrani { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? KomisyonTutari { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? NetTutar { get; set; }
    
    public int? IslemciKullaniciId { get; set; }
    
    // Navigation Properties
    [ForeignKey("SiparisId")]
    public virtual Siparis? Siparis { get; set; }
    
    [ForeignKey("RandevuId")]
    public virtual Randevu? Randevu { get; set; }
    
    [ForeignKey("IslemciKullaniciId")]
    public virtual Kullanici? IslemciKullanici { get; set; }
}
