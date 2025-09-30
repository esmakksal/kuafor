using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Ürün markaları
/// </summary>
public class Marka : AuditableEntity
{
    [Required]
    [StringLength(100)]
    public string MarkaAdi { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? MarkaSlug { get; set; }
    
    [StringLength(300)]
    public string? Aciklama { get; set; }
    
    [StringLength(300)]
    public string? LogoUrl { get; set; }
    
    [StringLength(200)]
    public string? Website { get; set; }
    
    [StringLength(50)]
    public string? Ulke { get; set; }
    
    public bool PopulerMi { get; set; } = false;
    
    public int SiraNo { get; set; } = 0;
    
    // Navigation Properties
    public virtual ICollection<Urun> Urunler { get; set; } = new List<Urun>();
}
