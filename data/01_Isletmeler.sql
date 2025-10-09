-- İşletmeler Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Isletmeler]
GO

-- İşletme verilerini ekle
SET IDENTITY_INSERT [dbo].[Isletmeler] ON
GO

INSERT INTO [dbo].[Isletmeler] (
    [IsletmeId], [IsletmeAdi], [Telefon], [Email], [Website], [Adres], [Sehir], [Ilce], [PostaKodu],
    [Enlem], [Boylam], [AcilisSaati], [KapanisSaati], [HaftaSonuAcilis], [HaftaSonuKapanis],
    [LogoUrl], [Aciklama], [SosyalMedyaInstagram], [SosyalMedyaFacebook], [VergiNo],
    [KayitTarihi], [SonGuncelleme], [Aktif], [OnayDurumu], [OlusturanKullaniciId],
    [GuncelleyenKullaniciId], [SilenKullaniciId], [SilindiMi], [SilinmeTarihi]
) VALUES
-- Ana İşletme
(1, N'Esma Kuaför & Güzellik Salonu', N'0212 555 0123', N'info@esmakuafor.com', N'www.esmakuafor.com', 
 N'Atatürk Mahallesi, Cumhuriyet Caddesi No:123', N'İstanbul', N'Kadıköy', N'34710', 
 41.0082, 28.9784, CAST(N'09:00:00' AS Time), CAST(N'19:00:00' AS Time), 
 CAST(N'10:00:00' AS Time), CAST(N'18:00:00' AS Time), 
 N'/images/logos/esma-kuafor-logo.jpg', 
 N'Profesyonel kuaför ve güzellik hizmetleri sunan modern salonumuzda, deneyimli ekibimizle müşterilerimize en kaliteli hizmeti sunuyoruz.', 
 N'@esmakuafor', N'esmakuafor', N'1234567890', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 
 1, N'Onaylandi', 1, 1, NULL, 0, NULL),

-- Şube 1
(2, N'Esma Kuaför Şube 2 - Beşiktaş', N'0212 555 0124', N'besiktas@esmakuafor.com', N'www.esmakuafor.com/besiktas', 
 N'Barbaros Bulvarı No:45', N'İstanbul', N'Beşiktaş', N'34353', 
 41.0426, 29.0077, CAST(N'09:00:00' AS Time), CAST(N'20:00:00' AS Time), 
 CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), 
 N'/images/logos/esma-kuafor-besiktas.jpg', 
 N'Beşiktaş şubemizde modern tekniklerle saç bakımı ve güzellik hizmetleri.', 
 N'@esmakuaforbesiktas', N'esmakuaforbesiktas', N'1234567891', 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 
 1, N'Onaylandi', 1, 1, NULL, 0, NULL),

-- Şube 2
(3, N'Esma Kuaför Şube 3 - Şişli', N'0212 555 0125', N'sisli@esmakuafor.com', N'www.esmakuafor.com/sisli', 
 N'Halaskargazi Caddesi No:78', N'İstanbul', N'Şişli', N'34371', 
 41.0603, 28.9877, CAST(N'08:30:00' AS Time), CAST(N'19:30:00' AS Time), 
 CAST(N'09:30:00' AS Time), CAST(N'18:30:00' AS Time), 
 N'/images/logos/esma-kuafor-sisli.jpg', 
 N'Şişli şubemizde profesyonel ekibimizle saç kesimi, boyama ve bakım hizmetleri.', 
 N'@esmakuafor sisli', N'esmakuafor sisli', N'1234567892', 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-02-01T09:00:00' AS DateTime), 
 1, N'Onaylandi', 1, 1, NULL, 0, NULL),

-- Partner İşletme
(4, N'Güzellik Merkezi Ankara', N'0312 555 0126', N'info@guzellikmerkezi.com', N'www.guzellikmerkezi.com', 
 N'Kızılay Mahallesi, Atatürk Bulvarı No:156', N'Ankara', N'Çankaya', N'06420', 
 39.9208, 32.8541, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), 
 CAST(N'10:00:00' AS Time), CAST(N'17:00:00' AS Time), 
 N'/images/logos/guzellik-merkezi-ankara.jpg', 
 N'Ankara merkezinde profesyonel güzellik ve bakım hizmetleri.', 
 N'@guzellikmerkezi', N'guzellikmerkezi', N'9876543210', 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-02-15T09:00:00' AS DateTime), 
 1, N'Onaylandi', 1, 1, NULL, 0, NULL),

-- Küçük İşletme
(5, N'Mahalle Kuaförü', N'0216 555 0127', N'mahalle@kuafor.com', N'www.mahallekuafor.com', 
 N'Cumhuriyet Mahallesi, İstiklal Sokak No:12', N'İstanbul', N'Üsküdar', N'34664', 
 41.0214, 29.0000, CAST(N'08:00:00' AS Time), CAST(N'18:00:00' AS Time), 
 CAST(N'09:00:00' AS Time), CAST(N'17:00:00' AS Time), 
 N'/images/logos/mahalle-kuafor.jpg', 
 N'Mahallemizin sevilen kuaförü, samimi ortamda kaliteli hizmet.', 
 N'@mahallekuafor', N'mahallekuafor', N'1122334455', 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-03-01T08:00:00' AS DateTime), 
 1, N'Beklemede', 1, 1, NULL, 0, NULL)

GO

SET IDENTITY_INSERT [dbo].[Isletmeler] OFF
GO

GO

PRINT 'İşletmeler tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
