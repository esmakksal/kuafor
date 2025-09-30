using KuaforSistemi.Core.Entities;
using KuaforSistemi.Data.Context;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace KuaforSistemi.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(KuaforSistemiDbContext context)
    {
        try
        {
            // Veritabanını oluştur
            await context.Database.EnsureCreatedAsync();

            // Eğer veri varsa seed yapma
            if (await context.Isletmeler.AnyAsync())
                return;

            // 1. İşletme verisi
            var isletme = new Isletme
            {
                IsletmeAdi = "Esma Kuaför & Güzellik Salonu",
                Telefon = "0212 555 0123",
                Email = "info@esmakuafor.com",
                Website = "www.esmakuafor.com",
                Adres = "Atatürk Mahallesi, Cumhuriyet Caddesi No:123",
                Sehir = "İstanbul",
                Ilce = "Kadıköy",
                PostaKodu = "34710",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(19, 0, 0),
                HaftaSonuAcilis = new TimeSpan(10, 0, 0),
                HaftaSonuKapanis = new TimeSpan(18, 0, 0),
                Aciklama = "Profesyonel kuaför ve güzellik hizmetleri",
                LogoUrl = "/images/logo.jpg",
                OnayDurumu = "Onaylandi",
                Aktif = true,
                KayitTarihi = DateTime.Now
            };
            context.Isletmeler.Add(isletme);
            await context.SaveChangesAsync();

            // 2. Admin kullanıcısı
            var adminUser = new Kullanici
            {
                IsletmeId = isletme.Id,
                AdSoyad = "Admin Kullanıcı",
                Email = "admin@esmakuafor.com",
                Telefon = "0212 555 0124",
                Rol = "Admin",
                Sifre = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                EmailOnaylandi = true,
                Aktif = true,
                KayitTarihi = DateTime.Now
            };
            context.Kullanicilar.Add(adminUser);

            // 3. Kuaför kullanıcısı
            var kuaforUser = new Kullanici
            {
                IsletmeId = isletme.Id,
                AdSoyad = "Esma Yılmaz",
                Email = "esma@esmakuafor.com",
                Telefon = "0212 555 0125",
                Rol = "Kuafor",
                Sifre = BCrypt.Net.BCrypt.HashPassword("Kuafor123!"),
                EmailOnaylandi = true,
                Aktif = true,
                KayitTarihi = DateTime.Now
            };
            context.Kullanicilar.Add(kuaforUser);
            await context.SaveChangesAsync();

            // 4. Kategoriler
            var kategoriler = new List<Kategori>
            {
                new Kategori { KategoriAdi = "Saç Bakım Ürünleri", Aciklama = "Şampuan, saç kremi ve bakım ürünleri", Aktif = true, SiraNo = 1 },
                new Kategori { KategoriAdi = "Saç Boyası", Aciklama = "Kalıcı ve geçici saç boyaları", Aktif = true, SiraNo = 2 },
                new Kategori { KategoriAdi = "Saç Şekillendirme", Aciklama = "Jöle, sprey ve şekillendirme ürünleri", Aktif = true, SiraNo = 3 },
                new Kategori { KategoriAdi = "Cilt Bakımı", Aciklama = "Yüz ve vücut bakım ürünleri", Aktif = true, SiraNo = 4 },
                new Kategori { KategoriAdi = "Makyaj", Aciklama = "Fondöten, ruj, maskara ve makyaj ürünleri", Aktif = true, SiraNo = 5 }
            };
            context.Kategoriler.AddRange(kategoriler);
            await context.SaveChangesAsync();

            // 5. Markalar
            var markalar = new List<Marka>
            {
                new Marka { MarkaAdi = "L'Oréal", Aciklama = "Dünyaca ünlü kozmetik markası", Ulke = "Fransa", PopulerMi = true, SiraNo = 1 },
                new Marka { MarkaAdi = "Garnier", Aciklama = "Doğal güzellik ürünleri", Ulke = "Fransa", PopulerMi = true, SiraNo = 2 },
                new Marka { MarkaAdi = "Wella", Aciklama = "Profesyonel saç bakım ürünleri", Ulke = "Almanya", PopulerMi = true, SiraNo = 3 },
                new Marka { MarkaAdi = "Schwarzkopf", Aciklama = "Saç boyası ve bakım uzmanı", Ulke = "Almanya", PopulerMi = true, SiraNo = 4 },
                new Marka { MarkaAdi = "Tigi", Aciklama = "Yaratıcı saç ürünleri", Ulke = "İngiltere", PopulerMi = false, SiraNo = 5 }
            };
            context.Markalar.AddRange(markalar);
            await context.SaveChangesAsync();

            // 6. Hizmetler
            var hizmetler = new List<Hizmet>
            {
                new Hizmet
                {
                    IsletmeId = isletme.Id,
                    HizmetAdi = "Saç Kesimi",
                    Kategori = "Saç Bakımı",
                    Aciklama = "Profesyonel saç kesimi hizmeti",
                    DetayliAciklama = "Uzman kuaförlerimiz tarafından verilen profesyonel saç kesimi hizmeti. Yüz şeklinize uygun kesim modelleri.",
                    Fiyat = 150.00m,
                    Sure = 60,
                    HazirlikSuresi = 10,
                    PopulerMi = true,
                    OnlineRezervasyonAktif = true,
                    Cinsiyet = "Unisex",
                    SiraNo = 1,
                    Aktif = true
                },
                new Hizmet
                {
                    IsletmeId = isletme.Id,
                    HizmetAdi = "Saç Boyama",
                    Kategori = "Saç Bakımı",
                    Aciklama = "Kaliteli boyalarla saç boyama",
                    DetayliAciklama = "Saçınıza zarar vermeden, kaliteli boyalarla istediğiniz rengi elde edin.",
                    Fiyat = 300.00m,
                    Sure = 120,
                    HazirlikSuresi = 15,
                    PopulerMi = true,
                    OnlineRezervasyonAktif = true,
                    Cinsiyet = "Kadın",
                    SiraNo = 2,
                    Aktif = true
                },
                new Hizmet
                {
                    IsletmeId = isletme.Id,
                    HizmetAdi = "Sakal Tıraşı",
                    Kategori = "Sakal Bakımı",
                    Aciklama = "Geleneksel ustura tıraşı",
                    DetayliAciklama = "Geleneksel yöntemlerle yapılan profesyonel ustura tıraşı hizmeti.",
                    Fiyat = 80.00m,
                    Sure = 45,
                    HazirlikSuresi = 5,
                    PopulerMi = false,
                    YeniMi = true,
                    OnlineRezervasyonAktif = true,
                    Cinsiyet = "Erkek",
                    SiraNo = 3,
                    Aktif = true
                },
                new Hizmet
                {
                    IsletmeId = isletme.Id,
                    HizmetAdi = "Manikür",
                    Kategori = "Nail Art",
                    Aciklama = "Profesyonel manikür hizmeti",
                    DetayliAciklama = "Tırnak bakımı ve güzelleştirme hizmeti.",
                    Fiyat = 100.00m,
                    Sure = 90,
                    HazirlikSuresi = 10,
                    PopulerMi = true,
                    OnlineRezervasyonAktif = true,
                    Cinsiyet = "Kadın",
                    SiraNo = 4,
                    Aktif = true
                }
            };
            context.Hizmetler.AddRange(hizmetler);
            await context.SaveChangesAsync();

            // 7. Ürünler
            var urunler = new List<Urun>
            {
                new Urun
                {
                    UrunAdi = "L'Oréal Şampuan",
                    UrunKodu = "LOR-SMP-001",
                    Barkod = "1234567890123",
                    KategoriId = kategoriler[0].Id,
                    MarkaId = markalar[0].Id,
                    KisaAciklama = "Besleyici şampuan",
                    DetayliAciklama = "Saçınızı besleyen ve güçlendiren şampuan",
                    SatisFiyati = 45.50m,
                    AlisFiyati = 30.00m,
                    MinimumStok = 10,
                    KritikStok = 5,
                    PopulerMi = true,
                    Aktif = true
                },
                new Urun
                {
                    UrunAdi = "Wella Saç Boyası",
                    UrunKodu = "WEL-BOY-002",
                    Barkod = "1234567890124",
                    KategoriId = kategoriler[1].Id,
                    MarkaId = markalar[2].Id,
                    KisaAciklama = "Kalıcı saç boyası",
                    DetayliAciklama = "Uzun süre kalıcı, saça zarar vermeyen saç boyası",
                    SatisFiyati = 125.00m,
                    AlisFiyati = 85.00m,
                    MinimumStok = 15,
                    KritikStok = 8,
                    PopulerMi = true,
                    Aktif = true
                },
                new Urun
                {
                    UrunAdi = "Schwarzkopf Saç Kremi",
                    UrunKodu = "SCH-KRM-003",
                    Barkod = "1234567890125",
                    KategoriId = kategoriler[0].Id,
                    MarkaId = markalar[3].Id,
                    KisaAciklama = "Onarıcı saç kremi",
                    DetayliAciklama = "Hasarlı saçları onaran ve nemlendiren saç kremi",
                    SatisFiyati = 65.00m,
                    AlisFiyati = 42.00m,
                    MinimumStok = 12,
                    KritikStok = 6,
                    PopulerMi = false,
                    Aktif = true
                }
            };
            context.Urunler.AddRange(urunler);
            await context.SaveChangesAsync();

            // 8. Stok kayıtları
            var stoklar = new List<Stok>
            {
                new Stok
                {
                    UrunId = urunler[0].Id,
                    IsletmeId = isletme.Id,
                    MevcutStok = 25,
                    RezerveStok = 5,
                    SatilabirStok = 20,
                    Aktif = true
                },
                new Stok
                {
                    UrunId = urunler[1].Id,
                    IsletmeId = isletme.Id,
                    MevcutStok = 18,
                    RezerveStok = 3,
                    SatilabirStok = 15,
                    Aktif = true
                },
                new Stok
                {
                    UrunId = urunler[2].Id,
                    IsletmeId = isletme.Id,
                    MevcutStok = 30,
                    RezerveStok = 2,
                    SatilabirStok = 28,
                    Aktif = true
                }
            };
            context.Stok.AddRange(stoklar);
            await context.SaveChangesAsync();

            // 9. Örnek müşteri
            var musteri = new Musteri
            {
                AdSoyad = "Ayşe Demir",
                Email = "ayse@email.com",
                Telefon = "0532 123 45 67",
                DogumTarihi = new DateTime(1990, 5, 15),
                Cinsiyet = "Kadın",
                Adres = "Bağdat Caddesi No:456",
                Sehir = "İstanbul",
                Ilce = "Kadıköy",
                PostaKodu = "34710",
                EmailOnaylandi = true,
                MusteriTipi = "VIP",
                Aktif = true,
                KayitTarihi = DateTime.Now
            };
            context.Musteriler.Add(musteri);
            await context.SaveChangesAsync();

            // 10. Kuaför çalışma saatleri
            var calismaSaatleri = new List<KuaforCalismaSaati>();
            for (int gun = 1; gun <= 7; gun++) // Pazartesi=1, Pazar=7
            {
                if (gun <= 5) // Hafta içi
                {
                    calismaSaatleri.Add(new KuaforCalismaSaati
                    {
                        KuaforId = kuaforUser.Id,
                        Gun = (byte)gun,
                        BaslangicSaati = new TimeSpan(9, 0, 0),
                        BitisSaati = new TimeSpan(18, 0, 0),
                        MolaBasi = new TimeSpan(12, 0, 0),
                        MolaSonu = new TimeSpan(13, 0, 0),
                        Aktif = true
                    });
                }
                else // Hafta sonu
                {
                    calismaSaatleri.Add(new KuaforCalismaSaati
                    {
                        KuaforId = kuaforUser.Id,
                        Gun = (byte)gun,
                        BaslangicSaati = new TimeSpan(10, 0, 0),
                        BitisSaati = new TimeSpan(17, 0, 0),
                        MolaBasi = new TimeSpan(12, 30, 0),
                        MolaSonu = new TimeSpan(13, 30, 0),
                        Aktif = true
                    });
                }
            }
            context.KuaforCalismaSaatleri.AddRange(calismaSaatleri);
            await context.SaveChangesAsync();

            Console.WriteLine("Seed data başarıyla eklendi!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Seed data eklenirken hata oluştu: {ex.Message}");
            throw;
        }
    }
}
