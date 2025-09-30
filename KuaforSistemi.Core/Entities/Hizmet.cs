using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Kuaför hizmetleri
/// </summary>
public class Hizmet : AuditableEntity
{
    [Required]
    public int IsletmeId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string HizmetAdi { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string? Kategori { get; set; } // Saç, Cilt, Tırnak, Makyaj, Erkek
    
    [StringLength(300)]
    public string? Aciklama { get; set; }
    
    [StringLength(1000)]
    public string? DetayliAciklama { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Fiyat { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? IndirimFiyat { get; set; }
    
    [Required]
    public int Sure { get; set; } // Dakika cinsinden
    
    public int HazirlikSuresi { get; set; } = 0;
    
    [StringLength(300)]
    public string? ResimUrl { get; set; }
    
    public bool PopulerMi { get; set; } = false;
    
    public bool YeniMi { get; set; } = false;
    
    public bool OnlineRezervasyonAktif { get; set; } = true;
    
    public int? MinYas { get; set; }
    
    public int? MaxYas { get; set; }
    
    [StringLength(10)]
    public string? Cinsiyet { get; set; } // Kadın, Erkek, Unisex
    
    public int SiraNo { get; set; } = 0;
    
    // Navigation Properties
    [ForeignKey("IsletmeId")]
    public virtual Isletme Isletme { get; set; } = null!;
    
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public virtual ICollection<RandevuEkHizmet> RandevuEkHizmetleri { get; set; } = new List<RandevuEkHizmet>();
    public virtual ICollection<HizmetDegerlendirme> Degerlendirmeler { get; set; } = new List<HizmetDegerlendirme>();
}
