using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Stok bilgileri
/// </summary>
public class Stok : BaseEntity
{
    [Required]
    public int IsletmeId { get; set; }
    
    [Required]
    public int UrunId { get; set; }
    
    public int? VaryantId { get; set; }
    
    public int MevcutStok { get; set; } = 0;
    
    public int RezerveStok { get; set; } = 0; // Sipariş bekleyen
    
    // Hesaplanmış alan - EF Core'da computed column olarak tanımlanacak
    public int SatilabirStok { get; set; }
    
    public DateTime? SonGirisTarihi { get; set; }
    
    public DateTime? SonCikisTarihi { get; set; }
    
    public DateTime? SonSayimTarihi { get; set; }
    
    // Navigation Properties
    [ForeignKey("IsletmeId")]
    public virtual Isletme Isletme { get; set; } = null!;
    
    [ForeignKey("UrunId")]
    public virtual Urun Urun { get; set; } = null!;
    
    [ForeignKey("VaryantId")]
    public virtual UrunVaryant? Varyant { get; set; }
    
    public virtual ICollection<StokHareket> StokHareketleri { get; set; } = new List<StokHareket>();
}
