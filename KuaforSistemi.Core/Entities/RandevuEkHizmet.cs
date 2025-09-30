using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Randevu ek hizmetleri
/// </summary>
public class RandevuEkHizmet : BaseEntity
{
    [Required]
    public int RandevuId { get; set; }
    
    [Required]
    public int HizmetId { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? Fiyat { get; set; }
    
    [StringLength(200)]
    public string? Notlar { get; set; }
    
    // Navigation Properties
    [ForeignKey("RandevuId")]
    public virtual Randevu Randevu { get; set; } = null!;
    
    [ForeignKey("HizmetId")]
    public virtual Hizmet Hizmet { get; set; } = null!;
}
