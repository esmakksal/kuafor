-- Randevular Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Randevular]
GO

-- Randevu verilerini ekle
SET IDENTITY_INSERT [dbo].[Randevular] ON
GO

INSERT INTO [dbo].[Randevular] (
    [RandevuId], [IsletmeId], [MusteriId], [KuaforId], [HizmetId], [RandevuTarihi], [RandevuSaati], [BitisSaati], 
    [Durum], [IptalNedeni], [Fiyat], [IndirimTutari], [ToplamTutar], [OdemeDurumu], [OdemeYontemi], 
    [Notlar], [MusteriNotu], [KuaforNotu], [SmsGonderildi], [EmailGonderildi], [HatirlatmaTarihi], 
    [OnlineRandevuMu], [OnayKodu], [KayitTarihi], [SonGuncelleme], [KaydedenKullanici]
) VALUES
-- Ana Salon Randevuları (IsletmeId = 1)
(1, 1, 3, 1, CAST(N'2025-01-10' AS Date), CAST(N'14:00:00' AS Time), CAST(N'14:45:00' AS Time), 
 N'Tamamlandi', NULL, 150.00, 0.00, 150.00, N'Odendi', N'Nakit', 
 N'Highlight yapıldı', N'Saçlarım çok güzel oldu', N'Müşteri memnun kaldı', 1, 1, 
 CAST(N'2025-01-09T18:00:00' AS DateTime), 1, N'ABC123', 
 CAST(N'2025-01-08T10:00:00' AS DateTime), CAST(N'2025-01-10T14:45:00' AS DateTime), 2),

(1, 2, 4, 3, CAST(N'2025-01-12' AS Date), CAST(N'16:30:00' AS Time), CAST(N'18:30:00' AS Time), 
 N'Tamamlandi', NULL, 300.00, 50.00, 250.00, N'Odendi', N'KrediKarti', 
 N'Saç boyama yapıldı', N'Renk çok güzel oldu', N'İyi sonuç alındı', 1, 1, 
 CAST(N'2025-01-11T18:00:00' AS DateTime), 1, N'DEF456', 
 CAST(N'2025-01-10T14:30:00' AS DateTime), CAST(N'2025-01-12T18:30:00' AS DateTime), 2),

(1, 3, 5, 4, CAST(N'2025-01-14' AS Date), CAST(N'11:00:00' AS Time), CAST(N'13:30:00' AS Time), 
 N'Tamamlandi', NULL, 400.00, 50.00, 350.00, N'Odendi', N'Nakit', 
 N'Highlight yapıldı', N'Çok memnun kaldım', N'Müşteri çok memnun', 1, 1, 
 CAST(N'2025-01-13T18:00:00' AS DateTime), 1, N'GHI789', 
 CAST(N'2025-01-12T16:00:00' AS DateTime), CAST(N'2025-01-14T13:30:00' AS DateTime), 2),

(1, 4, 6, 2, CAST(N'2025-01-08' AS Date), CAST(N'09:30:00' AS Time), CAST(N'10:00:00' AS Time), 
 N'Tamamlandi', NULL, 80.00, 0.00, 80.00, N'Odendi', N'Nakit', 
 N'Erkek saç kesimi', N'Güzel kesim', N'Standart kesim', 1, 1, 
 CAST(N'2025-01-07T18:00:00' AS DateTime), 0, N'JKL012', 
 CAST(N'2025-01-06T11:00:00' AS DateTime), CAST(N'2025-01-08T10:00:00' AS DateTime), 2),

(1, 5, 3, 8, CAST(N'2025-01-13' AS Date), CAST(N'15:00:00' AS Time), CAST(N'16:30:00' AS Time), 
 N'Tamamlandi', NULL, 200.00, 20.00, 180.00, N'Odendi', N'KrediKarti', 
 N'Makyaj yapıldı', N'Çok güzel oldu', N'Özel gün makyajı', 1, 1, 
 CAST(N'2025-01-12T18:00:00' AS DateTime), 1, N'MNO345', 
 CAST(N'2025-01-11T15:30:00' AS DateTime), CAST(N'2025-01-13T16:30:00' AS DateTime), 2),

