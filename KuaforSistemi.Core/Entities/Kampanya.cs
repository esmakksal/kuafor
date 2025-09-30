using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Kampanya ve indirimler
/// </summary>
public class Kampanya : AuditableEntity
{
    [Required]
    [StringLength(100)]
    public string KampanyaAdi { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string? KampanyaKodu { get; set; } // İndirim kodu
    
    [StringLength(20)]
    public string? KampanyaTipi { get; set; } // Yuzde, Sabit, UcretsizKargo, HediyeUrun
    
    [StringLength(500)]
    public string? Aciklama { get; set; }
    
    // İndirim bilgileri
    [Column(TypeName = "decimal(5,2)")]
    public decimal? IndirimOrani { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? IndirimTutari { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? MaksimumIndirim { get; set; }
    
    // Koşullar
    [Column(TypeName = "decimal(10,2)")]
    public decimal? MinimumTutar { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? MaksimumTutar { get; set; }
    
    public int? MinimumUrunSayisi { get; set; }
    
    // Geçerlilik
    public DateTime? BaslangicTarihi { get; set; }
    
    public DateTime? BitisTarihi { get; set; }
    
    public int KullaniciBasinaLimit { get; set; } = 1;
    
    public int? ToplamKullanımLimit { get; set; }
    
    public int MevcutKullanim { get; set; } = 0;
    
    // Hedefleme
    public bool YeniMusteriMi { get; set; } = false;
    
    public bool VipMusteriMi { get; set; } = false;
    
    [StringLength(200)]
    public string? BelirliKategoriler { get; set; } // Kategori ID'leri JSON
    
    [StringLength(500)]
    public string? BelirliUrunler { get; set; } // Ürün ID'leri JSON
    
    // Görünüm
    [StringLength(300)]
    public string? BannerResmi { get; set; }
    
    public bool AnasayfadaGoster { get; set; } = false;
    
    public bool PopupGoster { get; set; } = false;
    
    // Navigation Properties
    public virtual ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();
}
