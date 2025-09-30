using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Hizmet değerlendirmeleri
/// </summary>
public class HizmetDegerlendirme : BaseEntity
{
    [Required]
    public int RandevuId { get; set; }
    
    [Required]
    public int MusteriId { get; set; }
    
    [Required]
    public int KuaforId { get; set; }
    
    [Required]
    public int HizmetId { get; set; }
    
    // Puanlar
    [Range(1, 5)]
    public int? GenelPuan { get; set; }
    
    [Range(1, 5)]
    public int? HizmetKalitesi { get; set; }
    
    [Range(1, 5)]
    public int? Temizlik { get; set; }
    
    [Range(1, 5)]
    public int? GulerYuz { get; set; }
    
    [Range(1, 5)]
    public int? Zamaninda { get; set; }
    
    // Yorum
    [StringLength(500)]
    public string? Yorum { get; set; }
    
    public bool? TavsiyeEderMi { get; set; }
    
    public bool? TekrarGelirMi { get; set; }
    
    // Sistem
    public DateTime DegerlendirmeTarihi { get; set; } = DateTime.Now;
    
    public bool Onaylandi { get; set; } = true;
    
    // Navigation Properties
    [ForeignKey("RandevuId")]
    public virtual Randevu Randevu { get; set; } = null!;
    
    [ForeignKey("MusteriId")]
    public virtual Musteri Musteri { get; set; } = null!;
    
    [ForeignKey("KuaforId")]
    public virtual Kullanici Kuafor { get; set; } = null!;
    
    [ForeignKey("HizmetId")]
    public virtual Hizmet Hizmet { get; set; } = null!;
}
