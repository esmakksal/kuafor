using AutoMapper;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;

namespace KuaforSistemi.Core.Mappings;

/// <summary>
/// AutoMapper profil konfigürasyonu
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Kullanıcı mappings
        CreateMap<Kullanici, UserInfoDto>()
            .ForMember(dest => dest.IsletmeAdi, opt => opt.MapFrom(src => src.Isletme != null ? src.Isletme.IsletmeAdi : null))
            .ForMember(dest => dest.ProfilePhotoUrl, opt => opt.MapFrom(src => src.ProfilFotoUrl))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.EmailOnaylandi))
            .ForMember(dest => dest.TwoFactorEnabled, opt => opt.MapFrom(src => src.IkiFaktorAktif));

        CreateMap<RegisterDto, Kullanici>()
            .ForMember(dest => dest.KullaniciAdi, opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.AdSoyad, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Telefon, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.IsletmeId, opt => opt.MapFrom(src => src.IsletmeId))
            .ForMember(dest => dest.EmailOnaylandi, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true));

        // Müşteri mappings
        CreateMap<Musteri, CustomerInfoDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.AdSoyad))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Telefon))
            .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.DogumTarihi))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Cinsiyet))
            .ForMember(dest => dest.ProfilePhotoUrl, opt => opt.MapFrom(src => src.ProfilFotoUrl))
            .ForMember(dest => dest.CustomerType, opt => opt.MapFrom(src => src.MusteriTipi))
            .ForMember(dest => dest.TotalSpent, opt => opt.MapFrom(src => src.ToplamHarcama))
            .ForMember(dest => dest.AppointmentCount, opt => opt.MapFrom(src => src.RandevuSayisi))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.EmailOnaylandi))
            .ForMember(dest => dest.EmailNotification, opt => opt.MapFrom(src => src.EmailBildirimi))
            .ForMember(dest => dest.SmsNotification, opt => opt.MapFrom(src => src.SmsBildirimi))
            .ForMember(dest => dest.MarketingConsent, opt => opt.MapFrom(src => src.PazarlamaOnay));

        CreateMap<CustomerRegisterDto, Musteri>()
            .ForMember(dest => dest.AdSoyad, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Telefon, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.DogumTarihi, opt => opt.MapFrom(src => src.BirthDate))
            .ForMember(dest => dest.Cinsiyet, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.EmailBildirimi, opt => opt.MapFrom(src => src.EmailNotification))
            .ForMember(dest => dest.SmsBildirimi, opt => opt.MapFrom(src => src.SmsNotification))
            .ForMember(dest => dest.PazarlamaOnay, opt => opt.MapFrom(src => src.MarketingConsent))
            .ForMember(dest => dest.MusteriTipi, opt => opt.MapFrom(src => "Yeni"))
            .ForMember(dest => dest.EmailOnaylandi, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true));

        // İşletme mappings
        CreateMap<Isletme, IsletmeDto>()
            .ForMember(dest => dest.IsletmeAdi, opt => opt.MapFrom(src => src.IsletmeAdi))
            .ForMember(dest => dest.Telefon, opt => opt.MapFrom(src => src.Telefon))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.Website))
            .ForMember(dest => dest.Adres, opt => opt.MapFrom(src => src.Adres))
            .ForMember(dest => dest.Sehir, opt => opt.MapFrom(src => src.Sehir))
            .ForMember(dest => dest.Ilce, opt => opt.MapFrom(src => src.Ilce))
            .ForMember(dest => dest.PostaKodu, opt => opt.MapFrom(src => src.PostaKodu))
            .ForMember(dest => dest.LogoUrl, opt => opt.MapFrom(src => src.LogoUrl))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama));

        CreateMap<IsletmeCreateDto, Isletme>()
            .ForMember(dest => dest.OnayDurumu, opt => opt.MapFrom(src => "Beklemede"))
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true));

        CreateMap<IsletmeUpdateDto, Isletme>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.KayitTarihi, opt => opt.Ignore())
            .ForMember(dest => dest.OnayDurumu, opt => opt.Ignore());

        // Hizmet mappings
        CreateMap<Hizmet, HizmetDto>()
            .ForMember(dest => dest.HizmetAdi, opt => opt.MapFrom(src => src.HizmetAdi))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama))
            .ForMember(dest => dest.Fiyat, opt => opt.MapFrom(src => src.Fiyat))
            .ForMember(dest => dest.Sure, opt => opt.MapFrom(src => src.Sure))
            .ForMember(dest => dest.Kategori, opt => opt.MapFrom(src => src.Kategori))
            .ForMember(dest => dest.ResimUrl, opt => opt.MapFrom(src => src.ResimUrl))
            .ForMember(dest => dest.PopulerMi, opt => opt.MapFrom(src => src.PopulerMi))
            .ForMember(dest => dest.YeniMi, opt => opt.MapFrom(src => src.YeniMi))
            .ForMember(dest => dest.OnlineRezervasyonAktif, opt => opt.MapFrom(src => src.OnlineRezervasyonAktif));

        CreateMap<HizmetCreateDto, Hizmet>()
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.PopulerMi, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.YeniMi, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.OnlineRezervasyonAktif, opt => opt.MapFrom(src => true));

        // Randevu mappings
        CreateMap<Randevu, RandevuDto>()
            .ForMember(dest => dest.MusteriAdi, opt => opt.MapFrom(src => src.Musteri != null ? src.Musteri.AdSoyad : null))
            .ForMember(dest => dest.KuaforAdi, opt => opt.MapFrom(src => src.Kuafor != null ? src.Kuafor.AdSoyad : null))
            .ForMember(dest => dest.HizmetAdi, opt => opt.MapFrom(src => src.Hizmet != null ? src.Hizmet.HizmetAdi : null))
            .ForMember(dest => dest.IsletmeAdi, opt => opt.MapFrom(src => src.Isletme != null ? src.Isletme.IsletmeAdi : null));

        CreateMap<RandevuCreateDto, Randevu>()
            .ForMember(dest => dest.Durum, opt => opt.MapFrom(src => "Beklemede"))
            .ForMember(dest => dest.OdemeDurumu, opt => opt.MapFrom(src => "Beklemede"))
            .ForMember(dest => dest.OnlineRandevuMu, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true));

        // Ürün mappings
        CreateMap<Urun, UrunDto>()
            .ForMember(dest => dest.KategoriAdi, opt => opt.MapFrom(src => src.Kategori != null ? src.Kategori.KategoriAdi : null))
            .ForMember(dest => dest.MarkaAdi, opt => opt.MapFrom(src => src.Marka != null ? src.Marka.MarkaAdi : null));

        CreateMap<UrunCreateDto, Urun>()
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.PopulerMi, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.YeniMi, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.IndirimliMi, opt => opt.MapFrom(src => false));

        // Stok mappings
        CreateMap<Stok, StokDto>()
            .ForMember(dest => dest.UrunAdi, opt => opt.MapFrom(src => src.Urun != null ? src.Urun.UrunAdi : null))
            .ForMember(dest => dest.IsletmeAdi, opt => opt.MapFrom(src => src.Isletme != null ? src.Isletme.IsletmeAdi : null))
            .ForMember(dest => dest.VaryantAdi, opt => opt.MapFrom(src => src.Varyant != null ? src.Varyant.VaryantAdi : null));

        // Kategori mappings
        CreateMap<Kategori, KategoriDto>()
            .ForMember(dest => dest.UstKategoriAdi, opt => opt.MapFrom(src => src.UstKategori != null ? src.UstKategori.KategoriAdi : null));

        CreateMap<KategoriCreateDto, Kategori>()
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.PopulerMi, opt => opt.MapFrom(src => false));

        // Marka mappings
        CreateMap<Marka, MarkaDto>();
        CreateMap<MarkaCreateDto, Marka>()
            .ForMember(dest => dest.Aktif, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.PopulerMi, opt => opt.MapFrom(src => false));

        // Sipariş mappings
        CreateMap<Siparis, SiparisDto>()
            .ForMember(dest => dest.MusteriAdi, opt => opt.MapFrom(src => src.Musteri != null ? src.Musteri.AdSoyad : null));

        CreateMap<SiparisDetay, SiparisDetayDto>()
            .ForMember(dest => dest.UrunAdi, opt => opt.MapFrom(src => src.Urun != null ? src.Urun.UrunAdi : null))
            .ForMember(dest => dest.VaryantAdi, opt => opt.MapFrom(src => src.Varyant != null ? src.Varyant.VaryantAdi : null));
    }
}
