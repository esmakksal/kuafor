using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Ürün kategorileri
/// </summary>
public class Kategori : AuditableEntity
{
    [Required]
    [StringLength(100)]
    public string KategoriAdi { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? KategoriSlug { get; set; }
    
    [StringLength(300)]
    public string? Aciklama { get; set; }
    
    public int? UstKategoriId { get; set; }
    
    [StringLength(300)]
    public string? ResimUrl { get; set; }
    
    [StringLength(50)]
    public string? IconClass { get; set; }
    
    public int SiraNo { get; set; } = 0;
    
    public bool AnasayfadaGoster { get; set; } = false;
    
    public bool PopulerMi { get; set; } = false;
    
    [StringLength(100)]
    public string? MetaTitle { get; set; }
    
    [StringLength(200)]
    public string? MetaDescription { get; set; }
    
    // Navigation Properties
    [ForeignKey("UstKategoriId")]
    public virtual Kategori? UstKategori { get; set; }
    
    public virtual ICollection<Kategori> AltKategoriler { get; set; } = new List<Kategori>();
    public virtual ICollection<Urun> Urunler { get; set; } = new List<Urun>();
}
