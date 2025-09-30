namespace KuaforSistemi.Core.DTOs;

// Simple DTO aliases for Web project compatibility
public class UserDto : UserInfoDto { }

public class SalonDto : IsletmeDto 
{ 
    public int YorumSayisi { get; set; }
    public string? ResimUrl { get; set; }
    public string? Ad { get; set; }
    public decimal? Puan { get; set; }
    public string? AcilisSaati { get; set; }
    public string? KapanisSaati { get; set; }
}

public class KuaforDto : UserInfoDto 
{
    public string? ProfilFotoUrl { get; set; }
    public string? AdSoyad { get; set; }
    public string? Uzmanlik { get; set; }
    public decimal? Puan { get; set; }
    public int? Deneyim { get; set; }
}



public class SepetItemDto : MusteriSepetiDto 
{ 
    public string? UrunResimUrl { get; set; }
}

public class SepetEkleDto : SepeteEkleDto { }

public class OdemeDto : OdemeIslemDto 
{
    public new string OdemeYontemi { get; set; } = "KrediKarti";
    public TeslimatAdresiDto TeslimatAdresi { get; set; } = new();
    public KartBilgileriDto KartBilgileri { get; set; } = new();
    public string? SiparisNotu { get; set; }
    public bool SozlesmeleriKabulEdiyorum { get; set; }
}

public class TeslimatAdresiDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
}

public class KartBilgileriDto
{
    public string KartSahibi { get; set; } = string.Empty;
    public string KartNumarasi { get; set; } = string.Empty;
    public string CVV { get; set; } = string.Empty;
    public string SonKullanmaAy { get; set; } = string.Empty;
    public string SonKullanmaYil { get; set; } = string.Empty;
}