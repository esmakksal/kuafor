using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Müşteri DTO'su
/// </summary>
public class MusteriDto : BaseDto
{
    public int MusteriId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public string? Cinsiyet { get; set; }
    public string? Adres { get; set; }
    public string? Sehir { get; set; }
    public string? Ilce { get; set; }
    public string? PostaKodu { get; set; }
    public string? ProfilResmi { get; set; }
    public bool? EmailOnaylandiMi { get; set; }
    public bool? TelefonOnaylandiMi { get; set; }
    public DateTime? SonGirisTarihi { get; set; }
    public int? ToplamSiparisSayisi { get; set; }
    public decimal? ToplamHarcama { get; set; }
    public string? MusteriTipi { get; set; } // Yeni, Normal, VIP, Premium
    public int? SadakatPuani { get; set; }
    public DateTime? UyelikTarihi { get; set; }

    // Hesaplanan Özellikler
    public string AdSoyad => $"{Ad} {Soyad}";
    public int Yas => DogumTarihi.HasValue ? DateTime.Now.Year - DogumTarihi.Value.Year : 0;
    public bool VIPMi => MusteriTipi == "VIP" || MusteriTipi == "Premium";
    public decimal OrtalamaSiparisOrtalaması => ToplamSiparisSayisi > 0 && ToplamHarcama.HasValue 
        ? ToplamHarcama.Value / ToplamSiparisSayisi.Value : 0;
}

