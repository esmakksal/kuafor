using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Müşteri favorileri
/// </summary>
public class MusteriFavori : BaseEntity
{
    [Required]
    public int MusteriId { get; set; }
    
    [Required]
    public int UrunId { get; set; }
    
    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;
    
    // Navigation Properties
    [ForeignKey("MusteriId")]
    public virtual Musteri Musteri { get; set; } = null!;
    
    [ForeignKey("UrunId")]
    public virtual Urun Urun { get; set; } = null!;
}