-- Gelecek Randevular
(1, 1, 4, 1, CAST(N'2025-01-20' AS Date), CAST(N'14:00:00' AS Time), CAST(N'14:45:00' AS Time), 
 N'Onaylandi', NULL, 150.00, 0.00, 150.00, N'Beklemede', N'Nakit', 
 N'Kadın saç kesimi', N'Saçlarımı kısaltmak istiyorum', NULL, 1, 1, 
 CAST(N'2025-01-19T18:00:00' AS DateTime), 1, N'PQR678', 
 CAST(N'2025-01-15T10:00:00' AS DateTime), CAST(N'2025-01-15T10:00:00' AS DateTime), 2),

(1, 2, 5, 6, CAST(N'2025-01-22' AS Date), CAST(N'10:00:00' AS Time), CAST(N'12:00:00' AS Time), 
 N'Onaylandi', NULL, 500.00, 50.00, 450.00, N'Beklemede', N'KrediKarti', 
 N'Keratin bakımı', N'Keratin yaptırmak istiyorum', NULL, 1, 1, 
 CAST(N'2025-01-21T18:00:00' AS DateTime), 1, N'STU901', 
 CAST(N'2025-01-15T11:00:00' AS DateTime), CAST(N'2025-01-15T11:00:00' AS DateTime), 2),

-- İptal Edilen Randevular
(1, 3, 3, 1, CAST(N'2025-01-16' AS Date), CAST(N'16:00:00' AS Time), CAST(N'16:45:00' AS Time), 
 N'Iptal', N'Müşteri iptal etti', 150.00, 0.00, 0.00, N'Iptal', N'Nakit', 
 N'Kadın saç kesimi', N'Randevumu iptal etmek zorundayım', N'Müşteri iptal etti', 1, 1, 
 CAST(N'2025-01-15T18:00:00' AS DateTime), 1, N'VWX234', 
 CAST(N'2025-01-14T16:00:00' AS DateTime), CAST(N'2025-01-16T09:00:00' AS DateTime), 2),

-- Beşiktaş Şube Randevuları (IsletmeId = 2)
(2, 6, 9, 11, CAST(N'2025-01-11' AS Date), CAST(N'13:30:00' AS Time), CAST(N'14:15:00' AS Time), 
 N'Tamamlandi', NULL, 160.00, 0.00, 160.00, N'Odendi', N'Nakit', 
 N'Kadın saç kesimi', N'Çok güzel oldu', N'Müşteri memnun', 1, 1, 
 CAST(N'2025-01-10T18:00:00' AS DateTime), 1, N'YZA567', 
 CAST(N'2025-01-09T14:30:00' AS DateTime), CAST(N'2025-01-11T14:15:00' AS DateTime), 8),

(2, 7, 10, 12, CAST(N'2025-01-09' AS Date), CAST(N'10:00:00' AS Time), CAST(N'10:30:00' AS Time), 
 N'Tamamlandi', NULL, 90.00, 0.00, 90.00, N'Odendi', N'Nakit', 
 N'Erkek saç kesimi', N'Güzel kesim', N'Standart kesim', 1, 1, 
 CAST(N'2025-01-08T18:00:00' AS DateTime), 0, N'BCD890', 
 CAST(N'2025-01-07T11:00:00' AS DateTime), CAST(N'2025-01-09T10:30:00' AS DateTime), 8),

(2, 8, 9, 13, CAST(N'2025-01-15' AS Date), CAST(N'12:00:00' AS Time), CAST(N'14:00:00' AS Time), 
 N'Tamamlandi', NULL, 320.00, 50.00, 270.00, N'Odendi', N'KrediKarti', 
 N'Saç boyama', N'Renk çok güzel', N'İyi sonuç', 1, 1, 
 CAST(N'2025-01-14T18:00:00' AS DateTime), 1, N'EFG123', 
 CAST(N'2025-01-13T15:00:00' AS DateTime), CAST(N'2025-01-15T14:00:00' AS DateTime), 8),

