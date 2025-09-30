using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// İşletme bilgileri
/// </summary>
public class Isletme : AuditableEntity
{
    [Required]
    [StringLength(100)]
    public string IsletmeAdi { get; set; } = string.Empty;
    
    [StringLength(15)]
    public string? Telefon { get; set; }
    
    [StringLength(100)]
    [EmailAddress]
    public string? Email { get; set; }
    
    [StringLength(200)]
    public string? Website { get; set; }
    
    [StringLength(300)]
    public string? Adres { get; set; }
    
    [StringLength(50)]
    public string? Sehir { get; set; }
    
    [StringLength(50)]
    public string? Ilce { get; set; }
    
    [StringLength(10)]
    public string? PostaKodu { get; set; }
    
    public decimal? Enlem { get; set; }
    
    public decimal? Boylam { get; set; }
    
    public TimeSpan? AcilisSaati { get; set; }
    
    public TimeSpan? KapanisSaati { get; set; }
    
    public TimeSpan? HaftaSonuAcilis { get; set; }
    
    public TimeSpan? HaftaSonuKapanis { get; set; }
    
    [StringLength(300)]
    public string? LogoUrl { get; set; }
    
    [StringLength(500)]
    public string? Aciklama { get; set; }
    
    [StringLength(100)]
    public string? SosyalMedyaInstagram { get; set; }
    
    [StringLength(100)]
    public string? SosyalMedyaFacebook { get; set; }
    
    [StringLength(20)]
    public string? VergiNo { get; set; }
    
    [StringLength(20)]
    public string OnayDurumu { get; set; } = "Beklemede"; // Beklemede, Onaylandi, Reddedildi
    
    // Navigation Properties
    public virtual ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
    public virtual ICollection<Musteri> Musteriler { get; set; } = new List<Musteri>();
    public virtual ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public virtual ICollection<Stok> Stoklar { get; set; } = new List<Stok>();
}
