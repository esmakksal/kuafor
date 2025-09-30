using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Müşteri bilgileri
/// </summary>
public class Musteri : AuditableEntity
{
    public int? IsletmeId { get; set; }
    
    [Required]
    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(255)]
    public string? Sifre { get; set; }
    
    [StringLength(100)]
    public string? SifreSalt { get; set; }
    
    [Required]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;
    
    [Required]
    [StringLength(15)]
    public string Telefon { get; set; } = string.Empty;
    
    public DateTime? DogumTarihi { get; set; }
    
    [StringLength(10)]
    public string? Cinsiyet { get; set; }
    
    [StringLength(300)]
    public string? ProfilFotoUrl { get; set; }
    
    // Adres bilgileri
    [StringLength(300)]
    public string? Adres { get; set; }
    
    [StringLength(50)]
    public string? Sehir { get; set; }
    
    [StringLength(50)]
    public string? Ilce { get; set; }
    
    [StringLength(10)]
    public string? PostaKodu { get; set; }
    
    // Tercihler
    [StringLength(50)]
    public string? SacTipi { get; set; }
    
    [StringLength(50)]
    public string? CiltTipi { get; set; }
    
    [StringLength(200)]
    public string? Alerjiler { get; set; }
    
    [StringLength(500)]
    public string? Notlar { get; set; }
    
    // Pazarlama
    public bool EmailBildirimi { get; set; } = true;
    
    public bool SmsBildirimi { get; set; } = true;
    
    public bool PazarlamaOnay { get; set; } = false;
    
    // Müşteri segmentasyonu
    [StringLength(20)]
    public string MusteriTipi { get; set; } = "Standart"; // VIP, Standart, Yeni
    
    [Column(TypeName = "decimal(12,2)")]
    public decimal ToplamHarcama { get; set; } = 0;
    
    public DateTime? SonRandevuTarihi { get; set; }
    
    public int RandevuSayisi { get; set; } = 0;
    
    // Sistem
    public DateTime? SonGirisTarihi { get; set; }
    
    [StringLength(100)]
    public string? SifreResetToken { get; set; }
    
    public DateTime? SifreResetSuresi { get; set; }
    
    [StringLength(100)]
    public string? EmailOnayToken { get; set; }
    
    public bool EmailOnaylandi { get; set; } = false;
    
    // Navigation Properties
    [ForeignKey("IsletmeId")]
    public virtual Isletme? Isletme { get; set; }
    
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public virtual ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();
    public virtual ICollection<MusteriSepet> Sepetler { get; set; } = new List<MusteriSepet>();
    public virtual ICollection<MusteriFavori> Favoriler { get; set; } = new List<MusteriFavori>();
    public virtual ICollection<UrunYorum> UrunYorumlari { get; set; } = new List<UrunYorum>();
    public virtual ICollection<HizmetDegerlendirme> HizmetDegerlendirmeleri { get; set; } = new List<HizmetDegerlendirme>();
}
