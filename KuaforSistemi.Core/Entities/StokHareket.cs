using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Stok hareketleri
/// </summary>
public class StokHareket : BaseEntity
{
    [Required]
    public int StokId { get; set; }
    
    [Required]
    [StringLength(20)]
    public string HareketTipi { get; set; } = string.Empty; // Giris, Cikis, Satis, Iade, Sayim, Fire
    
    [Required]
    public int Miktar { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? BirimMaliyet { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? ToplamMaliyet { get; set; }
    
    [StringLength(300)]
    public string? Aciklama { get; set; }
    
    [StringLength(50)]
    public string? ReferansNo { get; set; } // Fatura no, sipariş no vs.
    
    public int? TedarikciId { get; set; } // Gelecekte tedarikci tablosu eklenebilir
    
    public int? KullaniciId { get; set; }
    
    public DateTime Tarih { get; set; } = DateTime.Now;
    
    [StringLength(20)]
    public string OnayDurumu { get; set; } = "Onaylandi"; // Beklemede, Onaylandi, Reddedildi
    
    // Navigation Properties
    [ForeignKey("StokId")]
    public virtual Stok Stok { get; set; } = null!;
    
    [ForeignKey("KullaniciId")]
    public virtual Kullanici? Kullanici { get; set; }
}
