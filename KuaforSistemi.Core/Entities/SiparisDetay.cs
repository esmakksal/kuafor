using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Sipariş detayları
/// </summary>
public class SiparisDetay : BaseEntity
{
    [Required]
    public int SiparisId { get; set; }
    
    [Required]
    public int UrunId { get; set; }
    
    public int? VaryantId { get; set; }
    
    [StringLength(150)]
    public string? UrunAdi { get; set; } // Sipariş anındaki ürün adı
    
    [StringLength(50)]
    public string? UrunKodu { get; set; }
    
    [Required]
    public int Miktar { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal BirimFiyat { get; set; }
    
    [Column(TypeName = "decimal(5,2)")]
    public decimal IndirimOrani { get; set; } = 0;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal IndirimTutari { get; set; } = 0;
    
    // Hesaplanmış alan
    [Column(TypeName = "decimal(10,2)")]
    public decimal ToplamFiyat { get; set; }
    
    // İade bilgileri
    public int IadeMiktari { get; set; } = 0;
    
    [StringLength(200)]
    public string? IadeNedeni { get; set; }
    
    public DateTime? IadeTarihi { get; set; }
    
    // Navigation Properties
    [ForeignKey("SiparisId")]
    public virtual Siparis Siparis { get; set; } = null!;
    
    [ForeignKey("UrunId")]
    public virtual Urun Urun { get; set; } = null!;
    
    [ForeignKey("VaryantId")]
    public virtual UrunVaryant? Varyant { get; set; }
}
