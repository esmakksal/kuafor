-- Siparişler Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Siparisler]
GO

-- Sipariş verilerini ekle
SET IDENTITY_INSERT [dbo].[Siparisler] ON
GO

INSERT INTO [dbo].[Siparisler] (
    [SiparisId], [MusteriId], [SiparisTarihi], [ToplamTutar], [KargoAdresi], [Durum], [OdemeYontemi], 
    [KargoFirmasÄ±], [TakipNo]
) VALUES
-- Ana Salon Müşterilerinin Siparişleri
(1, CAST(N'2025-01-05T14:30:00' AS DateTime), 195.00, 
 N'Atatürk Mahallesi, Cumhuriyet Caddesi No:45, Kadıköy/İstanbul', N'TeslimEdildi', N'KrediKarti', 
 N'Aras Kargo', N'AR123456789'),

(1, CAST(N'2025-01-12T16:45:00' AS DateTime), 320.00, 
 N'Atatürk Mahallesi, Cumhuriyet Caddesi No:45, Kadıköy/İstanbul', N'Kargoda', N'KrediKarti', 
 N'MNG Kargo', N'MN987654321'),

(2, CAST(N'2025-01-08T11:20:00' AS DateTime), 150.00, 
 N'Moda Mahallesi, Bağdat Caddesi No:123, Kadıköy/İstanbul', N'TeslimEdildi', N'Nakit', 
 N'Yurtiçi Kargo', N'YT456789123'),

(3, CAST(N'2025-01-10T13:15:00' AS DateTime), 450.00, 
 N'Fenerbahçe Mahallesi, Fenerbahçe Caddesi No:67, Kadıköy/İstanbul', N'Hazirlaniyor', N'KrediKarti', 
 N'Aras Kargo', N'AR789123456'),

(4, CAST(N'2025-01-06T09:30:00' AS DateTime), 85.00, 
 N'Kozyatağı Mahallesi, Kozyatağı Caddesi No:89, Kadıköy/İstanbul', N'TeslimEdildi', N'Nakit', 
 N'MNG Kargo', N'MN321654987'),

(5, CAST(N'2025-01-14T15:00:00' AS DateTime), 280.00, 
 N'Bostancı Mahallesi, Bostancı Caddesi No:156, Kadıköy/İstanbul', N'Kargoda', N'KrediKarti', 
 N'Yurtiçi Kargo', N'YT654987321'),

-- Beşiktaş Şube Müşterilerinin Siparişleri
(6, CAST(N'2025-01-09T12:45:00' AS DateTime), 220.00, 
 N'Etiler Mahallesi, Etiler Caddesi No:234, Beşiktaş/İstanbul', N'TeslimEdildi', N'KrediKarti', 
 N'Aras Kargo', N'AR147258369'),

(7, CAST(N'2025-01-11T10:30:00' AS DateTime), 95.00, 
 N'Levent Mahallesi, Levent Caddesi No:345, Beşiktaş/İstanbul', N'Hazirlaniyor', N'Nakit', 
 N'MNG Kargo', N'MN369258147'),

(8, CAST(N'2025-01-13T17:20:00' AS DateTime), 380.00, 
 N'Ortaköy Mahallesi, Ortaköy Caddesi No:456, Beşiktaş/İstanbul', N'Kargoda', N'KrediKarti', 
 N'Yurtiçi Kargo', N'YT741852963'),

-- Şişli Şube Müşterilerinin Siparişleri
(9, CAST(N'2025-01-07T14:00:00' AS DateTime), 165.00, 
 N'Mecidiyeköy Mahallesi, Mecidiyeköy Caddesi No:567, Şişli/İstanbul', N'TeslimEdildi', N'Nakit', 
 N'Aras Kargo', N'AR963852741'),

(10, CAST(N'2025-01-12T11:45:00' AS DateTime), 110.00, 
 N'Nişantaşı Mahallesi, Nişantaşı Caddesi No:678, Şişli/İstanbul', N'Hazirlaniyor', N'Nakit', 
 N'MNG Kargo', N'MN852741963'),

