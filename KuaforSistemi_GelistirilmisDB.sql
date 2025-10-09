USE [KuaforSistemi]
GO
/****** Object:  Table [dbo].[Markalar]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Markalar](
	[MarkaId] [int] IDENTITY(1,1) NOT NULL,
	[MarkaAdi] [nvarchar](100) NOT NULL,
	[MarkaSlug] [nvarchar](100) NULL,
	[Aciklama] [nvarchar](300) NULL,
	[LogoUrl] [nvarchar](300) NULL,
	[Website] [nvarchar](200) NULL,
	[Ulke] [nvarchar](50) NULL,
	[PopulerMi] [bit] NULL,
	[SiraNo] [int] NULL,
	[KayitTarihi] [datetime] NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[MarkaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Urunler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Urunler](
	[UrunId] [int] IDENTITY(1,1) NOT NULL,
	[KategoriId] [int] NULL,
	[MarkaId] [int] NULL,
	[UrunAdi] [nvarchar](150) NOT NULL,
	[UrunSlug] [nvarchar](150) NULL,
	[KisaAciklama] [nvarchar](300) NULL,
	[DetayliAciklama] [nvarchar](2000) NULL,
	[Ozellikler] [nvarchar](1000) NULL,
	[KullanimAlanlari] [nvarchar](500) NULL,
	[Icerik] [nvarchar](500) NULL,
	[KullanimTalimati] [nvarchar](1000) NULL,
	[SatisFiyati] [decimal](10, 2) NOT NULL,
	[AlisFiyati] [decimal](10, 2) NULL,
	[IndirimFiyat] [decimal](10, 2) NULL,
	[IndirimBaslangic] [datetime] NULL,
	[IndirimBitis] [datetime] NULL,
	[Barkod] [nvarchar](50) NULL,
	[UrunKodu] [nvarchar](50) NULL,
	[Agirlik] [decimal](8, 2) NULL,
	[Hacim] [decimal](8, 2) NULL,
	[Renk] [nvarchar](50) NULL,
	[Aroma] [nvarchar](50) NULL,
	[MinimumStok] [int] NULL,
	[KritikStok] [int] NULL,
	[AnaResimUrl] [nvarchar](300) NULL,
	[GaleriResimleri] [nvarchar](1000) NULL,
	[VideoUrl] [nvarchar](300) NULL,
	[MetaTitle] [nvarchar](100) NULL,
	[MetaDescription] [nvarchar](200) NULL,
	[Etiketler] [nvarchar](300) NULL,
	[PopulerMi] [bit] NULL,
	[YeniMi] [bit] NULL,
	[IndirimliMi] [bit] NULL,
	[UcretsizKargoMu] [bit] NULL,
	[OrtalamaPuan] [decimal](3, 2) NULL,
	[YorumSayisi] [int] NULL,
	[SatisSayisi] [int] NULL,
	[GoruntulenmeSayisi] [int] NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[Aktif] [bit] NULL,
	[OnayDurumu] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[UrunId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Stok]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Stok](
	[StokId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeId] [int] NULL,
	[UrunId] [int] NULL,
	[VaryantId] [int] NULL,
	[MevcutStok] [int] NOT NULL,
	[RezerveStok] [int] NULL,
	[SatilabirStok]  AS ([MevcutStok]-[RezerveStok]),
	[SonGirisTarihi] [datetime] NULL,
	[SonCikisTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[StokId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Isletmeler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Isletmeler](
	[IsletmeId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeAdi] [nvarchar](100) NOT NULL,
	[Telefon] [nvarchar](15) NULL,
	[Email] [nvarchar](100) NULL,
	[Website] [nvarchar](200) NULL,
	[Adres] [nvarchar](300) NULL,
	[Sehir] [nvarchar](50) NULL,
	[Ilce] [nvarchar](50) NULL,
	[PostaKodu] [nvarchar](10) NULL,
	[Enlem] [decimal](10, 8) NULL,
	[Boylam] [decimal](11, 8) NULL,
	[AcilisSaati] [time](7) NULL,
	[KapanisSaati] [time](7) NULL,
	[HaftaSonuAcilis] [time](7) NULL,
	[HaftaSonuKapanis] [time](7) NULL,
	[LogoUrl] [nvarchar](300) NULL,
	[Aciklama] [nvarchar](500) NULL,
	[SosyalMedyaInstagram] [nvarchar](100) NULL,
	[SosyalMedyaFacebook] [nvarchar](100) NULL,
	[VergiNo] [nvarchar](20) NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[Aktif] [bit] NULL,
	[OnayDurumu] [nvarchar](20) NULL,
	[OlusturanKullaniciId] [int] NULL,
	[GuncelleyenKullaniciId] [int] NULL,
	[SilenKullaniciId] [int] NULL,
	[SilindiMi] [bit] NOT NULL,
	[SilinmeTarihi] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[IsletmeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Kategoriler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kategoriler](
	[KategoriId] [int] IDENTITY(1,1) NOT NULL,
	[KategoriAdi] [nvarchar](100) NOT NULL,
	[KategoriSlug] [nvarchar](100) NULL,
	[Aciklama] [nvarchar](300) NULL,
	[UstKategoriId] [int] NULL,
	[ResimUrl] [nvarchar](300) NULL,
	[IconClass] [nvarchar](50) NULL,
	[SiraNo] [int] NULL,
	[AnasayfadaGoster] [bit] NULL,
	[PopulerMi] [bit] NULL,
	[MetaTitle] [nvarchar](100) NULL,
	[MetaDescription] [nvarchar](200) NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[KategoriId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[DusukStokUyarisi]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[DusukStokUyarisi] AS
SELECT 
    i.IsletmeAdi,
    u.UrunAdi,
    m.MarkaAdi,
    k.KategoriAdi,
    s.MevcutStok,
    s.RezerveStok,
    s.SatilabirStok,
    u.MinimumStok,
    u.KritikStok,
    (u.MinimumStok - s.MevcutStok) AS EksikMiktar,
    CASE 
        WHEN s.MevcutStok <= u.KritikStok THEN 'Kritik'
        WHEN s.MevcutStok <= u.MinimumStok THEN 'DÃ¼ÅŸÃ¼k'
        ELSE 'Normal'
    END AS StokDurumu,
    u.SatisFiyati,
    u.AlisFiyati,
    s.SonGuncelleme
FROM Stok s
JOIN Urunler u ON s.UrunId = u.UrunId
JOIN Isletmeler i ON s.IsletmeId = i.IsletmeId
JOIN Kategoriler k ON u.KategoriId = k.KategoriId
LEFT JOIN Markalar m ON u.MarkaId = m.MarkaId
WHERE s.MevcutStok <= u.MinimumStok AND u.Aktif = 1;
GO
/****** Object:  Table [dbo].[Randevular]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Randevular](
	[RandevuId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeId] [int] NULL,
	[MusteriId] [int] NULL,
	[KuaforId] [int] NULL,
	[HizmetId] [int] NULL,
	[RandevuTarihi] [date] NOT NULL,
	[RandevuSaati] [time](7) NOT NULL,
	[BitisSaati] [time](7) NULL,
	[Durum] [nvarchar](20) NULL,
	[IptalNedeni] [nvarchar](200) NULL,
	[Fiyat] [decimal](10, 2) NULL,
	[IndirimTutari] [decimal](10, 2) NULL,
	[ToplamTutar] [decimal](10, 2) NULL,
	[OdemeDurumu] [nvarchar](20) NULL,
	[OdemeYontemi] [nvarchar](20) NULL,
	[Notlar] [nvarchar](500) NULL,
	[MusteriNotu] [nvarchar](300) NULL,
	[KuaforNotu] [nvarchar](300) NULL,
	[SmsGonderildi] [bit] NULL,
	[EmailGonderildi] [bit] NULL,
	[HatirlatmaTarihi] [datetime] NULL,
	[OnlineRandevuMu] [bit] NULL,
	[OnayKodu] [nvarchar](10) NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[KaydedenKullanici] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[RandevuId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[GunlukRandevuOzeti]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[GunlukRandevuOzeti] AS
SELECT 
    r.RandevuTarihi,
    i.IsletmeAdi,
    COUNT(*) AS ToplamRandevu,
    COUNT(CASE WHEN r.Durum = 'Onaylandi' THEN 1 END) AS OnayliRandevu,
    COUNT(CASE WHEN r.Durum = 'Tamamlandi' THEN 1 END) AS TamamlananRandevu,
    COUNT(CASE WHEN r.Durum = 'Iptal' THEN 1 END) AS IptalRandevu,
    COUNT(CASE WHEN r.Durum = 'Gelmedi' THEN 1 END) AS GelmeyenRandevu,
    SUM(CASE WHEN r.Durum = 'Tamamlandi' THEN r.ToplamTutar ELSE 0 END) AS GunlukCiro,
    AVG(CASE WHEN r.Durum = 'Tamamlandi' THEN r.ToplamTutar END) AS OrtalamaRandevuTutari
FROM Randevular r
JOIN Isletmeler i ON r.IsletmeId = i.IsletmeId
GROUP BY r.RandevuTarihi, i.IsletmeId, i.IsletmeAdi;
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Hizmetler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Hizmetler](
	[HizmetId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeId] [int] NULL,
	[HizmetAdi] [nvarchar](100) NOT NULL,
	[Kategori] [nvarchar](50) NULL,
	[Aciklama] [nvarchar](300) NULL,
	[DetayliAciklama] [nvarchar](1000) NULL,
	[Fiyat] [decimal](10, 2) NOT NULL,
	[IndirimFiyat] [decimal](10, 2) NULL,
	[Sure] [int] NOT NULL,
	[HazirlikSuresi] [int] NULL,
	[ResimUrl] [nvarchar](300) NULL,
	[PopulerMi] [bit] NULL,
	[YeniMi] [bit] NULL,
	[OnlineRezervasyonAktif] [bit] NULL,
	[MinYas] [int] NULL,
	[MaxYas] [int] NULL,
	[Cinsiyet] [nvarchar](10) NULL,
	[SiraNo] [int] NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[HizmetId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Kampanyalar]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kampanyalar](
	[KampanyaId] [int] IDENTITY(1,1) NOT NULL,
	[KampanyaAdi] [nvarchar](100) NOT NULL,
	[Aciklama] [nvarchar](300) NULL,
	[IndirimOrani] [decimal](5, 2) NULL,
	[IndirimTutari] [decimal](10, 2) NULL,
	[BaslangicTarihi] [date] NULL,
	[BitisTarihi] [date] NULL,
	[MinimumTutar] [decimal](10, 2) NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[KampanyaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KuaforCalismaSaatleri]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KuaforCalismaSaatleri](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[KuaforId] [int] NULL,
	[Gun] [tinyint] NULL,
	[BaslangicSaati] [time](7) NULL,
	[BitisSaati] [time](7) NULL,
	[MolaBasi] [time](7) NULL,
	[MolaSonu] [time](7) NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Kullanicilar]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kullanicilar](
	[KullaniciId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeId] [int] NULL,
	[KullaniciAdi] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[Sifre] [nvarchar](255) NOT NULL,
	[SifreSalt] [nvarchar](100) NULL,
	[AdSoyad] [nvarchar](100) NOT NULL,
	[Telefon] [nvarchar](15) NULL,
	[DogumTarihi] [date] NULL,
	[Cinsiyet] [nvarchar](10) NULL,
	[ProfilFotoUrl] [nvarchar](300) NULL,
	[Rol] [nvarchar](20) NULL,
	[Uzmanlik] [nvarchar](200) NULL,
	[Deneyim] [int] NULL,
	[SonGirisTarihi] [datetime] NULL,
	[SifreResetToken] [nvarchar](100) NULL,
	[SifreResetSuresi] [datetime] NULL,
	[EmailOnayToken] [nvarchar](100) NULL,
	[EmailOnaylandi] [bit] NULL,
	[IkiFaktorAktif] [bit] NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[Aktif] [bit] NULL,
	[OlusturanKullaniciId] [int] NULL,
	[GuncelleyenKullaniciId] [int] NULL,
	[SilenKullaniciId] [int] NULL,
	[SilindiMi] [bit] NOT NULL,
	[SilinmeTarihi] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[KullaniciId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Musteriler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Musteriler](
	[MusteriId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeId] [int] NULL,
	[Email] [nvarchar](100) NOT NULL,
	[Sifre] [nvarchar](255) NULL,
	[SifreSalt] [nvarchar](100) NULL,
	[AdSoyad] [nvarchar](100) NOT NULL,
	[Telefon] [nvarchar](15) NOT NULL,
	[DogumTarihi] [date] NULL,
	[Cinsiyet] [nvarchar](10) NULL,
	[ProfilFotoUrl] [nvarchar](300) NULL,
	[Adres] [nvarchar](300) NULL,
	[Sehir] [nvarchar](50) NULL,
	[Ilce] [nvarchar](50) NULL,
	[PostaKodu] [nvarchar](10) NULL,
	[SacTipi] [nvarchar](50) NULL,
	[CiltTipi] [nvarchar](50) NULL,
	[Alerjiler] [nvarchar](200) NULL,
	[Notlar] [nvarchar](500) NULL,
	[EmailBildirimi] [bit] NULL,
	[SmsBildirimi] [bit] NULL,
	[PazarlamaOnay] [bit] NULL,
	[MusteriTipi] [nvarchar](20) NULL,
	[ToplamHarcama] [decimal](12, 2) NULL,
	[SonRandevuTarihi] [datetime] NULL,
	[RandevuSayisi] [int] NULL,
	[SonGirisTarihi] [datetime] NULL,
	[SifreResetToken] [nvarchar](100) NULL,
	[SifreResetSuresi] [datetime] NULL,
	[EmailOnayToken] [nvarchar](100) NULL,
	[EmailOnaylandi] [bit] NULL,
	[KayitTarihi] [datetime] NULL,
	[SonGuncelleme] [datetime] NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[MusteriId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MusteriSepeti]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MusteriSepeti](
	[SepetId] [int] IDENTITY(1,1) NOT NULL,
	[MusteriId] [int] NULL,
	[UrunId] [int] NULL,
	[Miktar] [int] NOT NULL,
	[EklenmeTarihi] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[SepetId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OdemeIslemleri]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OdemeIslemleri](
	[OdemeId] [int] IDENTITY(1,1) NOT NULL,
	[SiparisId] [int] NULL,
	[OdemeTutari] [decimal](10, 2) NOT NULL,
	[OdemeYontemi] [nvarchar](20) NOT NULL,
	[OdemeTarihi] [datetime] NULL,
	[IslemNo] [nvarchar](50) NULL,
	[Durum] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[OdemeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RandevuEkHizmetler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RandevuEkHizmetler](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RandevuId] [int] NULL,
	[HizmetId] [int] NULL,
	[Fiyat] [decimal](10, 2) NULL,
	[Notlar] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RandevuSlotlari]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RandevuSlotlari](
	[SlotId] [int] IDENTITY(1,1) NOT NULL,
	[IsletmeId] [int] NULL,
	[KuaforId] [int] NULL,
	[SlotTarihi] [date] NOT NULL,
	[SlotSaati] [time](7) NOT NULL,
	[SlotSuresi] [int] NULL,
	[Musait] [bit] NULL,
	[OzelDurum] [nvarchar](100) NULL,
	[KayitTarihi] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[SlotId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SiparisDetaylari]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SiparisDetaylari](
	[DetayId] [int] IDENTITY(1,1) NOT NULL,
	[SiparisId] [int] NULL,
	[UrunId] [int] NULL,
	[Miktar] [int] NOT NULL,
	[BirimFiyat] [decimal](10, 2) NOT NULL,
	[ToplamFiyat]  AS ([Miktar]*[BirimFiyat]),
PRIMARY KEY CLUSTERED 
(
	[DetayId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Siparisler]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Siparisler](
	[SiparisId] [int] IDENTITY(1,1) NOT NULL,
	[MusteriId] [int] NULL,
	[SiparisTarihi] [datetime] NULL,
	[ToplamTutar] [decimal](10, 2) NOT NULL,
	[KargoAdresi] [nvarchar](300) NULL,
	[Durum] [nvarchar](20) NULL,
	[OdemeYontemi] [nvarchar](20) NULL,
	[KargoFirmasÄ±] [nvarchar](50) NULL,
	[TakipNo] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[SiparisId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StokHareketleri]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StokHareketleri](
	[HareketId] [int] IDENTITY(1,1) NOT NULL,
	[StokId] [int] NULL,
	[HareketTipi] [nvarchar](20) NOT NULL,
	[Miktar] [int] NOT NULL,
	[BirimMaliyet] [decimal](10, 2) NULL,
	[ToplamMaliyet] [decimal](10, 2) NULL,
	[Aciklama] [nvarchar](300) NULL,
	[ReferansNo] [nvarchar](50) NULL,
	[TedarikciId] [int] NULL,
	[KullaniciId] [int] NULL,
	[Tarih] [datetime] NULL,
	[OnayDurumu] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[HareketId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UrunVaryantlari]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UrunVaryantlari](
	[VaryantId] [int] IDENTITY(1,1) NOT NULL,
	[UrunId] [int] NULL,
	[VaryantAdi] [nvarchar](100) NULL,
	[VaryantTipi] [nvarchar](50) NULL,
	[EkFiyat] [decimal](10, 2) NULL,
	[Barkod] [nvarchar](50) NULL,
	[UrunKodu] [nvarchar](50) NULL,
	[ResimUrl] [nvarchar](300) NULL,
	[SiraNo] [int] NULL,
	[Aktif] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[VaryantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UrunYorumlari]    Script Date: 9.10.2025 04:03:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UrunYorumlari](
	[YorumId] [int] IDENTITY(1,1) NOT NULL,
	[UrunId] [int] NULL,
	[MusteriId] [int] NULL,
	[Puan] [int] NULL,
	[Yorum] [nvarchar](500) NULL,
	[YorumTarihi] [datetime] NULL,
	[Onaylandi] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[YorumId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Isletmeler] ON 
GO
INSERT [dbo].[Isletmeler] ([IsletmeId], [IsletmeAdi], [Telefon], [Email], [Website], [Adres], [Sehir], [Ilce], [PostaKodu], [Enlem], [Boylam], [AcilisSaati], [KapanisSaati], [HaftaSonuAcilis], [HaftaSonuKapanis], [LogoUrl], [Aciklama], [SosyalMedyaInstagram], [SosyalMedyaFacebook], [VergiNo], [KayitTarihi], [SonGuncelleme], [Aktif], [OnayDurumu], [OlusturanKullaniciId], [GuncelleyenKullaniciId], [SilenKullaniciId], [SilindiMi], [SilinmeTarihi]) VALUES (1, N'Esma Kuaför & Güzellik Salonu', N'0212 555 0123', N'info@esmakuafor.com', N'www.esmakuafor.com', N'Atatürk Mahallesi, Cumhuriyet Caddesi No:123', N'İstanbul', N'Kadıköy', N'34710', NULL, NULL, CAST(N'09:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'10:00:00' AS Time), CAST(N'18:00:00' AS Time), N'/images/logo.jpg', N'Profesyonel kuaför ve güzellik hizmetleri', NULL, NULL, NULL, CAST(N'2025-09-29T04:28:54.850' AS DateTime), NULL, 1, N'Onaylandi', NULL, NULL, NULL, 0, NULL)
GO
SET IDENTITY_INSERT [dbo].[Isletmeler] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Kategori__1C9E1BF4CEA5172C]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Kategoriler] ADD UNIQUE NONCLUSTERED 
(
	[KategoriSlug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__KuaforCa__8D464C27BF679D5F]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[KuaforCalismaSaatleri] ADD UNIQUE NONCLUSTERED 
(
	[KuaforId] ASC,
	[Gun] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Kullanic__5BAE6A7580C24377]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Kullanicilar] ADD UNIQUE NONCLUSTERED 
(
	[KullaniciAdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Kullanic__A9D10534CE65E246]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Kullanicilar] ADD UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Markalar__2C8578CB17971F8C]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Markalar] ADD UNIQUE NONCLUSTERED 
(
	[MarkaSlug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Musteril__A9D10534C21850DA]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Musteriler] ADD UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__MusteriS__D44194F6B512E129]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[MusteriSepeti] ADD UNIQUE NONCLUSTERED 
(
	[MusteriId] ASC,
	[UrunId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__RandevuS__0FE66DD6847E8A6B]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[RandevuSlotlari] ADD UNIQUE NONCLUSTERED 
(
	[KuaforId] ASC,
	[SlotTarihi] ASC,
	[SlotSaati] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Stok__3B875783B1A9A479]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Stok] ADD UNIQUE NONCLUSTERED 
(
	[IsletmeId] ASC,
	[UrunId] ASC,
	[VaryantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Urunler__1AA3D30A0A9D0DCA]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Urunler] ADD UNIQUE NONCLUSTERED 
(
	[UrunSlug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Urunler__778BF1A60A307D0E]    Script Date: 9.10.2025 04:03:24 ******/
