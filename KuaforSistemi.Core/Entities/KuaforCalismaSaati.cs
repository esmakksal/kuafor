using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KuaforSistemi.Core.Entities;

/// <summary>
/// Kuaför çalışma saatleri
/// </summary>
public class KuaforCalismaSaati : BaseEntity
{
    [Required]
    public int KuaforId { get; set; }
    
    [Required]
    public byte Gun { get; set; } // 1:Pazartesi, 2:Salı, ..., 7:Pazar
    
    public TimeSpan? BaslangicSaati { get; set; }
    
    public TimeSpan? BitisSaati { get; set; }
    
    public TimeSpan? MolaBasi { get; set; }
    
    public TimeSpan? MolaSonu { get; set; }
    
    // Navigation Properties
    [ForeignKey("KuaforId")]
    public virtual Kullanici Kuafor { get; set; } = null!;
}
