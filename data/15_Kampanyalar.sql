-- Kampanyalar Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Kampanyalar]
GO

-- Kampanya verilerini ekle
SET IDENTITY_INSERT [dbo].[Kampanyalar] ON
GO

INSERT INTO [dbo].[Kampanyalar] (
    [KampanyaId], [KampanyaAdi], [Aciklama], [IndirimOrani], [IndirimTutari], [BaslangicTarihi], [BitisTarihi], 
    [MinimumTutar], [Aktif]
) VALUES
-- Genel Kampanyalar
(1, N'Yeni Yıl Kampanyası', N'Yeni yıla özel %20 indirim!', 20.00, NULL, CAST(N'2025-01-15' AS Date), CAST(N'2025-01-31' AS Date), 100.00, 1),

(2, N'Sevgililer Günü Özel', N'Sevgililer gününe özel %15 indirim', 15.00, NULL, CAST(N'2025-02-10' AS Date), CAST(N'2025-02-17' AS Date), 150.00, 1),

(3, N'Kadınlar Günü Kampanyası', N'8 Mart Kadınlar Günü özel %25 indirim', 25.00, NULL, CAST(N'2025-03-01' AS Date), CAST(N'2025-03-10' AS Date), 200.00, 1),

(4, N'Bahar Temizliği', N'Bahar temizliği için %30 indirim', 30.00, NULL, CAST(N'2025-03-20' AS Date), CAST(N'2025-04-05' AS Date), 250.00, 1),

(5, N'Yaz Hazırlığı', N'Yaz için saç bakım ürünlerinde %20 indirim', 20.00, NULL, CAST(N'2025-05-01' AS Date), CAST(N'2025-05-31' AS Date), 120.00, 1),

