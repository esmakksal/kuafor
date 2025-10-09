-- Kuaför Çalışma Saatleri Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[KuaforCalismaSaatleri]
GO

-- Kuaför çalışma saati verilerini ekle
SET IDENTITY_INSERT [dbo].[KuaforCalismaSaatleri] ON
GO

INSERT INTO [dbo].[KuaforCalismaSaatleri] (
    [Id], [KuaforId], [Gun], [BaslangicSaati], [BitisSaati], [MolaBasi], [MolaSonu], [Aktif]
) VALUES
-- Ayşe Demir (KuaforId = 3) - Ana Salon
(3, 1, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Pazartesi
(3, 2, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Salı
(3, 3, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Çarşamba
(3, 4, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Perşembe
(3, 5, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cuma
(3, 6, CAST(N'10:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(3, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Fatma Kaya (KuaforId = 4) - Ana Salon
(4, 1, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Pazartesi
(4, 2, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Salı
(4, 3, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Çarşamba
(4, 4, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Perşembe
(4, 5, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cuma
(4, 6, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(4, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Zeynep Öztürk (KuaforId = 5) - Ana Salon
(5, 1, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Pazartesi
(5, 2, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Salı
(5, 3, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Çarşamba
(5, 4, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Perşembe
(5, 5, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Cuma
(5, 6, CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cumartesi
(5, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Selin Karaca (KuaforId = 9) - Beşiktaş Şube
(9, 1, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Pazartesi
(9, 2, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Salı
(9, 3, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Çarşamba
(9, 4, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Perşembe
(9, 5, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cuma
(9, 6, CAST(N'10:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(9, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Berkay Şahin (KuaforId = 10) - Beşiktaş Şube
(10, 1, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Pazartesi
(10, 2, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Salı
(10, 3, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Çarşamba
(10, 4, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Perşembe
(10, 5, CAST(N'10:00:00' AS Time), CAST(N'19:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cuma
(10, 6, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(10, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Emre Yılmaz (KuaforId = 12) - Şişli Şube
(12, 1, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Pazartesi
(12, 2, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Salı
(12, 3, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Çarşamba
(12, 4, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Perşembe
(12, 5, CAST(N'08:30:00' AS Time), CAST(N'17:30:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Cuma
(12, 6, CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cumartesi
(12, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Pınar Koç (KuaforId = 13) - Şişli Şube
(13, 1, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Pazartesi
(13, 2, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Salı
(13, 3, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Çarşamba
(13, 4, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Perşembe
(13, 5, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cuma
(13, 6, CAST(N'10:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(13, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Özlem Demir (KuaforId = 14) - Ankara Şube
(14, 1, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Pazartesi
(14, 2, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Salı
(14, 3, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Çarşamba
(14, 4, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Perşembe
(14, 5, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cuma
(14, 6, CAST(N'10:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(14, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Sevim Kaya (KuaforId = 16) - Üsküdar Mahalle Kuaförü
(16, 1, CAST(N'08:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Pazartesi
(16, 2, CAST(N'08:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Salı
(16, 3, CAST(N'08:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Çarşamba
(16, 4, CAST(N'08:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Perşembe
(16, 5, CAST(N'08:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'12:00:00' AS Time), CAST(N'13:00:00' AS Time), 1), -- Cuma
(16, 6, CAST(N'09:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(16, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Esnek Çalışma Saatleri (Mehmet Çelik - KuaforId = 6)
(6, 1, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Pazartesi
(6, 2, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Salı
(6, 3, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Çarşamba
(6, 4, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Perşembe
(6, 5, CAST(N'10:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cuma
(6, 6, NULL, NULL, NULL, NULL, 0), -- Cumartesi (Çalışmıyor)
(6, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Part-time Çalışma Saatleri (Elif Yıldız - KuaforId = 7)
(7, 1, CAST(N'14:00:00' AS Time), CAST(N'18:00:00' AS Time), NULL, NULL, 1), -- Pazartesi
(7, 2, CAST(N'14:00:00' AS Time), CAST(N'18:00:00' AS Time), NULL, NULL, 1), -- Salı
(7, 3, CAST(N'14:00:00' AS Time), CAST(N'18:00:00' AS Time), NULL, NULL, 1), -- Çarşamba
(7, 4, CAST(N'14:00:00' AS Time), CAST(N'18:00:00' AS Time), NULL, NULL, 1), -- Perşembe
(7, 5, CAST(N'14:00:00' AS Time), CAST(N'18:00:00' AS Time), NULL, NULL, 1), -- Cuma
(7, 6, CAST(N'10:00:00' AS Time), CAST(N'15:00:00' AS Time), CAST(N'12:30:00' AS Time), CAST(N'13:30:00' AS Time), 1), -- Cumartesi
(7, 7, NULL, NULL, NULL, NULL, 0), -- Pazar (Çalışmıyor)

-- Hafta Sonu Çalışan (Gizem Özkan - KuaforId = 11)
(11, 1, NULL, NULL, NULL, NULL, 0), -- Pazartesi (Çalışmıyor)
(11, 2, NULL, NULL, NULL, NULL, 0), -- Salı (Çalışmıyor)
(11, 3, NULL, NULL, NULL, NULL, 0), -- Çarşamba (Çalışmıyor)
(11, 4, NULL, NULL, NULL, NULL, 0), -- Perşembe (Çalışmıyor)
(11, 5, NULL, NULL, NULL, NULL, 0), -- Cuma (Çalışmıyor)
(11, 6, CAST(N'09:00:00' AS Time), CAST(N'18:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Cumartesi
(11, 7, CAST(N'10:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'13:00:00' AS Time), CAST(N'14:00:00' AS Time), 1), -- Pazar

-- Gece Vardiyası (Berkay Öztürk - KuaforId = 20)
(20, 1, CAST(N'18:00:00' AS Time), CAST(N'22:00:00' AS Time), NULL, NULL, 1), -- Pazartesi
(20, 2, CAST(N'18:00:00' AS Time), CAST(N'22:00:00' AS Time), NULL, NULL, 1), -- Salı
(20, 3, CAST(N'18:00:00' AS Time), CAST(N'22:00:00' AS Time), NULL, NULL, 1), -- Çarşamba
(20, 4, CAST(N'18:00:00' AS Time), CAST(N'22:00:00' AS Time), NULL, NULL, 1), -- Perşembe
(20, 5, CAST(N'18:00:00' AS Time), CAST(N'22:00:00' AS Time), NULL, NULL, 1), -- Cuma
(20, 6, CAST(N'17:00:00' AS Time), CAST(N'21:00:00' AS Time), NULL, NULL, 1), -- Cumartesi
(20, 7, NULL, NULL, NULL, NULL, 0) -- Pazar (Çalışmıyor)

GO

SET IDENTITY_INSERT [dbo].[KuaforCalismaSaatleri] OFF
GO

PRINT 'Kuaför Çalışma Saatleri tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'