-- Şişli Şube Randevuları (IsletmeId = 3)
(3, 9, 11, 15, CAST(N'2025-01-12' AS Date), CAST(N'14:30:00' AS Time), CAST(N'15:15:00' AS Time), 
 N'Tamamlandi', NULL, 155.00, 0.00, 155.00, N'Odendi', N'Nakit', 
 N'Kadın saç kesimi', N'Çok memnun kaldım', N'Müşteri memnun', 1, 1, 
 CAST(N'2025-01-11T18:00:00' AS DateTime), 1, N'HIJ456', 
 CAST(N'2025-01-10T16:30:00' AS DateTime), CAST(N'2025-01-12T15:15:00' AS DateTime), 11),

(3, 10, 12, 16, CAST(N'2025-01-14' AS Date), CAST(N'11:30:00' AS Time), CAST(N'12:00:00' AS Time), 
 N'Tamamlandi', NULL, 85.00, 0.00, 85.00, N'Odendi', N'Nakit', 
 N'Erkek saç kesimi', N'Güzel kesim', N'Modern kesim', 1, 1, 
 CAST(N'2025-01-13T18:00:00' AS DateTime), 0, N'KLM789', 
 CAST(N'2025-01-12T12:00:00' AS DateTime), CAST(N'2025-01-14T12:00:00' AS DateTime), 11),

(3, 11, 11, 17, CAST(N'2025-01-13' AS Date), CAST(N'16:00:00' AS Time), CAST(N'18:00:00' AS Time), 
 N'Tamamlandi', NULL, 310.00, 50.00, 260.00, N'Odendi', N'KrediKarti', 
 N'Saç boyama', N'Renk çok güzel oldu', N'Balayage yapıldı', 1, 1, 
 CAST(N'2025-01-12T18:00:00' AS DateTime), 1, N'NOP012', 
 CAST(N'2025-01-11T17:00:00' AS DateTime), CAST(N'2025-01-13T18:00:00' AS DateTime), 11),

-- Ankara Şube Randevuları (IsletmeId = 4)
(4, 12, 13, 19, CAST(N'2025-01-11' AS Date), CAST(N'15:30:00' AS Time), CAST(N'16:15:00' AS Time), 
 N'Tamamlandi', NULL, 140.00, 0.00, 140.00, N'Odendi', N'Nakit', 
 N'Kadın saç kesimi', N'Çok güzel oldu', N'Müşteri memnun', 1, 1, 
 CAST(N'2025-01-10T18:00:00' AS DateTime), 1, N'QRS345', 
 CAST(N'2025-01-09T15:30:00' AS DateTime), CAST(N'2025-01-11T16:15:00' AS DateTime), 14),

(4, 13, 14, 20, CAST(N'2025-01-10' AS Date), CAST(N'13:00:00' AS Time), CAST(N'13:30:00' AS Time), 
 N'Tamamlandi', NULL, 75.00, 0.00, 75.00, N'Odendi', N'Nakit', 
 N'Erkek saç kesimi', N'Güzel kesim', N'Standart kesim', 1, 1, 
 CAST(N'2025-01-09T18:00:00' AS DateTime), 0, N'TUV678', 
 CAST(N'2025-01-08T13:00:00' AS DateTime), CAST(N'2025-01-10T13:30:00' AS DateTime), 14),

(4, 14, 13, 21, CAST(N'2025-01-09' AS Date), CAST(N'10:30:00' AS Time), CAST(N'12:30:00' AS Time), 
 N'Tamamlandi', NULL, 280.00, 50.00, 230.00, N'Odendi', N'KrediKarti', 
 N'Saç boyama', N'Renk çok güzel', N'İyi sonuç', 1, 1, 
 CAST(N'2025-01-08T18:00:00' AS DateTime), 1, N'WXY901', 
 CAST(N'2025-01-07T10:30:00' AS DateTime), CAST(N'2025-01-09T12:30:00' AS DateTime), 14),

