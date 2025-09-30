using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Ürün yorumları ve değerlendirmeleri
/// </summary>
public class UrunYorum : AuditableEntity
{
    [Required]
    public int UrunId { get; set; }
    
    [Required]
    public int MusteriId { get; set; }
    
    public int? SiparisId { get; set; } // Satın alma doğrulaması
    
    [Range(1, 5)]
    public int? Puan { get; set; }
    
    [StringLength(100)]
    public string? Baslik { get; set; }
    
    [StringLength(1000)]
    public string? Yorum { get; set; }
    
    public DateTime YorumTarihi { get; set; } = DateTime.Now;
    
    // Detaylı değerlendirme
    [Range(1, 5)]
    public int? KalitePuan { get; set; }
    
    [Range(1, 5)]
    public int? FiyatPuan { get; set; }
    
    [Range(1, 5)]
    public int? KargoPuan { get; set; }
    
    // Faydalılık
    public int FaydaliSayisi { get; set; } = 0;
    
    public int FaydaliOlmayanSayisi { get; set; } = 0;
    
    // Moderasyon
    public bool Onaylandi { get; set; } = false;
    
    public int? OnaylayanKullaniciId { get; set; }
    
    public DateTime? OnayTarihi { get; set; }
    
    [StringLength(200)]
    public string? RedNedeni { get; set; }
    
    // Yanıt
    [StringLength(500)]
    public string? AdminYaniti { get; set; }
    
    public DateTime? YanitTarihi { get; set; }
    
    public int? YanitlayanKullaniciId { get; set; }
    
    // Navigation Properties
    [ForeignKey("UrunId")]
    public virtual Urun Urun { get; set; } = null!;
    
    [ForeignKey("MusteriId")]
    public virtual Musteri Musteri { get; set; } = null!;
    
    [ForeignKey("SiparisId")]
    public virtual Siparis? Siparis { get; set; }
    
    [ForeignKey("OnaylayanKullaniciId")]
    public virtual Kullanici? OnaylayanKullanici { get; set; }
    
    [ForeignKey("YanitlayanKullaniciId")]
    public virtual Kullanici? YanitlayanKullanici { get; set; }
}
