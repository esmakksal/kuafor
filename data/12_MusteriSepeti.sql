-- Müşteri Sepeti Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[MusteriSepeti]
GO

-- Müşteri sepeti verilerini ekle
SET IDENTITY_INSERT [dbo].[MusteriSepeti] ON
GO

INSERT INTO [dbo].[MusteriSepeti] (
    [SepetId], [MusteriId], [UrunId], [Miktar], [EklenmeTarihi]
) VALUES
-- Aktif Sepetler
(1, 1, 2, CAST(N'2025-01-15T10:30:00' AS DateTime)),  -- Ayşe Yılmaz - L'Oreal Elvive Şampuan
(1, 4, 1, CAST(N'2025-01-15T10:35:00' AS DateTime)),  -- Ayşe Yılmaz - L'Oreal Elvive Saç Kremi
(1, 5, 1, CAST(N'2025-01-15T10:40:00' AS DateTime)),  -- Ayşe Yılmaz - Moroccanoil Treatment

(2, 2, 1, CAST(N'2025-01-15T11:00:00' AS DateTime)),  -- Fatma Demir - Schwarzkopf BC Şampuan
(2, 6, 1, CAST(N'2025-01-15T11:05:00' AS DateTime)),  -- Fatma Demir - Schwarzkopf BC Şampuan
(2, 7, 1, CAST(N'2025-01-15T11:10:00' AS DateTime)),  -- Fatma Demir - Schwarzkopf Igora Royal Boya

(3, 5, 1, CAST(N'2025-01-15T12:00:00' AS DateTime)),  -- Zeynep Kaya - Moroccanoil Treatment
(3, 9, 1, CAST(N'2025-01-15T12:05:00' AS DateTime)),  -- Zeynep Kaya - Wella Blondor Highlight Powder
(3, 10, 1, CAST(N'2025-01-15T12:10:00' AS DateTime)), -- Zeynep Kaya - La Mer The Moisturizing Cream

(4, 1, 1, CAST(N'2025-01-15T13:00:00' AS DateTime)),  -- Mehmet Öztürk - L'Oreal Elvive Şampuan
(4, 17, 1, CAST(N'2025-01-15T13:05:00' AS DateTime)), -- Mehmet Öztürk - Wahl Professional Clipper

(5, 2, 1, CAST(N'2025-01-15T14:00:00' AS DateTime)),  -- Elif Çelik - Schwarzkopf BC Şampuan
(5, 6, 1, CAST(N'2025-01-15T14:05:00' AS DateTime)),  -- Elif Çelik - Schwarzkopf BC Şampuan
(5, 7, 1, CAST(N'2025-01-15T14:10:00' AS DateTime)),  -- Elif Çelik - Schwarzkopf Igora Royal Boya

-- Beşiktaş Şube Müşterileri
(6, 1, 1, CAST(N'2025-01-15T15:00:00' AS DateTime)),  -- Selin Arslan - L'Oreal Elvive Şampuan
(6, 4, 1, CAST(N'2025-01-15T15:05:00' AS DateTime)),  -- Selin Arslan - L'Oreal Elvive Saç Kremi
(6, 5, 1, CAST(N'2025-01-15T15:10:00' AS DateTime)),  -- Selin Arslan - Moroccanoil Treatment

(7, 1, 1, CAST(N'2025-01-15T16:00:00' AS DateTime)),  -- Berkay Şahin - L'Oreal Elvive Şampuan
(7, 3, 1, CAST(N'2025-01-15T16:05:00' AS DateTime)),  -- Berkay Şahin - Pantene Pro-V Şampuan
(7, 18, 1, CAST(N'2025-01-15T16:10:00' AS DateTime)), -- Berkay Şahin - Babyliss Pro Fön Makinesi

(8, 2, 1, CAST(N'2025-01-15T17:00:00' AS DateTime)),  -- Deniz Karaca - Schwarzkopf BC Şampuan
(8, 6, 1, CAST(N'2025-01-15T17:05:00' AS DateTime)), -- Deniz Karaca - Schwarzkopf BC Şampuan
(8, 7, 1, CAST(N'2025-01-15T17:10:00' AS DateTime)),  -- Deniz Karaca - Schwarzkopf Igora Royal Boya
(8, 8, 1, CAST(N'2025-01-15T17:15:00' AS DateTime)),  -- Deniz Karaca - L'Oreal Majirel Boya

-- Şişli Şube Müşterileri
(9, 1, 1, CAST(N'2025-01-15T18:00:00' AS DateTime)),  -- Gizem Özkan - L'Oreal Elvive Şampuan
(9, 4, 1, CAST(N'2025-01-15T18:05:00' AS DateTime)),  -- Gizem Özkan - L'Oreal Elvive Saç Kremi
(9, 3, 1, CAST(N'2025-01-15T18:10:00' AS DateTime)),  -- Gizem Özkan - Pantene Pro-V Şampuan

