using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Ürün varyantları (renk, boyut, hacim vb.)
/// </summary>
public class UrunVaryant : BaseEntity
{
    [Required]
    public int UrunId { get; set; }
    
    [StringLength(100)]
    public string? VaryantAdi { get; set; } // 50ml, 100ml, Kırmızı, Mavi
    
    [StringLength(50)]
    public string? VaryantTipi { get; set; } // Hacim, Renk, Aroma
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal EkFiyat { get; set; } = 0; // Ana fiyata ek
    
    [StringLength(50)]
    public string? Barkod { get; set; }
    
    [StringLength(50)]
    public string? UrunKodu { get; set; }
    
    [StringLength(300)]
    public string? ResimUrl { get; set; }
    
    public int SiraNo { get; set; } = 0;
    
    // Navigation Properties
    [ForeignKey("UrunId")]
    public virtual Urun Urun { get; set; } = null!;
    
    public virtual ICollection<Stok> Stoklar { get; set; } = new List<Stok>();
    public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; } = new List<SiparisDetay>();
    public virtual ICollection<MusteriSepet> MusteriSepetleri { get; set; } = new List<MusteriSepet>();
}
