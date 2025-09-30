using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Sistem kullanıcıları (Admin, Kuaför, Çalışan)
/// </summary>
public class Kullanici : AuditableEntity
{
    public int? IsletmeId { get; set; }
    
    [Required]
    [StringLength(50)]
    public string KullaniciAdi { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(255)]
    public string Sifre { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? SifreSalt { get; set; }
    
    [Required]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;
    
    [StringLength(15)]
    public string? Telefon { get; set; }
    
    public DateTime? DogumTarihi { get; set; }
    
    [StringLength(10)]
    public string? Cinsiyet { get; set; }
    
    [StringLength(300)]
    public string? ProfilFotoUrl { get; set; }
    
    [StringLength(20)]
    public string Rol { get; set; } = "Calisan"; // SistemAdmin, IsletmeAdmin, Kuafor, Calisan
    
    [StringLength(200)]
    public string? Uzmanlik { get; set; }
    
    public int? Deneyim { get; set; }
    
    public DateTime? SonGirisTarihi { get; set; }
    
    [StringLength(100)]
    public string? SifreResetToken { get; set; }
    
    public DateTime? SifreResetSuresi { get; set; }
    
    [StringLength(100)]
    public string? EmailOnayToken { get; set; }
    
    public bool EmailOnaylandi { get; set; } = false;
    
    public bool IkiFaktorAktif { get; set; } = false;
    
    // Navigation Properties
    [ForeignKey("IsletmeId")]
    public virtual Isletme? Isletme { get; set; }
    
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public virtual ICollection<KuaforCalismaSaati> CalismaSaatleri { get; set; } = new List<KuaforCalismaSaati>();
    public virtual ICollection<RandevuSlot> RandevuSlotlari { get; set; } = new List<RandevuSlot>();
    public virtual ICollection<StokHareket> StokHareketleri { get; set; } = new List<StokHareket>();
    public virtual ICollection<HizmetDegerlendirme> HizmetDegerlendirmeleri { get; set; } = new List<HizmetDegerlendirme>();
}