(10, 1, 1, CAST(N'2025-01-15T19:00:00' AS DateTime)), -- Emre Yılmaz - L'Oreal Elvive Şampuan
(10, 17, 1, CAST(N'2025-01-15T19:05:00' AS DateTime)),-- Emre Yılmaz - Wahl Professional Clipper

(11, 2, 1, CAST(N'2025-01-15T20:00:00' AS DateTime)), -- Pınar Koç - Schwarzkopf BC Şampuan
(11, 6, 1, CAST(N'2025-01-15T20:05:00' AS DateTime)), -- Pınar Koç - Schwarzkopf BC Şampuan
(11, 7, 1, CAST(N'2025-01-15T20:10:00' AS DateTime)), -- Pınar Koç - Schwarzkopf Igora Royal Boya
(11, 8, 1, CAST(N'2025-01-15T20:15:00' AS DateTime)), -- Pınar Koç - L'Oreal Majirel Boya
(11, 9, 1, CAST(N'2025-01-15T20:20:00' AS DateTime)), -- Pınar Koç - Wella Blondor Highlight Powder

-- Ankara Şube Müşterileri
(12, 1, 1, CAST(N'2025-01-15T21:00:00' AS DateTime)), -- Canan Demir - L'Oreal Elvive Şampuan
(12, 4, 1, CAST(N'2025-01-15T21:05:00' AS DateTime)), -- Canan Demir - L'Oreal Elvive Saç Kremi
(12, 5, 1, CAST(N'2025-01-15T21:10:00' AS DateTime)), -- Canan Demir - Moroccanoil Treatment

(13, 2, 1, CAST(N'2025-01-15T22:00:00' AS DateTime)), -- Özlem Yıldız - Schwarzkopf BC Şampuan
(13, 6, 1, CAST(N'2025-01-15T22:05:00' AS DateTime)), -- Özlem Yıldız - Schwarzkopf BC Şampuan

(14, 1, 1, CAST(N'2025-01-15T23:00:00' AS DateTime)), -- Ahmet Kaya - L'Oreal Elvive Şampuan
(14, 3, 1, CAST(N'2025-01-15T23:05:00' AS DateTime)), -- Ahmet Kaya - Pantene Pro-V Şampuan

-- Üsküdar Mahalle Kuaförü Müşterileri
(15, 1, 1, CAST(N'2025-01-16T08:00:00' AS DateTime)), -- Sevim Öztürk - L'Oreal Elvive Şampuan
(15, 4, 1, CAST(N'2025-01-16T08:05:00' AS DateTime)), -- Sevim Öztürk - L'Oreal Elvive Saç Kremi

(16, 1, 1, CAST(N'2025-01-16T09:00:00' AS DateTime)), -- Mehmet Çelik - L'Oreal Elvive Şampuan
(16, 3, 1, CAST(N'2025-01-16T09:05:00' AS DateTime)), -- Mehmet Çelik - Pantene Pro-V Şampuan
(16, 7, 1, CAST(N'2025-01-16T09:10:00' AS DateTime)), -- Mehmet Çelik - Schwarzkopf Igora Royal Boya

(17, 2, 1, CAST(N'2025-01-16T10:00:00' AS DateTime)), -- Ayşe Şahin - Schwarzkopf BC Şampuan
(17, 6, 1, CAST(N'2025-01-16T10:05:00' AS DateTime)), -- Ayşe Şahin - Schwarzkopf BC Şampuan
(17, 7, 1, CAST(N'2025-01-16T10:10:00' AS DateTime)), -- Ayşe Şahin - Schwarzkopf Igora Royal Boya

-- Yeni Müşteriler
(19, 1, 1, CAST(N'2025-01-16T11:00:00' AS DateTime)), -- Zeynep Demir - L'Oreal Elvive Şampuan
(19, 4, 1, CAST(N'2025-01-16T11:05:00' AS DateTime)), -- Zeynep Demir - L'Oreal Elvive Saç Kremi
(19, 3, 1, CAST(N'2025-01-16T11:10:00' AS DateTime)), -- Zeynep Demir - Pantene Pro-V Şampuan

(20, 1, 1, CAST(N'2025-01-16T12:00:00' AS DateTime)), -- Berkay Öztürk - L'Oreal Elvive Şampuan
(20, 3, 1, CAST(N'2025-01-16T12:05:00' AS DateTime)), -- Berkay Öztürk - Pantene Pro-V Şampuan