ALTER TABLE [dbo].[Urunler] ADD UNIQUE NONCLUSTERED 
(
	[UrunKodu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT ((0)) FOR [HazirlikSuresi]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT ((0)) FOR [PopulerMi]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT ((0)) FOR [YeniMi]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT ((1)) FOR [OnlineRezervasyonAktif]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT ((0)) FOR [SiraNo]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[Hizmetler] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Isletmeler] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Isletmeler] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[Isletmeler] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Isletmeler] ADD  DEFAULT ('Beklemede') FOR [OnayDurumu]
GO
ALTER TABLE [dbo].[Isletmeler] ADD  DEFAULT ((0)) FOR [SilindiMi]
GO
ALTER TABLE [dbo].[Kampanyalar] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Kategoriler] ADD  DEFAULT ((0)) FOR [SiraNo]
GO
ALTER TABLE [dbo].[Kategoriler] ADD  DEFAULT ((0)) FOR [AnasayfadaGoster]
GO
ALTER TABLE [dbo].[Kategoriler] ADD  DEFAULT ((0)) FOR [PopulerMi]
GO
ALTER TABLE [dbo].[Kategoriler] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Kategoriler] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[Kategoriler] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[KuaforCalismaSaatleri] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ('Calisan') FOR [Rol]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((0)) FOR [EmailOnaylandi]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((0)) FOR [IkiFaktorAktif]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((0)) FOR [SilindiMi]
GO
ALTER TABLE [dbo].[Markalar] ADD  DEFAULT ((0)) FOR [PopulerMi]
GO
ALTER TABLE [dbo].[Markalar] ADD  DEFAULT ((0)) FOR [SiraNo]
GO
ALTER TABLE [dbo].[Markalar] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Markalar] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((1)) FOR [EmailBildirimi]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((1)) FOR [SmsBildirimi]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((0)) FOR [PazarlamaOnay]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ('Standart') FOR [MusteriTipi]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((0)) FOR [ToplamHarcama]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((0)) FOR [RandevuSayisi]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((0)) FOR [EmailOnaylandi]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[MusteriSepeti] ADD  DEFAULT (getdate()) FOR [EklenmeTarihi]
GO
ALTER TABLE [dbo].[OdemeIslemleri] ADD  DEFAULT (getdate()) FOR [OdemeTarihi]
GO
ALTER TABLE [dbo].[OdemeIslemleri] ADD  DEFAULT ('Basarili') FOR [Durum]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT ('Beklemede') FOR [Durum]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT ((0)) FOR [IndirimTutari]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT ('Beklemede') FOR [OdemeDurumu]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT ((0)) FOR [SmsGonderildi]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT ((0)) FOR [EmailGonderildi]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT ((0)) FOR [OnlineRandevuMu]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Randevular] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[RandevuSlotlari] ADD  DEFAULT ((30)) FOR [SlotSuresi]
GO
ALTER TABLE [dbo].[RandevuSlotlari] ADD  DEFAULT ((1)) FOR [Musait]
GO
ALTER TABLE [dbo].[RandevuSlotlari] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Siparisler] ADD  DEFAULT (getdate()) FOR [SiparisTarihi]
GO
ALTER TABLE [dbo].[Siparisler] ADD  DEFAULT ('Hazirlaniyor') FOR [Durum]
GO
ALTER TABLE [dbo].[Stok] ADD  DEFAULT ((0)) FOR [MevcutStok]
GO
ALTER TABLE [dbo].[Stok] ADD  DEFAULT ((0)) FOR [RezerveStok]
GO
ALTER TABLE [dbo].[Stok] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[StokHareketleri] ADD  DEFAULT (getdate()) FOR [Tarih]
GO
ALTER TABLE [dbo].[StokHareketleri] ADD  DEFAULT ('Onaylandi') FOR [OnayDurumu]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((5)) FOR [MinimumStok]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((2)) FOR [KritikStok]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [PopulerMi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [YeniMi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [IndirimliMi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [UcretsizKargoMu]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [OrtalamaPuan]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [YorumSayisi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [SatisSayisi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [GoruntulenmeSayisi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT (getdate()) FOR [SonGuncelleme]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ('Onaylandi') FOR [OnayDurumu]
GO
ALTER TABLE [dbo].[UrunVaryantlari] ADD  DEFAULT ((0)) FOR [EkFiyat]
GO
ALTER TABLE [dbo].[UrunVaryantlari] ADD  DEFAULT ((0)) FOR [SiraNo]
GO
ALTER TABLE [dbo].[UrunVaryantlari] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[UrunYorumlari] ADD  DEFAULT (getdate()) FOR [YorumTarihi]
GO
ALTER TABLE [dbo].[UrunYorumlari] ADD  DEFAULT ((0)) FOR [Onaylandi]
GO
ALTER TABLE [dbo].[Hizmetler]  WITH CHECK ADD FOREIGN KEY([IsletmeId])
REFERENCES [dbo].[Isletmeler] ([IsletmeId])
GO
ALTER TABLE [dbo].[Kategoriler]  WITH CHECK ADD FOREIGN KEY([UstKategoriId])
REFERENCES [dbo].[Kategoriler] ([KategoriId])
GO
ALTER TABLE [dbo].[KuaforCalismaSaatleri]  WITH CHECK ADD FOREIGN KEY([KuaforId])
REFERENCES [dbo].[Kullanicilar] ([KullaniciId])
GO
ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD FOREIGN KEY([IsletmeId])
REFERENCES [dbo].[Isletmeler] ([IsletmeId])
GO
ALTER TABLE [dbo].[Musteriler]  WITH CHECK ADD FOREIGN KEY([IsletmeId])
REFERENCES [dbo].[Isletmeler] ([IsletmeId])
GO
ALTER TABLE [dbo].[MusteriSepeti]  WITH CHECK ADD FOREIGN KEY([MusteriId])
REFERENCES [dbo].[Musteriler] ([MusteriId])
GO
ALTER TABLE [dbo].[MusteriSepeti]  WITH CHECK ADD FOREIGN KEY([UrunId])
REFERENCES [dbo].[Urunler] ([UrunId])
GO
ALTER TABLE [dbo].[OdemeIslemleri]  WITH CHECK ADD FOREIGN KEY([SiparisId])
REFERENCES [dbo].[Siparisler] ([SiparisId])
GO
ALTER TABLE [dbo].[RandevuEkHizmetler]  WITH CHECK ADD FOREIGN KEY([HizmetId])
REFERENCES [dbo].[Hizmetler] ([HizmetId])
GO
ALTER TABLE [dbo].[RandevuEkHizmetler]  WITH CHECK ADD FOREIGN KEY([RandevuId])
REFERENCES [dbo].[Randevular] ([RandevuId])
GO
ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD FOREIGN KEY([HizmetId])
REFERENCES [dbo].[Hizmetler] ([HizmetId])
GO
ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD FOREIGN KEY([IsletmeId])
REFERENCES [dbo].[Isletmeler] ([IsletmeId])
GO
ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD FOREIGN KEY([KaydedenKullanici])
REFERENCES [dbo].[Kullanicilar] ([KullaniciId])
GO
ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD FOREIGN KEY([KuaforId])
REFERENCES [dbo].[Kullanicilar] ([KullaniciId])
GO
ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD FOREIGN KEY([MusteriId])
REFERENCES [dbo].[Musteriler] ([MusteriId])
GO
ALTER TABLE [dbo].[RandevuSlotlari]  WITH CHECK ADD FOREIGN KEY([IsletmeId])
REFERENCES [dbo].[Isletmeler] ([IsletmeId])
GO
ALTER TABLE [dbo].[RandevuSlotlari]  WITH CHECK ADD FOREIGN KEY([KuaforId])
REFERENCES [dbo].[Kullanicilar] ([KullaniciId])
GO
ALTER TABLE [dbo].[SiparisDetaylari]  WITH CHECK ADD FOREIGN KEY([SiparisId])
REFERENCES [dbo].[Siparisler] ([SiparisId])
GO
ALTER TABLE [dbo].[SiparisDetaylari]  WITH CHECK ADD FOREIGN KEY([UrunId])
REFERENCES [dbo].[Urunler] ([UrunId])
GO
ALTER TABLE [dbo].[Siparisler]  WITH CHECK ADD FOREIGN KEY([MusteriId])
REFERENCES [dbo].[Musteriler] ([MusteriId])
GO
ALTER TABLE [dbo].[Stok]  WITH CHECK ADD FOREIGN KEY([IsletmeId])
REFERENCES [dbo].[Isletmeler] ([IsletmeId])
GO
ALTER TABLE [dbo].[Stok]  WITH CHECK ADD FOREIGN KEY([UrunId])
REFERENCES [dbo].[Urunler] ([UrunId])
GO
ALTER TABLE [dbo].[Stok]  WITH CHECK ADD FOREIGN KEY([VaryantId])
REFERENCES [dbo].[UrunVaryantlari] ([VaryantId])
GO
ALTER TABLE [dbo].[StokHareketleri]  WITH CHECK ADD FOREIGN KEY([KullaniciId])
REFERENCES [dbo].[Kullanicilar] ([KullaniciId])
GO
ALTER TABLE [dbo].[StokHareketleri]  WITH CHECK ADD FOREIGN KEY([StokId])
REFERENCES [dbo].[Stok] ([StokId])
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD FOREIGN KEY([KategoriId])
REFERENCES [dbo].[Kategoriler] ([KategoriId])
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD FOREIGN KEY([MarkaId])
REFERENCES [dbo].[Markalar] ([MarkaId])
GO
ALTER TABLE [dbo].[UrunVaryantlari]  WITH CHECK ADD FOREIGN KEY([UrunId])
REFERENCES [dbo].[Urunler] ([UrunId])
GO
ALTER TABLE [dbo].[UrunYorumlari]  WITH CHECK ADD FOREIGN KEY([MusteriId])
REFERENCES [dbo].[Musteriler] ([MusteriId])
GO
ALTER TABLE [dbo].[UrunYorumlari]  WITH CHECK ADD FOREIGN KEY([UrunId])
REFERENCES [dbo].[Urunler] ([UrunId])
GO
ALTER TABLE [dbo].[UrunYorumlari]  WITH CHECK ADD CHECK  (([Puan]>=(1) AND [Puan]<=(5)))
GO
