using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs
{
    // İşletme temel DTO'su
    public class IsletmeDto : BaseDto
    {
        public string IsletmeAdi { get; set; } = string.Empty;
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? Adres { get; set; }
        public string? Sehir { get; set; }
        public string? Ilce { get; set; }
        public string? PostaKodu { get; set; }
        public string? LogoUrl { get; set; }
        public string? Aciklama { get; set; }
    }

    // İşletme Listeleme DTO'su
    public class IsletmeListDto : BaseDto
    {
        public string IsletmeAdi { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Sehir { get; set; } = string.Empty;
        public string Ilce { get; set; } = string.Empty;
        public bool Aktif { get; set; }
        public DateTime KayitTarihi { get; set; }
        public int KullaniciSayisi { get; set; }
    }

    // İşletme Detay DTO'su
    public class IsletmeDetayDto : BaseDto
    {
        public string IsletmeAdi { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string Adres { get; set; } = string.Empty;
        public string Sehir { get; set; } = string.Empty;
        public string Ilce { get; set; } = string.Empty;
        public string? PostaKodu { get; set; }
        public string? VergiNo { get; set; }
        public bool Aktif { get; set; }
        public DateTime KayitTarihi { get; set; }
        public DateTime SonGuncelleme { get; set; }
        public int KullaniciSayisi { get; set; }
        public int HizmetSayisi { get; set; }
        public int RandevuSayisi { get; set; }
    }

    // İşletme Oluşturma DTO'su
    public class IsletmeCreateDto
    {
        [Required(ErrorMessage = "İşletme adı zorunludur")]
        [StringLength(100, ErrorMessage = "İşletme adı en fazla 100 karakter olabilir")]
        public string IsletmeAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        public string Email { get; set; } = string.Empty;

        [Url(ErrorMessage = "Geçerli bir website adresi giriniz")]
        public string? Website { get; set; }

        [Required(ErrorMessage = "Adres zorunludur")]
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir zorunludur")]
        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir")]
        public string Sehir { get; set; } = string.Empty;

        [Required(ErrorMessage = "İlçe zorunludur")]
        [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olabilir")]
        public string Ilce { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir")]
        public string? PostaKodu { get; set; }

        [StringLength(20, ErrorMessage = "Vergi numarası en fazla 20 karakter olabilir")]
        public string? VergiNo { get; set; }

        public bool Aktif { get; set; } = true;
    }

    // İşletme Güncelleme DTO'su
    public class IsletmeUpdateDto
    {
        [Required(ErrorMessage = "İşletme adı zorunludur")]
        [StringLength(100, ErrorMessage = "İşletme adı en fazla 100 karakter olabilir")]
        public string IsletmeAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        public string Email { get; set; } = string.Empty;

        [Url(ErrorMessage = "Geçerli bir website adresi giriniz")]
        public string? Website { get; set; }

        [Required(ErrorMessage = "Adres zorunludur")]
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir zorunludur")]
        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir")]
        public string Sehir { get; set; } = string.Empty;

        [Required(ErrorMessage = "İlçe zorunludur")]
        [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olabilir")]
        public string Ilce { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir")]
        public string? PostaKodu { get; set; }

        [StringLength(20, ErrorMessage = "Vergi numarası en fazla 20 karakter olabilir")]
        public string? VergiNo { get; set; }

        public bool Aktif { get; set; }
    }

    // İşletme İstatistik DTO'su
    public class IsletmeIstatistikDto
    {
        public int ToplamKullanici { get; set; }
        public int AktifKullanici { get; set; }
        public int ToplamHizmet { get; set; }
        public int AktifHizmet { get; set; }
        public int ToplamRandevu { get; set; }
        public int BugunkuRandevu { get; set; }
        public int BuAyRandevu { get; set; }
        public int ToplamMusteri { get; set; }
    }

    // İşletme Arama DTO'su
    public class IsletmeSearchDto
    {
        public string? SearchTerm { get; set; }
        public string? Sehir { get; set; }
        public string? Ilce { get; set; }
        public bool? Aktif { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    // İşletme Özet DTO'su
    public class IsletmeOzetDto
    {
        public int Id { get; set; }
        public string IsletmeAdi { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Sehir { get; set; } = string.Empty;
        public string Ilce { get; set; } = string.Empty;
        public bool Aktif { get; set; }
    }
}
