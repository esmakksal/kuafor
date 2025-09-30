namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Temel DTO sınıfı
/// </summary>
public abstract class BaseDto
{
    public int Id { get; set; }
    public DateTime KayitTarihi { get; set; }
    public DateTime? SonGuncelleme { get; set; }
    public bool Aktif { get; set; }
}

