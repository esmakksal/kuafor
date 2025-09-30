using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Tüm entity'ler için temel sınıf
/// </summary>
public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    
    public DateTime? SonGuncelleme { get; set; }
    
    public bool Aktif { get; set; } = true;
}

/// <summary>
/// Audit özellikli entity'ler için temel sınıf
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public int? OlusturanKullaniciId { get; set; }
    
    public int? GuncelleyenKullaniciId { get; set; }
    
    public DateTime? SilinmeTarihi { get; set; }
    
    public int? SilenKullaniciId { get; set; }
    
    public bool SilindiMi { get; set; } = false;
}
