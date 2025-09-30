using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Ürün bilgileri
/// </summary>
public class Urun : AuditableEntity
{
    [Required]
    public int KategoriId { get; set; }
    
    public int? MarkaId { get; set; }
    
    [Required]
    [StringLength(150)]
    public string UrunAdi { get; set; } = string.Empty;
    
    [StringLength(150)]
    public string? UrunSlug { get; set; }
    
    [StringLength(300)]
    public string? KisaAciklama { get; set; }
    
    [StringLength(2000)]
    public string? DetayliAciklama { get; set; }
    
    [StringLength(1000)]
    public string? Ozellikler { get; set; } // JSON format
    
    [StringLength(500)]
    public string? KullanimAlanlari { get; set; }
    
    [StringLength(500)]
    public string? Icerik { get; set; }
    
    [StringLength(1000)]
    public string? KullanimTalimati { get; set; }
    
    // Fiyat bilgileri
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal SatisFiyati { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? AlisFiyati { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? IndirimFiyat { get; set; }
    
    public DateTime? IndirimBaslangic { get; set; }
    
    public DateTime? IndirimBitis { get; set; }
    
    // Ürün detayları
    [StringLength(50)]
    public string? Barkod { get; set; }
    
    [StringLength(50)]
    public string? UrunKodu { get; set; }
    
    [Column(TypeName = "decimal(8,2)")]
    public decimal? Agirlik { get; set; } // Gram
    
    [Column(TypeName = "decimal(8,2)")]
    public decimal? Hacim { get; set; } // ml/cc
    
    [StringLength(50)]
    public string? Renk { get; set; }
    
    [StringLength(50)]
    public string? Aroma { get; set; }
    
    // Stok bilgileri
    public int MinimumStok { get; set; } = 5;
    
    public int KritikStok { get; set; } = 2;
    
    // Görsel ve medya
    [StringLength(300)]
    public string? AnaResimUrl { get; set; }
    
    [StringLength(1000)]
    public string? GaleriResimleri { get; set; } // JSON array
    
    [StringLength(300)]
    public string? VideoUrl { get; set; }
    
    // SEO ve pazarlama
    [StringLength(100)]
    public string? MetaTitle { get; set; }
    
    [StringLength(200)]
    public string? MetaDescription { get; set; }
    
    [StringLength(300)]
    public string? Etiketler { get; set; } // Virgülle ayrılmış
    
    public bool PopulerMi { get; set; } = false;
    
    public bool YeniMi { get; set; } = false;
    
    public bool IndirimliMi { get; set; } = false;
    
    public bool UcretsizKargoMu { get; set; } = false;
    
    // Değerlendirme
    [Column(TypeName = "decimal(3,2)")]
    public decimal OrtalamaPuan { get; set; } = 0;
    
    public int YorumSayisi { get; set; } = 0;
    
    public int SatisSayisi { get; set; } = 0;
    
    public int GoruntulenmeSayisi { get; set; } = 0;
    
    [StringLength(20)]
    public string OnayDurumu { get; set; } = "Onaylandi"; // Beklemede, Onaylandi, Reddedildi
    
    // Navigation Properties
    [ForeignKey("KategoriId")]
    public virtual Kategori Kategori { get; set; } = null!;
    
    [ForeignKey("MarkaId")]
    public virtual Marka? Marka { get; set; }
    
    public virtual ICollection<UrunVaryant> Varyantlar { get; set; } = new List<UrunVaryant>();
    public virtual ICollection<Stok> Stoklar { get; set; } = new List<Stok>();
    public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; } = new List<SiparisDetay>();
    public virtual ICollection<MusteriSepet> MusteriSepetleri { get; set; } = new List<MusteriSepet>();
    public virtual ICollection<MusteriFavori> MusteriFavorileri { get; set; } = new List<MusteriFavori>();
    public virtual ICollection<UrunYorum> Yorumlar { get; set; } = new List<UrunYorum>();
}