-- Büyük Sepetler
(1, 6, 2, CAST(N'2025-01-16T13:00:00' AS DateTime)),  -- Ayşe Yılmaz - Schwarzkopf BC Şampuan
(1, 7, 1, CAST(N'2025-01-16T13:05:00' AS DateTime)),  -- Ayşe Yılmaz - Schwarzkopf Igora Royal Boya
(1, 8, 1, CAST(N'2025-01-16T13:10:00' AS DateTime)),  -- Ayşe Yılmaz - L'Oreal Majirel Boya
(1, 9, 1, CAST(N'2025-01-16T13:15:00' AS DateTime)),  -- Ayşe Yılmaz - Wella Blondor Highlight Powder
(1, 10, 1, CAST(N'2025-01-16T13:20:00' AS DateTime)), -- Ayşe Yılmaz - La Mer The Moisturizing Cream
(1, 11, 1, CAST(N'2025-01-16T13:25:00' AS DateTime)), -- Ayşe Yılmaz - Estée Lauder Advanced Night Repair

(3, 2, 1, CAST(N'2025-01-16T14:00:00' AS DateTime)),  -- Zeynep Kaya - Schwarzkopf BC Şampuan
(3, 6, 1, CAST(N'2025-01-16T14:05:00' AS DateTime)),  -- Zeynep Kaya - Schwarzkopf BC Şampuan
(3, 7, 1, CAST(N'2025-01-16T14:10:00' AS DateTime)),  -- Zeynep Kaya - Schwarzkopf Igora Royal Boya
(3, 8, 1, CAST(N'2025-01-16T14:15:00' AS DateTime)),  -- Zeynep Kaya - L'Oreal Majirel Boya
(3, 9, 1, CAST(N'2025-01-16T14:20:00' AS DateTime)),  -- Zeynep Kaya - Wella Blondor Highlight Powder
(3, 10, 1, CAST(N'2025-01-16T14:25:00' AS DateTime)), -- Zeynep Kaya - La Mer The Moisturizing Cream
(3, 11, 1, CAST(N'2025-01-16T14:30:00' AS DateTime)), -- Zeynep Kaya - Estée Lauder Advanced Night Repair

-- Tek Ürünlü Sepetler
(5, 1, 3, CAST(N'2025-01-16T15:00:00' AS DateTime)),  -- Elif Çelik - L'Oreal Elvive Şampuan (3 adet)

(6, 2, 2, CAST(N'2025-01-16T16:00:00' AS DateTime)),  -- Selin Arslan - Schwarzkopf BC Şampuan (2 adet)

(8, 5, 2, CAST(N'2025-01-16T17:00:00' AS DateTime)),  -- Deniz Karaca - Moroccanoil Treatment (2 adet)

-- Makiyaj Ürünleri Sepetleri
(9, 12, 1, CAST(N'2025-01-16T18:00:00' AS DateTime)), -- Gizem Özkan - MAC Studio Fix Fluid Foundation
(9, 13, 1, CAST(N'2025-01-16T18:05:00' AS DateTime)), -- Gizem Özkan - MAC Ruby Woo Ruj

(11, 12, 1, CAST(N'2025-01-16T19:00:00' AS DateTime)), -- Pınar Koç - MAC Studio Fix Fluid Foundation
(11, 13, 2, CAST(N'2025-01-16T19:05:00' AS DateTime)), -- Pınar Koç - MAC Ruby Woo Ruj (2 adet)

-- Profesyonel Aletler Sepetleri
(4, 17, 1, CAST(N'2025-01-16T20:00:00' AS DateTime)),  -- Mehmet Öztürk - Wahl Professional Clipper
(4, 18, 1, CAST(N'2025-01-16T20:05:00' AS DateTime)),  -- Mehmet Öztürk - Babyliss Pro Fön Makinesi

(7, 17, 1, CAST(N'2025-01-16T21:00:00' AS DateTime)),  -- Berkay Şahin - Wahl Professional Clipper
(7, 18, 1, CAST(N'2025-01-16T21:05:00' AS DateTime)),  -- Berkay Şahin - Babyliss Pro Fön Makinesi

-- Lüks Ürünler Sepetleri
(1, 10, 1, CAST(N'2025-01-16T22:00:00' AS DateTime)),  -- Ayşe Yılmaz - La Mer The Moisturizing Cream
(1, 11, 1, CAST(N'2025-01-16T22:05:00' AS DateTime)),  -- Ayşe Yılmaz - Estée Lauder Advanced Night Repair

(3, 10, 1, CAST(N'2025-01-16T23:00:00' AS DateTime)),  -- Zeynep Kaya - La Mer The Moisturizing Cream
(3, 11, 1, CAST(N'2025-01-16T23:05:00' AS DateTime))   -- Zeynep Kaya - Estée Lauder Advanced Night Repair

GO

SET IDENTITY_INSERT [dbo].[MusteriSepeti] OFF
GO

PRINT 'Müşteri Sepeti tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
