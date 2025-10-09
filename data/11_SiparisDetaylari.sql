-- Sipariş Detayları Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[SiparisDetaylari]
GO

-- Sipariş detayı verilerini ekle
SET IDENTITY_INSERT [dbo].[SiparisDetaylari] ON
GO

INSERT INTO [dbo].[SiparisDetaylari] (
    [DetayId], [SiparisId], [UrunId], [Miktar], [BirimFiyat]
) VALUES
-- Sipariş 1 - Ayşe Yılmaz
(1, 1, 2, 35.00),  -- L'Oreal Elvive Şampuan
(1, 4, 1, 32.00),  -- L'Oreal Elvive Saç Kremi
(1, 5, 1, 150.00), -- Moroccanoil Treatment

-- Sipariş 2 - Ayşe Yılmaz
(2, 6, 1, 45.00),  -- Schwarzkopf BC Şampuan
(2, 7, 1, 70.00),  -- Schwarzkopf Igora Royal Boya
(2, 8, 1, 75.00),  -- L'Oreal Majirel Boya
(2, 9, 1, 100.00), -- Wella Blondor Highlight Powder

-- Sipariş 3 - Fatma Demir
(3, 1, 1, 35.00),  -- L'Oreal Elvive Şampuan
(3, 4, 1, 32.00),  -- L'Oreal Elvive Saç Kremi
(3, 3, 1, 30.00),  -- Pantene Pro-V Şampuan

-- Sipariş 4 - Zeynep Kaya
(4, 5, 1, 150.00), -- Moroccanoil Treatment
(4, 9, 1, 100.00), -- Wella Blondor Highlight Powder
(4, 10, 1, 120.00),-- La Mer The Moisturizing Cream
(4, 11, 1, 380.00),-- Estée Lauder Advanced Night Repair

-- Sipariş 5 - Mehmet Öztürk
(5, 1, 1, 35.00),  -- L'Oreal Elvive Şampuan
(5, 17, 1, 380.00),-- Wahl Professional Clipper

-- Sipariş 6 - Elif Çelik
(6, 2, 1, 45.00),  -- Schwarzkopf BC Şampuan
(6, 6, 1, 45.00),  -- Schwarzkopf BC Şampuan
(6, 7, 1, 70.00),  -- Schwarzkopf Igora Royal Boya
(6, 8, 1, 75.00),  -- L'Oreal Majirel Boya

-- Sipariş 7 - Selin Arslan
(7, 1, 1, 35.00),  -- L'Oreal Elvive Şampuan
(7, 4, 1, 32.00),  -- L'Oreal Elvive Saç Kremi
(7, 5, 1, 150.00), -- Moroccanoil Treatment

-- Sipariş 8 - Berkay Şahin
(8, 1, 1, 35.00),  -- L'Oreal Elvive Şampuan
(8, 3, 1, 30.00),  -- Pantene Pro-V Şampuan
(8, 18, 1, 320.00),-- Babyliss Pro Fön Makinesi

-- Sipariş 9 - Deniz Karaca
(9, 2, 1, 45.00),  -- Schwarzkopf BC Şampuan
(9, 6, 1, 45.00),  -- Schwarzkopf BC Şampuan
(9, 7, 1, 70.00),  -- Schwarzkopf Igora Royal Boya
(9, 8, 1, 75.00),  -- L'Oreal Majirel Boya
(9, 9, 1, 100.00), -- Wella Blondor Highlight Powder

-- Sipariş 10 - Gizem Özkan
(10, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(10, 4, 1, 32.00), -- L'Oreal Elvive Saç Kremi
(10, 3, 1, 30.00), -- Pantene Pro-V Şampuan

-- Sipariş 11 - Emre Yılmaz
(11, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(11, 17, 1, 380.00),-- Wahl Professional Clipper

-- Sipariş 12 - Pınar Koç
(12, 2, 1, 45.00), -- Schwarzkopf BC Şampuan
(12, 6, 1, 45.00), -- Schwarzkopf BC Şampuan
(12, 7, 1, 70.00), -- Schwarzkopf Igora Royal Boya
(12, 8, 1, 75.00), -- L'Oreal Majirel Boya
(12, 9, 1, 100.00),-- Wella Blondor Highlight Powder

-- Sipariş 13 - Canan Demir
(13, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(13, 4, 1, 32.00), -- L'Oreal Elvive Saç Kremi
(13, 5, 1, 150.00),-- Moroccanoil Treatment

-- Sipariş 14 - Özlem Yıldız
(14, 2, 1, 45.00), -- Schwarzkopf BC Şampuan
(14, 6, 1, 45.00), -- Schwarzkopf BC Şampuan

-- Sipariş 15 - Ahmet Kaya
(15, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(15, 3, 1, 30.00), -- Pantene Pro-V Şampuan

-- Sipariş 16 - Sevim Öztürk
(16, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(16, 4, 1, 32.00), -- L'Oreal Elvive Saç Kremi

-- Sipariş 17 - Mehmet Çelik
(17, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(17, 3, 1, 30.00), -- Pantene Pro-V Şampuan
(17, 7, 1, 70.00), -- Schwarzkopf Igora Royal Boya

-- Sipariş 18 - Ayşe Şahin
(18, 2, 1, 45.00), -- Schwarzkopf BC Şampuan
(18, 6, 1, 45.00), -- Schwarzkopf BC Şampuan
(18, 7, 1, 70.00), -- Schwarzkopf Igora Royal Boya
(18, 8, 1, 75.00), -- L'Oreal Majirel Boya
(18, 9, 1, 100.00),-- Wella Blondor Highlight Powder
(18, 10, 1, 120.00),-- La Mer The Moisturizing Cream
(18, 11, 1, 380.00),-- Estée Lauder Advanced Night Repair

-- Sipariş 19 - Zeynep Kaya
(19, 5, 1, 150.00),-- Moroccanoil Treatment
(19, 9, 1, 100.00),-- Wella Blondor Highlight Powder
(19, 10, 1, 120.00),-- La Mer The Moisturizing Cream
(19, 11, 1, 380.00),-- Estée Lauder Advanced Night Repair

-- Sipariş 20 - Zeynep Demir (Yeni Müşteri)
(20, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(20, 4, 1, 32.00), -- L'Oreal Elvive Saç Kremi

-- Sipariş 21 - Berkay Öztürk (Yeni Müşteri)
(21, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(21, 3, 1, 30.00), -- Pantene Pro-V Şampuan

-- İptal Edilen Sipariş Detayları
(22, 2, 1, 45.00), -- Schwarzkopf BC Şampuan
(22, 6, 1, 45.00), -- Schwarzkopf BC Şampuan
(22, 7, 1, 70.00), -- Schwarzkopf Igora Royal Boya
(22, 8, 1, 75.00), -- L'Oreal Majirel Boya

-- Yeni Sipariş Detayları
(23, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(23, 4, 1, 32.00), -- L'Oreal Elvive Saç Kremi
(23, 3, 1, 30.00), -- Pantene Pro-V Şampuan

(24, 1, 1, 35.00), -- L'Oreal Elvive Şampuan
(24, 3, 1, 30.00), -- Pantene Pro-V Şampuan

GO

SET IDENTITY_INSERT [dbo].[SiparisDetaylari] OFF
GO

PRINT 'Sipariş Detayları tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