/// <summary>
/// Müşteri profil güncelleme DTO'su
/// </summary>
public class MusteriProfilGuncellemeDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir")]
    public string? Ad { get; set; }

    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir")]
    public string? Soyad { get; set; }

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
    public string? Telefon { get; set; }

    public DateTime? DogumTarihi { get; set; }

    public string? Cinsiyet { get; set; } // Kadın, Erkek, Belirtmek İstemiyorum

    [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
    public string? Adres { get; set; }

    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir")]
    public string? Sehir { get; set; }

    [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olabilir")]
    public string? Ilce { get; set; }

    [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir")]
    public string? PostaKodu { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim URL'si giriniz")]
    public string? ProfilResmi { get; set; }
}

/// <summary>
/// Müşteri arama DTO'su
/// </summary>
public class MusteriAramaDto : PagedRequest
{
    public string? Ad { get; set; }
    public string? Soyad { get; set; }
    public string? Email { get; set; }
    public string? Telefon { get; set; }
    public string? Sehir { get; set; }
    public string? MusteriTipi { get; set; }
    public DateTime? UyelikBaslangicTarihi { get; set; }
    public DateTime? UyelikBitisTarihi { get; set; }
    public bool? EmailOnaylandiMi { get; set; }
    public bool? TelefonOnaylandiMi { get; set; }
    public decimal? MinHarcama { get; set; }
    public decimal? MaxHarcama { get; set; }
    public int? MinSiparisSayisi { get; set; }
}

/// <summary>
/// Müşteri istatistik DTO'su
/// </summary>
public class MusteriIstatistikDto
{
    public int ToplamMusteriSayisi { get; set; }
    public int AktifMusteriSayisi { get; set; }
    public int YeniMusteriSayisi { get; set; } // Son 30 gün
    public int VIPMusteriSayisi { get; set; }
    public int EmailOnayliMusteriSayisi { get; set; }
    public int TelefonOnayliMusteriSayisi { get; set; }
    public decimal OrtalamaMusteriYasi { get; set; }
    public decimal OrtalamaMusteriHarcamasi { get; set; }
    public decimal ToplamMusteriHarcamasi { get; set; }
    public List<MusteriSehirIstatistikDto> SehirBazindaDagilim { get; set; } = new();
    public List<MusteriYasGrubuDto> YasGrubuDagilimi { get; set; } = new();
    public List<MusteriDto> EnCokHarcayanMusteriler { get; set; } = new();
}

/// <summary>
/// Müşteri şehir istatistik DTO'su
/// </summary>
public class MusteriSehirIstatistikDto
{
    public string Sehir { get; set; } = string.Empty;
    public int MusteriSayisi { get; set; }
    public decimal ToplamHarcama { get; set; }
    public decimal OrtalamHarcama { get; set; }
}

/// <summary>
/// Müşteri yaş grubu DTO'su
/// </summary>
public class MusteriYasGrubuDto
{
    public string YasGrubu { get; set; } = string.Empty; // 18-25, 26-35, 36-45, 46-55, 55+
    public int MusteriSayisi { get; set; }
    public decimal Yuzde { get; set; }
}

/// <summary>
/// Müşteri aktivite DTO'su
/// </summary>
public class MusteriAktiviteDto : BaseDto
{
    public int AktiviteId { get; set; }
    public int? MusteriId { get; set; }
    public string AktiviteTipi { get; set; } = string.Empty; // Giris, Siparis, Randevu, ProfilGuncelleme
    public string Aciklama { get; set; } = string.Empty;
    public DateTime AktiviteTarihi { get; set; }
    public string? IPAdresi { get; set; }
    public string? Cihaz { get; set; }
    public string? Tarayici { get; set; }

    // Navigation Properties
    public string? MusteriAdi { get; set; }
}

/// <summary>
/// Adres DTO'su (genel kullanım için)
/// </summary>
public class AdresDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string? PostaKodu { get; set; }
}

/// <summary>
/// Müşteri adres DTO'su
/// </summary>
public class MusteriAdresDto : BaseDto
{
    public int AdresId { get; set; }
    public int? MusteriId { get; set; }
    public string AdresBasligi { get; set; } = string.Empty; // Ev, İş, Diğer
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string? Mahalle { get; set; }
    public string? PostaKodu { get; set; }
    public string? AdresTarifi { get; set; }
    public bool VarsayilanMi { get; set; }
}

/// <summary>
/// Müşteri adres oluşturma DTO'su
/// </summary>
public class MusteriAdresOlusturDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Adres başlığı gereklidir")]
    [StringLength(50, ErrorMessage = "Adres başlığı en fazla 50 karakter olabilir")]
    public string AdresBasligi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad soyad gereklidir")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon gereklidir")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
    public string Telefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres gereklidir")]
    [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
    public string Adres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir gereklidir")]
    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir")]
    public string Sehir { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlçe gereklidir")]
    [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olabilir")]
    public string Ilce { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Mahalle en fazla 100 karakter olabilir")]
    public string? Mahalle { get; set; }

    [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir")]
    public string? PostaKodu { get; set; }

    [StringLength(500, ErrorMessage = "Adres tarifi en fazla 500 karakter olabilir")]
    public string? AdresTarifi { get; set; }

    public bool VarsayilanMi { get; set; } = false;
}

/// <summary>
/// Müşteri yorum DTO'su
/// </summary>
public class MusteriYorumDto : BaseDto
{
    public int YorumId { get; set; }
    public int? MusteriId { get; set; }
    public int? UrunId { get; set; }
    public int? HizmetId { get; set; }
    public int? IsletmeId { get; set; }
    public int? RandevuId { get; set; }
    public int? SiparisId { get; set; }
    public int Puan { get; set; } // 1-5 arası
    public string? Baslik { get; set; }
    public string Yorum { get; set; } = string.Empty;
    public DateTime YorumTarihi { get; set; }
    public bool? Onaylandi { get; set; }
    public DateTime? OnayTarihi { get; set; }
    public int? OnaylayanKullaniciId { get; set; }
    public int? BegeniSayisi { get; set; }
    public int? SikayetSayisi { get; set; }

    // Navigation Properties
    public string? MusteriAdi { get; set; }
    public string? UrunAdi { get; set; }
    public string? HizmetAdi { get; set; }
    public string? IsletmeAdi { get; set; }
    public string? OnaylayanKullanici { get; set; }
}

/// <summary>
/// Müşteri yorum oluşturma DTO'su
/// </summary>
public class MusteriYorumOlusturDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    public int? UrunId { get; set; }
    public int? HizmetId { get; set; }
    public int? IsletmeId { get; set; }
    public int? RandevuId { get; set; }
    public int? SiparisId { get; set; }

    [Required(ErrorMessage = "Puan gereklidir")]
    [Range(1, 5, ErrorMessage = "Puan 1-5 arasında olmalıdır")]
    public int Puan { get; set; }

    [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir")]
    public string? Baslik { get; set; }

    [Required(ErrorMessage = "Yorum gereklidir")]
    [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir")]
    public string Yorum { get; set; } = string.Empty;
}

/// <summary>
/// Müşteri bildirim DTO'su
/// </summary>
public class MusteriBildirimDto : BaseDto
{
    public int BildirimId { get; set; }
    public int? MusteriId { get; set; }
    public string BildirimTipi { get; set; } = string.Empty; // Siparis, Randevu, Kampanya, Sistem
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    public DateTime GonderimTarihi { get; set; }
    public bool? Okundu { get; set; }
    public DateTime? OkunmaTarihi { get; set; }
    public string? EkBilgi { get; set; } // JSON format
    public string? DeepLink { get; set; } // Mobil uygulama için

    // Navigation Properties
    public string? MusteriAdi { get; set; }
}

/// <summary>
/// Müşteri bildirim oluşturma DTO'su
/// </summary>
public class MusteriBildirimOlusturDto
{
    [Required(ErrorMessage = "Müşteri ID gereklidir")]
    public int MusteriId { get; set; }

    [Required(ErrorMessage = "Bildirim tipi gereklidir")]
    public string BildirimTipi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Başlık gereklidir")]
    [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesaj gereklidir")]
    [StringLength(500, ErrorMessage = "Mesaj en fazla 500 karakter olabilir")]
    public string Mesaj { get; set; } = string.Empty;

    public string? EkBilgi { get; set; }
    public string? DeepLink { get; set; }
}

/// <summary>
/// Müşteri sadakat programı DTO'su
/// </summary>
public class MusteriSadakatDto
{
    public int MusteriId { get; set; }
    public string MusteriAdi { get; set; } = string.Empty;
    public int ToplamPuan { get; set; }
    public int KullanilabilirPuan { get; set; }
    public int KullanilanPuan { get; set; }
    public string SeviyeAdi { get; set; } = string.Empty; // Bronz, Gümüş, Altın, Platin
    public int SeviyePuani { get; set; }
    public int SonrakiSeviyeIcinGerekenPuan { get; set; }
    public decimal ToplamHarcama { get; set; }
    public DateTime SonPuanKazanmaTarihi { get; set; }
    public List<SadakatHareketDto> SonHareketler { get; set; } = new();
}

/// <summary>
/// Sadakat hareket DTO'su
/// </summary>
public class SadakatHareketDto : BaseDto
{
    public int HareketId { get; set; }
    public int? MusteriId { get; set; }
    public string HareketTipi { get; set; } = string.Empty; // Kazanma, Kullanma, İptal
    public int Puan { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public DateTime HareketTarihi { get; set; }
    public string? ReferansNo { get; set; }
    public int? ReferansId { get; set; }
    public DateTime? SonKullanmaTarihi { get; set; }
}

/// <summary>
/// Müşteri segmentasyon DTO'su
/// </summary>
public class MusteriSegmentDto
{
    public string SegmentAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int MusteriSayisi { get; set; }
    public decimal OrtalamHarcama { get; set; }
    public decimal ToplamHarcama { get; set; }
    public List<MusteriDto> Musteriler { get; set; } = new();
}

/// <summary>
/// Müşteri davranış analizi DTO'su
/// </summary>
public class MusteriDavranisAnaliziDto
{
    public int MusteriId { get; set; }
    public string MusteriAdi { get; set; } = string.Empty;
    public int SonZiyaretGunSayisi { get; set; }
    public int ToplamZiyaretSayisi { get; set; }
    public decimal OrtalamaSepetTutari { get; set; }
    public int TerkEdilenSepetSayisi { get; set; }
    public List<string> EnCokBaktigiKategoriler { get; set; } = new();
    public List<string> EnCokSatinAldigiMarkalar { get; set; } = new();
    public string TercihEdilenOdemeYontemi { get; set; } = string.Empty;
    public bool EmailAcmaTercihi { get; set; }
    public bool SMSAlmaTercihi { get; set; }
    public string RiskSeviyesi { get; set; } = string.Empty; // Düşük, Orta, Yüksek
}

/// <summary>
/// Müşteri geri kazanma DTO'su
/// </summary>
public class MusteriGeriKazanmaDto
{
    public int MusteriId { get; set; }
    public string MusteriAdi { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public DateTime SonSiparisTarihi { get; set; }
    public int GunSayisi { get; set; }
    public decimal SonSiparisTutari { get; set; }
    public decimal ToplamHarcama { get; set; }
    public int ToplamSiparisSayisi { get; set; }
    public string OnerilenAksiyon { get; set; } = string.Empty;
    public string? KampanyaOnerisi { get; set; }
}
