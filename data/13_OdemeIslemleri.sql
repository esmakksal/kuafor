-- Ödeme İşlemleri Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[OdemeIslemleri]
GO

-- Ödeme işlemi verilerini ekle
SET IDENTITY_INSERT [dbo].[OdemeIslemleri] ON
GO

INSERT INTO [dbo].[OdemeIslemleri] (
    [OdemeId], [SiparisId], [OdemeTutari], [OdemeYontemi], [OdemeTarihi], [IslemNo], [Durum]
) VALUES
-- Başarılı Ödemeler
(1, 195.00, N'KrediKarti', CAST(N'2025-01-05T14:35:00' AS DateTime), N'CC123456789', N'Basarili'),
(2, 320.00, N'KrediKarti', CAST(N'2025-01-12T16:50:00' AS DateTime), N'CC987654321', N'Basarili'),
(3, 150.00, N'Nakit', CAST(N'2025-01-08T11:25:00' AS DateTime), N'CASH001', N'Basarili'),
(4, 450.00, N'KrediKarti', CAST(N'2025-01-10T13:20:00' AS DateTime), N'CC456789123', N'Basarili'),
(5, 85.00, N'Nakit', CAST(N'2025-01-06T09:35:00' AS DateTime), N'CASH002', N'Basarili'),
(6, 280.00, N'KrediKarti', CAST(N'2025-01-14T15:05:00' AS DateTime), N'CC789123456', N'Basarili'),
(7, 220.00, N'KrediKarti', CAST(N'2025-01-09T12:50:00' AS DateTime), N'CC321654987', N'Basarili'),
(8, 95.00, N'Nakit', CAST(N'2025-01-11T10:35:00' AS DateTime), N'CASH003', N'Basarili'),
(9, 380.00, N'KrediKarti', CAST(N'2025-01-13T17:25:00' AS DateTime), N'CC654987321', N'Basarili'),
(10, 165.00, N'Nakit', CAST(N'2025-01-07T14:05:00' AS DateTime), N'CASH004', N'Basarili'),
(11, 110.00, N'Nakit', CAST(N'2025-01-12T11:50:00' AS DateTime), N'CASH005', N'Basarili'),
(12, 420.00, N'KrediKarti', CAST(N'2025-01-15T16:35:00' AS DateTime), N'CC987321654', N'Basarili'),
(13, 180.00, N'Nakit', CAST(N'2025-01-08T13:25:00' AS DateTime), N'CASH006', N'Basarili'),
(14, 125.00, N'Nakit', CAST(N'2025-01-11T15:50:00' AS DateTime), N'CASH007', N'Basarili'),
(15, 90.00, N'Nakit', CAST(N'2025-01-14T12:35:00' AS DateTime), N'CASH008', N'Basarili'),
(16, 75.00, N'Nakit', CAST(N'2025-01-05T16:05:00' AS DateTime), N'CASH009', N'Basarili'),
(17, 55.00, N'Nakit', CAST(N'2025-01-09T10:20:00' AS DateTime), N'CASH010', N'Basarili'),
(18, 120.00, N'Nakit', CAST(N'2025-01-13T14:50:00' AS DateTime), N'CASH011', N'Basarili'),

-- Bekleyen Ödemeler
(19, 850.00, N'KrediKarti', NULL, N'CC147258369', N'Beklemede'),
(20, 650.00, N'KrediKarti', NULL, N'CC369258147', N'Beklemede'),
(21, 95.00, N'Nakit', NULL, N'CASH012', N'Beklemede'),
(22, 75.00, N'Nakit', NULL, N'CASH013', N'Beklemede'),

-- İptal Edilen Ödemeler
(23, 200.00, N'KrediKarti', CAST(N'2025-01-03T14:05:00' AS DateTime), N'CC741852963', N'Iptal'),

-- Başarısız Ödemeler
(24, 150.00, N'KrediKarti', CAST(N'2025-01-15T20:05:00' AS DateTime), N'CC963852741', N'Basarisiz'),
(25, 200.00, N'KrediKarti', CAST(N'2025-01-15T21:20:00' AS DateTime), N'CC852741963', N'Basarisiz'),