-- Ürün Kategorisi Kampanyaları
(6, N'Şampuan Kampanyası', N'Tüm şampuanlarda %15 indirim', 15.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-01-31' AS Date), 50.00, 1),

(7, N'Saç Boyası Özel', N'Saç boyalarında %20 indirim', 20.00, NULL, CAST(N'2025-02-01' AS Date), CAST(N'2025-02-28' AS Date), 80.00, 1),

(8, N'Cilt Bakımı Kampanyası', N'Cilt bakım ürünlerinde %25 indirim', 25.00, NULL, CAST(N'2025-03-01' AS Date), CAST(N'2025-03-31' AS Date), 100.00, 1),

(9, N'Makiyaj Ürünleri', N'Makiyaj ürünlerinde %18 indirim', 18.00, NULL, CAST(N'2025-04-01' AS Date), CAST(N'2025-04-30' AS Date), 75.00, 1),

(10, N'Profesyonel Aletler', N'Kuaför aletlerinde %10 indirim', 10.00, NULL, CAST(N'2025-05-01' AS Date), CAST(N'2025-05-31' AS Date), 300.00, 1),

-- Marka Kampanyaları
(11, N'L''Oreal Özel', N'L''Oreal ürünlerinde %20 indirim', 20.00, NULL, CAST(N'2025-01-10' AS Date), CAST(N'2025-01-25' AS Date), 60.00, 1),

(12, N'Schwarzkopf Kampanyası', N'Schwarzkopf ürünlerinde %15 indirim', 15.00, NULL, CAST(N'2025-02-05' AS Date), CAST(N'2025-02-20' AS Date), 70.00, 1),

(13, N'Wella Özel', N'Wella ürünlerinde %25 indirim', 25.00, NULL, CAST(N'2025-03-10' AS Date), CAST(N'2025-03-25' AS Date), 90.00, 1),

(14, N'MAC Kozmetik', N'MAC ürünlerinde %18 indirim', 18.00, NULL, CAST(N'2025-04-15' AS Date), CAST(N'2025-04-30' AS Date), 120.00, 1),

(15, N'La Mer Lüks', N'La Mer ürünlerinde %10 indirim', 10.00, NULL, CAST(N'2025-05-10' AS Date), CAST(N'2025-05-25' AS Date), 500.00, 1),

-- Müşteri Tipi Kampanyaları
(16, N'VIP Müşteri Özel', N'VIP müşteriler için %30 indirim', 30.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 200.00, 1),

(17, N'Yeni Müşteri', N'Yeni müşteriler için %20 indirim', 20.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 100.00, 1),

(18, N'Sadık Müşteri', N'Sadık müşteriler için %25 indirim', 25.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 150.00, 1),

-- Miktar Kampanyaları
(19, N'Al 2 Öde 1', N'2 ürün al, 1 ürün bedava', NULL, NULL, CAST(N'2025-01-20' AS Date), CAST(N'2025-01-30' AS Date), 100.00, 1),

(20, N'Al 3 Öde 2', N'3 ürün al, 2 ürün öde', NULL, NULL, CAST(N'2025-02-15' AS Date), CAST(N'2025-02-28' AS Date), 150.00, 1),

(21, N'Büyük Paket', N'5 ürün al, %30 indirim', 30.00, NULL, CAST(N'2025-03-01' AS Date), CAST(N'2025-03-31' AS Date), 200.00, 1),

-- Özel Günler
(22, N'Doğum Günü Özel', N'Doğum gününde %25 indirim', 25.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 100.00, 1),

(23, N'Anneler Günü', N'Anneler günü özel %20 indirim', 20.00, NULL, CAST(N'2025-05-05' AS Date), CAST(N'2025-05-12' AS Date), 120.00, 1),

(24, N'Babalar Günü', N'Babalar günü özel %15 indirim', 15.00, NULL, CAST(N'2025-06-10' AS Date), CAST(N'2025-06-17' AS Date), 100.00, 1),

-- Sezon Kampanyaları
(25, N'Kış Bakımı', N'Kış bakım ürünlerinde %20 indirim', 20.00, NULL, CAST(N'2025-12-01' AS Date), CAST(N'2025-02-28' AS Date), 80.00, 1),

(26, N'Yaz Bakımı', N'Yaz bakım ürünlerinde %25 indirim', 25.00, NULL, CAST(N'2025-06-01' AS Date), CAST(N'2025-08-31' AS Date), 100.00, 1),

(27, N'Sonbahar Temizliği', N'Sonbahar temizlik ürünlerinde %18 indirim', 18.00, NULL, CAST(N'2025-09-01' AS Date), CAST(N'2025-11-30' AS Date), 90.00, 1),

-- Online Kampanyalar
(28, N'Online Alışveriş', N'Online alışverişte %15 indirim', 15.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 50.00, 1),

(29, N'İlk Online Sipariş', N'İlk online siparişte %20 indirim', 20.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 75.00, 1),

(30, N'Mobil Uygulama', N'Mobil uygulamadan alışverişte %10 indirim', 10.00, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 60.00, 1),

-- Kargo Kampanyaları
(31, N'Ücretsiz Kargo', N'200 TL üzeri alışverişte ücretsiz kargo', NULL, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 200.00, 1),

(32, N'Hızlı Kargo', N'500 TL üzeri alışverişte hızlı kargo', NULL, NULL, CAST(N'2025-01-01' AS Date), CAST(N'2025-12-31' AS Date), 500.00, 1),

-- Özel Etkinlikler
(33, N'Kuaför Günü', N'Kuaför günü özel %30 indirim', 30.00, NULL, CAST(N'2025-04-25' AS Date), CAST(N'2025-04-30' AS Date), 100.00, 1),

(34, N'Güzellik Fuarı', N'Güzellik fuarı özel %25 indirim', 25.00, NULL, CAST(N'2025-06-15' AS Date), CAST(N'2025-06-20' AS Date), 150.00, 1),

(35, N'Profesyonel Gün', N'Profesyonel kuaförler için %20 indirim', 20.00, NULL, CAST(N'2025-08-10' AS Date), CAST(N'2025-08-15' AS Date), 200.00, 1),

-- Pasif Kampanyalar
(36, N'Eski Kampanya', N'Eski kampanya - pasif', 15.00, NULL, CAST(N'2024-12-01' AS Date), CAST(N'2024-12-31' AS Date), 50.00, 0),

(37, N'Gelecek Kampanya', N'Gelecek kampanya - henüz aktif değil', 20.00, NULL, CAST(N'2025-06-01' AS Date), CAST(N'2025-06-30' AS Date), 100.00, 0),

-- Büyük İndirim Kampanyaları
(38, N'Mega İndirim', N'Mega indirim kampanyası %50 indirim', 50.00, NULL, CAST(N'2025-07-01' AS Date), CAST(N'2025-07-07' AS Date), 300.00, 1),

(39, N'Süper Fırsat', N'Süper fırsat %40 indirim', 40.00, NULL, CAST(N'2025-08-15' AS Date), CAST(N'2025-08-22' AS Date), 250.00, 1),

(40, N'Büyük Temizlik', N'Büyük temizlik %35 indirim', 35.00, NULL, CAST(N'2025-09-01' AS Date), CAST(N'2025-09-15' AS Date), 200.00, 1)

GO

SET IDENTITY_INSERT [dbo].[Kampanyalar] OFF
GO

PRINT 'Kampanyalar tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