(11, CAST(N'2025-01-15T16:30:00' AS DateTime), 420.00, 
 N'Maslak Mahallesi, Maslak Caddesi No:789, Şişli/İstanbul', N'Kargoda', N'KrediKarti', 
 N'Yurtiçi Kargo', N'YT159753486'),

-- Ankara Şube Müşterilerinin Siparişleri
(12, CAST(N'2025-01-08T13:20:00' AS DateTime), 180.00, 
 N'Kızılay Mahallesi, Atatürk Bulvarı No:890, Çankaya/Ankara', N'TeslimEdildi', N'Nakit', 
 N'Aras Kargo', N'AR486159753'),

(13, CAST(N'2025-01-11T15:45:00' AS DateTime), 125.00, 
 N'Çankaya Mahallesi, Çankaya Caddesi No:901, Çankaya/Ankara', N'Hazirlaniyor', N'Nakit', 
 N'MNG Kargo', N'MN753486159'),

(14, CAST(N'2025-01-14T12:30:00' AS DateTime), 90.00, 
 N'Kızılay Mahallesi, Sakarya Caddesi No:012, Çankaya/Ankara', N'Kargoda', N'Nakit', 
 N'Yurtiçi Kargo', N'YT357159486'),

-- Üsküdar Mahalle Kuaförü Müşterilerinin Siparişleri
(15, CAST(N'2025-01-05T16:00:00' AS DateTime), 75.00, 
 N'Cumhuriyet Mahallesi, İstiklal Sokak No:123, Üsküdar/İstanbul', N'TeslimEdildi', N'Nakit', 
 N'Aras Kargo', N'AR159357486'),

(16, CAST(N'2025-01-09T10:15:00' AS DateTime), 55.00, 
 N'Cumhuriyet Mahallesi, Cumhuriyet Caddesi No:234, Üsküdar/İstanbul', N'Hazirlaniyor', N'Nakit', 
 N'MNG Kargo', N'MN486159357'),

(17, CAST(N'2025-01-13T14:45:00' AS DateTime), 120.00, 
 N'Cumhuriyet Mahallesi, Atatürk Sokak No:345, Üsküdar/İstanbul', N'Kargoda', N'Nakit', 
 N'Yurtiçi Kargo', N'YT357486159'),

-- Büyük Siparişler
(1, CAST(N'2025-01-15T18:00:00' AS DateTime), 850.00, 
 N'Atatürk Mahallesi, Cumhuriyet Caddesi No:45, Kadıköy/İstanbul', N'Hazirlaniyor', N'KrediKarti', 
 N'Aras Kargo', N'AR753159486'),

(3, CAST(N'2025-01-15T19:30:00' AS DateTime), 650.00, 
 N'Fenerbahçe Mahallesi, Fenerbahçe Caddesi No:67, Kadıköy/İstanbul', N'Hazirlaniyor', N'KrediKarti', 
 N'MNG Kargo', N'MN486753159'),

-- İptal Edilen Siparişler
(2, CAST(N'2025-01-03T14:00:00' AS DateTime), 200.00, 
 N'Moda Mahallesi, Bağdat Caddesi No:123, Kadıköy/İstanbul', N'Iptal', N'KrediKarti', 
 N'Aras Kargo', N'AR159486753'),

-- Yeni Siparişler
(19, CAST(N'2025-01-15T20:00:00' AS DateTime), 95.00, 
 N'Fenerbahçe Mahallesi, Fenerbahçe Caddesi No:567, Kadıköy/İstanbul', N'Hazirlaniyor', N'Nakit', 
 N'Aras Kargo', N'AR753486159'),

(20, CAST(N'2025-01-15T21:15:00' AS DateTime), 75.00, 
 N'Etiler Mahallesi, Etiler Caddesi No:678, Beşiktaş/İstanbul', N'Hazirlaniyor', N'Nakit', 
 N'MNG Kargo', N'MN159753486')

GO

SET IDENTITY_INSERT [dbo].[Siparisler] OFF
GO

PRINT 'Siparişler tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
