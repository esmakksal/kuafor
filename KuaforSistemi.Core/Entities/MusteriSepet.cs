using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Müşteri sepeti
/// </summary>
public class MusteriSepet : BaseEntity
{
    [Required]
    public int MusteriId { get; set; }
    
    [Required]
    public int UrunId { get; set; }
    
    public int? VaryantId { get; set; }
    
    [Required]
    public int Miktar { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? BirimFiyat { get; set; } // Sepete eklendiği andaki fiyat
    
    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;
    
    [StringLength(100)]
    public string? SessionId { get; set; } // Oturum bazlı sepet için
    
    // Navigation Properties
    [ForeignKey("MusteriId")]
    public virtual Musteri Musteri { get; set; } = null!;
    
    [ForeignKey("UrunId")]
    public virtual Urun Urun { get; set; } = null!;
    
    [ForeignKey("VaryantId")]
    public virtual UrunVaryant? Varyant { get; set; }
}
