-- Stok Hareketleri Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[StokHareketleri]
GO

-- Stok hareketi verilerini ekle
SET IDENTITY_INSERT [dbo].[StokHareketleri] ON
GO

INSERT INTO [dbo].[StokHareketleri] (
    [HareketId], [StokId], [HareketTipi], [Miktar], [BirimMaliyet], [ToplamMaliyet], [Aciklama], 
    [ReferansNo], [TedarikciId], [KullaniciId], [Tarih], [OnayDurumu]
) VALUES
-- Ana Salon Stok Hareketleri (IsletmeId = 1)
-- L'Oreal Elvive Şampuan (StokId = 1)
(1, N'Giris', 50, 25.00, 1250.00, N'İlk stok girişi', N'PO001', 1, 2, CAST(N'2025-01-01T09:00:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 5, 25.00, 125.00, N'Satış', N'SAT001', NULL, 3, CAST(N'2025-01-02T10:30:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT002', NULL, 4, CAST(N'2025-01-03T14:15:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT003', NULL, 5, CAST(N'2025-01-04T11:45:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 4, 25.00, 100.00, N'Satış', N'SAT004', NULL, 6, CAST(N'2025-01-05T16:20:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT005', NULL, 3, CAST(N'2025-01-06T13:30:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT006', NULL, 4, CAST(N'2025-01-07T09:15:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 5, 25.00, 125.00, N'Satış', N'SAT007', NULL, 5, CAST(N'2025-01-08T15:45:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT008', NULL, 6, CAST(N'2025-01-09T12:00:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 4, 25.00, 100.00, N'Satış', N'SAT009', NULL, 3, CAST(N'2025-01-10T17:30:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT010', NULL, 4, CAST(N'2025-01-11T10:45:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT011', NULL, 5, CAST(N'2025-01-12T14:20:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 4, 25.00, 100.00, N'Satış', N'SAT012', NULL, 6, CAST(N'2025-01-13T11:15:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT013', NULL, 3, CAST(N'2025-01-14T16:00:00' AS DateTime), N'Onaylandi'),
(1, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT014', NULL, 4, CAST(N'2025-01-15T13:45:00' AS DateTime), N'Onaylandi'),

-- Schwarzkopf BC Şampuan (StokId = 2)
(2, N'Giris', 30, 30.00, 900.00, N'İlk stok girişi', N'PO002', 2, 2, CAST(N'2025-01-01T09:30:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT015', NULL, 3, CAST(N'2025-01-02T11:00:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT016', NULL, 4, CAST(N'2025-01-03T15:30:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 4, 30.00, 120.00, N'Satış', N'SAT017', NULL, 5, CAST(N'2025-01-04T12:15:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT018', NULL, 6, CAST(N'2025-01-05T17:00:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT019', NULL, 3, CAST(N'2025-01-06T14:45:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT020', NULL, 4, CAST(N'2025-01-07T10:30:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT021', NULL, 5, CAST(N'2025-01-08T16:15:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 4, 30.00, 120.00, N'Satış', N'SAT022', NULL, 6, CAST(N'2025-01-09T13:00:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT023', NULL, 3, CAST(N'2025-01-10T18:00:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT024', NULL, 4, CAST(N'2025-01-11T11:30:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT025', NULL, 5, CAST(N'2025-01-12T15:15:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT026', NULL, 6, CAST(N'2025-01-13T12:00:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 4, 30.00, 120.00, N'Satış', N'SAT027', NULL, 3, CAST(N'2025-01-14T17:30:00' AS DateTime), N'Onaylandi'),
(2, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT028', NULL, 4, CAST(N'2025-01-15T14:30:00' AS DateTime), N'Onaylandi'),

-- Pantene Pro-V Şampuan (StokId = 3)
(3, N'Giris', 100, 20.00, 2000.00, N'İlk stok girişi', N'PO003', 3, 2, CAST(N'2025-01-01T10:00:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 8, 20.00, 160.00, N'Satış', N'SAT029', NULL, 3, CAST(N'2025-01-02T12:30:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 5, 20.00, 100.00, N'Satış', N'SAT030', NULL, 4, CAST(N'2025-01-03T16:45:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 7, 20.00, 140.00, N'Satış', N'SAT031', NULL, 5, CAST(N'2025-01-04T13:00:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 6, 20.00, 120.00, N'Satış', N'SAT032', NULL, 6, CAST(N'2025-01-05T18:15:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 4, 20.00, 80.00, N'Satış', N'SAT033', NULL, 3, CAST(N'2025-01-06T15:30:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 8, 20.00, 160.00, N'Satış', N'SAT034', NULL, 4, CAST(N'2025-01-07T11:45:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 5, 20.00, 100.00, N'Satış', N'SAT035', NULL, 5, CAST(N'2025-01-08T17:00:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 6, 20.00, 120.00, N'Satış', N'SAT036', NULL, 6, CAST(N'2025-01-09T14:15:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 7, 20.00, 140.00, N'Satış', N'SAT037', NULL, 3, CAST(N'2025-01-10T19:00:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 4, 20.00, 80.00, N'Satış', N'SAT038', NULL, 4, CAST(N'2025-01-11T12:30:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 6, 20.00, 120.00, N'Satış', N'SAT039', NULL, 5, CAST(N'2025-01-12T16:00:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 5, 20.00, 100.00, N'Satış', N'SAT040', NULL, 6, CAST(N'2025-01-13T13:15:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 8, 20.00, 160.00, N'Satış', N'SAT041', NULL, 3, CAST(N'2025-01-14T18:30:00' AS DateTime), N'Onaylandi'),
(3, N'Cikis', 7, 20.00, 140.00, N'Satış', N'SAT042', NULL, 4, CAST(N'2025-01-15T15:45:00' AS DateTime), N'Onaylandi'),

-- L'Oreal Elvive Saç Kremi (StokId = 4)
(4, N'Giris', 40, 22.00, 880.00, N'İlk stok girişi', N'PO004', 1, 2, CAST(N'2025-01-01T10:30:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 3, 22.00, 66.00, N'Satış', N'SAT043', NULL, 3, CAST(N'2025-01-02T13:00:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 2, 22.00, 44.00, N'Satış', N'SAT044', NULL, 4, CAST(N'2025-01-03T17:15:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 4, 22.00, 88.00, N'Satış', N'SAT045', NULL, 5, CAST(N'2025-01-04T14:30:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 3, 22.00, 66.00, N'Satış', N'SAT046', NULL, 6, CAST(N'2025-01-05T19:00:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 2, 22.00, 44.00, N'Satış', N'SAT047', NULL, 3, CAST(N'2025-01-06T16:15:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 3, 22.00, 66.00, N'Satış', N'SAT048', NULL, 4, CAST(N'2025-01-07T12:45:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 4, 22.00, 88.00, N'Satış', N'SAT049', NULL, 5, CAST(N'2025-01-08T18:15:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 2, 22.00, 44.00, N'Satış', N'SAT050', NULL, 6, CAST(N'2025-01-09T15:00:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 3, 22.00, 66.00, N'Satış', N'SAT051', NULL, 3, CAST(N'2025-01-10T20:00:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 4, 22.00, 88.00, N'Satış', N'SAT052', NULL, 4, CAST(N'2025-01-11T13:30:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 2, 22.00, 44.00, N'Satış', N'SAT053', NULL, 5, CAST(N'2025-01-12T17:00:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 3, 22.00, 66.00, N'Satış', N'SAT054', NULL, 6, CAST(N'2025-01-13T14:15:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 4, 22.00, 88.00, N'Satış', N'SAT055', NULL, 3, CAST(N'2025-01-14T19:30:00' AS DateTime), N'Onaylandi'),
(4, N'Cikis', 2, 22.00, 44.00, N'Satış', N'SAT056', NULL, 4, CAST(N'2025-01-15T16:45:00' AS DateTime), N'Onaylandi'),

-- Moroccanoil Treatment (StokId = 5)
(5, N'Giris', 15, 100.00, 1500.00, N'İlk stok girişi', N'PO005', 7, 2, CAST(N'2025-01-01T11:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT057', NULL, 3, CAST(N'2025-01-02T14:30:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT058', NULL, 4, CAST(N'2025-01-03T18:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT059', NULL, 5, CAST(N'2025-01-04T15:15:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT060', NULL, 6, CAST(N'2025-01-05T20:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT061', NULL, 3, CAST(N'2025-01-06T17:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT062', NULL, 4, CAST(N'2025-01-07T13:30:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT063', NULL, 5, CAST(N'2025-01-08T19:15:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT064', NULL, 6, CAST(N'2025-01-09T16:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT065', NULL, 3, CAST(N'2025-01-10T21:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT066', NULL, 4, CAST(N'2025-01-11T14:30:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT067', NULL, 5, CAST(N'2025-01-12T18:00:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT068', NULL, 6, CAST(N'2025-01-13T15:15:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT069', NULL, 3, CAST(N'2025-01-14T20:30:00' AS DateTime), N'Onaylandi'),
(5, N'Cikis', 1, 100.00, 100.00, N'Satış', N'SAT070', NULL, 4, CAST(N'2025-01-15T17:45:00' AS DateTime), N'Onaylandi'),

-- Beşiktaş Şube Stok Hareketleri (IsletmeId = 2)
-- L'Oreal Elvive Şampuan (StokId = 19)
(19, N'Giris', 40, 25.00, 1000.00, N'İlk stok girişi', N'PO006', 1, 8, CAST(N'2025-01-15T09:00:00' AS DateTime), N'Onaylandi'),
(19, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT071', NULL, 9, CAST(N'2025-01-15T10:30:00' AS DateTime), N'Onaylandi'),
(19, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT072', NULL, 10, CAST(N'2025-01-15T14:15:00' AS DateTime), N'Onaylandi'),
(19, N'Cikis', 4, 25.00, 100.00, N'Satış', N'SAT073', NULL, 9, CAST(N'2025-01-15T16:20:00' AS DateTime), N'Onaylandi'),
(19, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT074', NULL, 10, CAST(N'2025-01-15T18:45:00' AS DateTime), N'Onaylandi'),

-- Schwarzkopf BC Şampuan (StokId = 20)
(20, N'Giris', 25, 30.00, 750.00, N'İlk stok girişi', N'PO007', 2, 8, CAST(N'2025-01-15T09:30:00' AS DateTime), N'Onaylandi'),
(20, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT075', NULL, 9, CAST(N'2025-01-15T11:00:00' AS DateTime), N'Onaylandi'),
(20, N'Cikis', 3, 30.00, 90.00, N'Satış', N'SAT076', NULL, 10, CAST(N'2025-01-15T15:30:00' AS DateTime), N'Onaylandi'),
(20, N'Cikis', 2, 30.00, 60.00, N'Satış', N'SAT077', NULL, 9, CAST(N'2025-01-15T17:15:00' AS DateTime), N'Onaylandi'),
(20, N'Cikis', 4, 30.00, 120.00, N'Satış', N'SAT078', NULL, 10, CAST(N'2025-01-15T19:00:00' AS DateTime), N'Onaylandi'),

-- Şişli Şube Stok Hareketleri (IsletmeId = 3)
-- L'Oreal Elvive Şampuan (StokId = 29)
(29, N'Giris', 35, 25.00, 875.00, N'İlk stok girişi', N'PO008', 1, 11, CAST(N'2025-02-01T09:00:00' AS DateTime), N'Onaylandi'),
(29, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT079', NULL, 12, CAST(N'2025-01-15T10:30:00' AS DateTime), N'Onaylandi'),
(29, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT080', NULL, 13, CAST(N'2025-01-15T14:15:00' AS DateTime), N'Onaylandi'),
(29, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT081', NULL, 12, CAST(N'2025-01-15T16:20:00' AS DateTime), N'Onaylandi'),
(29, N'Cikis', 4, 25.00, 100.00, N'Satış', N'SAT082', NULL, 13, CAST(N'2025-01-15T18:45:00' AS DateTime), N'Onaylandi'),

-- Ankara Şube Stok Hareketleri (IsletmeId = 4)
-- L'Oreal Elvive Şampuan (StokId = 39)
(39, N'Giris', 30, 25.00, 750.00, N'İlk stok girişi', N'PO009', 1, 14, CAST(N'2025-02-15T09:00:00' AS DateTime), N'Onaylandi'),
(39, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT083', NULL, 14, CAST(N'2025-01-15T10:30:00' AS DateTime), N'Onaylandi'),
(39, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT084', NULL, 14, CAST(N'2025-01-15T14:15:00' AS DateTime), N'Onaylandi'),
(39, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT085', NULL, 14, CAST(N'2025-01-15T16:20:00' AS DateTime), N'Onaylandi'),
(39, N'Cikis', 3, 25.00, 75.00, N'Satış', N'SAT086', NULL, 14, CAST(N'2025-01-15T18:45:00' AS DateTime), N'Onaylandi'),

-- Üsküdar Mahalle Kuaförü Stok Hareketleri (IsletmeId = 5)
-- L'Oreal Elvive Şampuan (StokId = 49)
(49, N'Giris', 20, 25.00, 500.00, N'İlk stok girişi', N'PO010', 1, 16, CAST(N'2025-03-01T08:00:00' AS DateTime), N'Onaylandi'),
(49, N'Cikis', 1, 25.00, 25.00, N'Satış', N'SAT087', NULL, 16, CAST(N'2025-01-15T10:30:00' AS DateTime), N'Onaylandi'),
(49, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT088', NULL, 16, CAST(N'2025-01-15T14:15:00' AS DateTime), N'Onaylandi'),
(49, N'Cikis', 1, 25.00, 25.00, N'Satış', N'SAT089', NULL, 16, CAST(N'2025-01-15T16:20:00' AS DateTime), N'Onaylandi'),
(49, N'Cikis', 2, 25.00, 50.00, N'Satış', N'SAT090', NULL, 16, CAST(N'2025-01-15T18:45:00' AS DateTime), N'Onaylandi'),

-- Stok Düzeltmeleri
(1, N'Duzeltme', 5, 25.00, 125.00, N'Stok sayımı düzeltmesi', N'SAY001', NULL, 2, CAST(N'2025-01-10T09:00:00' AS DateTime), N'Onaylandi'),
(2, N'Duzeltme', -2, 30.00, -60.00, N'Stok sayımı düzeltmesi', N'SAY002', NULL, 2, CAST(N'2025-01-10T09:30:00' AS DateTime), N'Onaylandi'),
(3, N'Duzeltme', 3, 20.00, 60.00, N'Stok sayımı düzeltmesi', N'SAY003', NULL, 2, CAST(N'2025-01-10T10:00:00' AS DateTime), N'Onaylandi'),

-- Transfer Hareketleri
(1, N'Transfer', -10, 25.00, -250.00, N'Beşiktaş şubeye transfer', N'TRF001', NULL, 2, CAST(N'2025-01-12T10:00:00' AS DateTime), N'Onaylandi'),
(19, N'Transfer', 10, 25.00, 250.00, N'Ana salondan transfer', N'TRF001', NULL, 8, CAST(N'2025-01-12T10:00:00' AS DateTime), N'Onaylandi'),

(2, N'Transfer', -5, 30.00, -150.00, N'Şişli şubeye transfer', N'TRF002', NULL, 2, CAST(N'2025-01-13T11:00:00' AS DateTime), N'Onaylandi'),
(29, N'Transfer', 5, 30.00, 150.00, N'Ana salondan transfer', N'TRF002', NULL, 11, CAST(N'2025-01-13T11:00:00' AS DateTime), N'Onaylandi'),

-- İade Hareketleri
(1, N'Iade', 2, 25.00, 50.00, N'Müşteri iadesi', N'IAD001', NULL, 3, CAST(N'2025-01-14T15:00:00' AS DateTime), N'Onaylandi'),
(2, N'Iade', 1, 30.00, 30.00, N'Müşteri iadesi', N'IAD002', NULL, 4, CAST(N'2025-01-14T16:00:00' AS DateTime), N'Onaylandi'),

-- Fire Hareketleri
(3, N'Fire', -1, 20.00, -20.00, N'Ürün hasarı', N'FIR001', NULL, 2, CAST(N'2025-01-15T09:00:00' AS DateTime), N'Onaylandi'),
(4, N'Fire', -1, 22.00, -22.00, N'Ürün hasarı', N'FIR002', NULL, 2, CAST(N'2025-01-15T09:30:00' AS DateTime), N'Onaylandi'),

-- Bekleyen Hareketler
(5, N'Giris', 10, 100.00, 1000.00, N'Yeni sipariş', N'PO011', 7, 2, CAST(N'2025-01-16T09:00:00' AS DateTime), N'Beklemede'),
(6, N'Giris', 15, 50.00, 750.00, N'Yeni sipariş', N'PO012', 2, 2, CAST(N'2025-01-16T09:30:00' AS DateTime), N'Beklemede'),

-- İptal Edilen Hareketler
(7, N'Giris', 20, 30.00, 600.00, N'İptal edilen sipariş', N'PO013', 2, 2, CAST(N'2025-01-17T09:00:00' AS DateTime), N'Iptal'),
(8, N'Cikis', 5, 25.00, 125.00, N'İptal edilen satış', N'SAT091', NULL, 3, CAST(N'2025-01-17T10:00:00' AS DateTime), N'Iptal')

GO

SET IDENTITY_INSERT [dbo].[StokHareketleri] OFF
GO

PRINT 'Stok Hareketleri tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
