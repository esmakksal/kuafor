using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Randevu zaman slotları
/// </summary>
public class RandevuSlot : BaseEntity
{
    [Required]
    public int IsletmeId { get; set; }
    
    [Required]
    public int KuaforId { get; set; }
    
    [Required]
    public DateTime SlotTarihi { get; set; }
    
    [Required]
    public TimeSpan SlotSaati { get; set; }
    
    public int SlotSuresi { get; set; } = 30; // Dakika
    
    public bool Musait { get; set; } = true;
    
    [StringLength(100)]
    public string? OzelDurum { get; set; } // Tatil, Hasta, Egitim
    
    // Navigation Properties
    [ForeignKey("IsletmeId")]
    public virtual Isletme Isletme { get; set; } = null!;
    
    [ForeignKey("KuaforId")]
    public virtual Kullanici Kuafor { get; set; } = null!;
}