-- İade Edilen Ödemeler
(26, 100.00, N'KrediKarti', CAST(N'2025-01-10T10:00:00' AS DateTime), N'CC159753486', N'Iade'),
(27, 75.00, N'Nakit', CAST(N'2025-01-12T15:00:00' AS DateTime), N'CASH014', N'Iade'),

-- Kısmi Ödemeler
(28, 300.00, N'KrediKarti', CAST(N'2025-01-14T16:00:00' AS DateTime), N'CC486159753', N'Kismi'),
(29, 200.00, N'Nakit', CAST(N'2025-01-15T17:00:00' AS DateTime), N'CASH015', N'Kismi'),

-- Taksitli Ödemeler
(30, 150.00, N'Taksitli', CAST(N'2025-01-08T14:00:00' AS DateTime), N'INST001', N'Basarili'),
(31, 150.00, N'Taksitli', CAST(N'2025-02-08T14:00:00' AS DateTime), N'INST002', N'Beklemede'),
(32, 150.00, N'Taksitli', CAST(N'2025-03-08T14:00:00' AS DateTime), N'INST003', N'Beklemede'),

-- Online Ödemeler
(33, 250.00, N'Online', CAST(N'2025-01-12T18:00:00' AS DateTime), N'ONL001', N'Basarili'),
(34, 180.00, N'Online', CAST(N'2025-01-14T19:00:00' AS DateTime), N'ONL002', N'Basarili'),

-- Mobil Ödemeler
(35, 95.00, N'Mobil', CAST(N'2025-01-15T20:00:00' AS DateTime), N'MOB001', N'Basarili'),
(36, 120.00, N'Mobil', CAST(N'2025-01-15T21:00:00' AS DateTime), N'MOB002', N'Basarili'),

-- Havale/EFT Ödemeleri
(37, 500.00, N'Havale', CAST(N'2025-01-10T09:00:00' AS DateTime), N'TRF001', N'Basarili'),
(38, 350.00, N'EFT', CAST(N'2025-01-12T10:00:00' AS DateTime), N'EFT001', N'Basarili'),

-- Çek Ödemeleri
(39, 200.00, N'Cek', CAST(N'2025-01-08T16:00:00' AS DateTime), N'CHK001', N'Basarili'),
(40, 150.00, N'Cek', CAST(N'2025-01-11T17:00:00' AS DateTime), N'CHK002', N'Beklemede'),

-- Büyük Tutarlı Ödemeler
(41, 1200.00, N'KrediKarti', CAST(N'2025-01-15T18:00:00' AS DateTime), N'CC753159486', N'Basarili'),
(42, 950.00, N'KrediKarti', CAST(N'2025-01-15T19:00:00' AS DateTime), N'CC486753159', N'Basarili'),

-- Küçük Tutarlı Ödemeler
(43, 25.00, N'Nakit', CAST(N'2025-01-16T08:00:00' AS DateTime), N'CASH016', N'Basarili'),
(44, 35.00, N'Nakit', CAST(N'2025-01-16T09:00:00' AS DateTime), N'CASH017', N'Basarili'),
(45, 45.00, N'Nakit', CAST(N'2025-01-16T10:00:00' AS DateTime), N'CASH018', N'Basarili'),

-- Geç Ödemeler
(46, 180.00, N'KrediKarti', CAST(N'2025-01-17T10:00:00' AS DateTime), N'CC159486753', N'Gec'),
(47, 220.00, N'Nakit', CAST(N'2025-01-17T11:00:00' AS DateTime), N'CASH019', N'Gec'),

-- Erken Ödemeler
(48, 300.00, N'KrediKarti', CAST(N'2025-01-05T08:00:00' AS DateTime), N'CC753486159', N'Erken'),
(49, 250.00, N'Nakit', CAST(N'2025-01-06T09:00:00' AS DateTime), N'CASH020', N'Erken'),

-- Toplu Ödemeler
(50, 500.00, N'KrediKarti', CAST(N'2025-01-15T22:00:00' AS DateTime), N'CC486159753', N'Toplu'),
(51, 400.00, N'Nakit', CAST(N'2025-01-15T23:00:00' AS DateTime), N'CASH021', N'Toplu')

GO

SET IDENTITY_INSERT [dbo].[OdemeIslemleri] OFF
GO

PRINT 'Ödeme İşlemleri tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