-- Üsküdar Mahalle Kuaförü Randevuları (IsletmeId = 5)
(5, 15, 15, 22, CAST(N'2025-01-08' AS Date), CAST(N'14:00:00' AS Time), CAST(N'14:40:00' AS Time), 
 N'Tamamlandi', NULL, 100.00, 0.00, 100.00, N'Odendi', N'Nakit', 
 N'Kadın saç kesimi', N'Çok güzel oldu', N'Müşteri memnun', 1, 1, 
 CAST(N'2025-01-07T18:00:00' AS DateTime), 0, N'ZAB234', 
 CAST(N'2025-01-06T14:00:00' AS DateTime), CAST(N'2025-01-08T14:40:00' AS DateTime), 16),

(5, 16, 16, 23, CAST(N'2025-01-07' AS Date), CAST(N'09:30:00' AS Time), CAST(N'09:55:00' AS Time), 
 N'Tamamlandi', NULL, 60.00, 0.00, 60.00, N'Odendi', N'Nakit', 
 N'Erkek saç kesimi', N'Güzel kesim', N'Geleneksel kesim', 1, 1, 
 CAST(N'2025-01-06T18:00:00' AS DateTime), 0, N'CDE567', 
 CAST(N'2025-01-05T09:30:00' AS DateTime), CAST(N'2025-01-07T09:55:00' AS DateTime), 16),

(5, 17, 15, 24, CAST(N'2025-01-06' AS Date), CAST(N'15:30:00' AS Time), CAST(N'17:00:00' AS Time), 
 N'Tamamlandi', NULL, 200.00, 20.00, 180.00, N'Odendi', N'Nakit', 
 N'Saç boyama', N'Renk çok güzel', N'Basit boyama', 1, 1, 
 CAST(N'2025-01-05T18:00:00' AS DateTime), 0, N'FGH890', 
 CAST(N'2025-01-04T15:30:00' AS DateTime), CAST(N'2025-01-06T17:00:00' AS DateTime), 16),

-- Bekleyen Randevular
(1, 4, 6, 2, CAST(N'2025-01-18' AS Date), CAST(N'10:00:00' AS Time), CAST(N'10:30:00' AS Time), 
 N'Beklemede', NULL, 80.00, 0.00, 80.00, N'Beklemede', N'Nakit', 
 N'Erkek saç kesimi', N'Randevu almak istiyorum', NULL, 0, 0, 
 NULL, 0, N'IJK123', 
 CAST(N'2025-01-15T16:00:00' AS DateTime), CAST(N'2025-01-15T16:00:00' AS DateTime), 2),

(2, 6, 9, 11, CAST(N'2025-01-19' AS Date), CAST(N'15:00:00' AS Time), CAST(N'15:45:00' AS Time), 
 N'Beklemede', NULL, 160.00, 0.00, 160.00, N'Beklemede', N'Nakit', 
 N'Kadın saç kesimi', N'Saçlarımı kısaltmak istiyorum', NULL, 0, 0, 
 NULL, 1, N'LMN456', 
 CAST(N'2025-01-15T17:00:00' AS DateTime), CAST(N'2025-01-15T17:00:00' AS DateTime), 8),

-- Gelmedi Randevular
(1, 5, 3, 1, CAST(N'2025-01-17' AS Date), CAST(N'16:00:00' AS Time), CAST(N'16:45:00' AS Time), 
 N'Gelmedi', N'Müşteri gelmedi', 150.00, 0.00, 0.00, N'Iptal', N'Nakit', 
 N'Kadın saç kesimi', N'Gelmeyeceğim', N'Müşteri gelmedi', 1, 1, 
 CAST(N'2025-01-16T18:00:00' AS DateTime), 1, N'OPQ789', 
 CAST(N'2025-01-15T16:00:00' AS DateTime), CAST(N'2025-01-17T16:45:00' AS DateTime), 2)

GO

SET IDENTITY_INSERT [dbo].[Randevular] OFF
GO

PRINT 'Randevular tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
