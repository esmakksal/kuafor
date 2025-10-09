-- Müşteriler Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Musteriler]
GO

-- Müşteri verilerini ekle
SET IDENTITY_INSERT [dbo].[Musteriler] ON
GO

INSERT INTO [dbo].[Musteriler] (
    [MusteriId], [IsletmeId], [Email], [Sifre], [SifreSalt], [AdSoyad], [Telefon], [DogumTarihi], [Cinsiyet], 
    [ProfilFotoUrl], [Adres], [Sehir], [Ilce], [PostaKodu], [SacTipi], [CiltTipi], [Alerjiler], 
    [Notlar], [EmailBildirimi], [SmsBildirimi], [PazarlamaOnay], [MusteriTipi], [ToplamHarcama], 
    [SonRandevuTarihi], [RandevuSayisi], [SonGirisTarihi], [SifreResetToken], [SifreResetSuresi], 
    [EmailOnayToken], [EmailOnaylandi], [KayitTarihi], [SonGuncelleme], [Aktif]
) VALUES
-- Ana Salon Müşterileri (IsletmeId = 1)
(1, N'ayse.yilmaz@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt201', N'Ayşe Yılmaz', N'0532 111 2233', 
 CAST(N'1985-03-15' AS Date), N'Kadın', N'/images/customers/ayse-yilmaz.jpg', 
 N'Atatürk Mahallesi, Cumhuriyet Caddesi No:45', N'İstanbul', N'Kadıköy', N'34710', 
 N'Kuru', N'Karma', N'Paraben alerjisi', N'Uzun saçları var, highlight seviyor', 
 1, 1, 1, N'VIP', 2500.00, CAST(N'2025-01-10T14:00:00' AS DateTime), 15, 
 CAST(N'2025-01-15T10:30:00' AS DateTime), NULL, NULL, N'token201', 1, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T10:30:00' AS DateTime), 1),

(1, N'fatma.demir@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt202', N'Fatma Demir', N'0533 222 3344', 
 CAST(N'1990-07-22' AS Date), N'Kadın', N'/images/customers/fatma-demir.jpg', 
 N'Moda Mahallesi, Bağdat Caddesi No:123', N'İstanbul', N'Kadıköy', N'34710', 
 N'Normal', N'Yağlı', N'Yok', N'Keratin bakımı yaptırıyor', 
 1, 1, 0, N'Standart', 1200.00, CAST(N'2025-01-12T16:30:00' AS DateTime), 8, 
 CAST(N'2025-01-12T16:30:00' AS DateTime), NULL, NULL, N'token202', 1, 
 CAST(N'2025-01-02T10:00:00' AS DateTime), CAST(N'2025-01-12T16:30:00' AS DateTime), 1),

(1, N'zeynep.kaya@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt203', N'Zeynep Kaya', N'0534 333 4455', 
 CAST(N'1995-11-08' AS Date), N'Kadın', N'/images/customers/zeynep-kaya.jpg', 
 N'Fenerbahçe Mahallesi, Fenerbahçe Caddesi No:67', N'İstanbul', N'Kadıköy', N'34710', 
 N'Yağlı', N'Karma', N'SLS alerjisi', N'Balayage yaptırıyor', 
 1, 1, 1, N'VIP', 3200.00, CAST(N'2025-01-14T11:00:00' AS DateTime), 22, 
 CAST(N'2025-01-14T11:00:00' AS DateTime), NULL, NULL, N'token203', 1, 
 CAST(N'2025-01-03T14:30:00' AS DateTime), CAST(N'2025-01-14T11:00:00' AS DateTime), 1),

(1, N'mehmet.ozturk@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt204', N'Mehmet Öztürk', N'0535 444 5566', 
 CAST(N'1988-05-18' AS Date), N'Erkek', N'/images/customers/mehmet-ozturk.jpg', 
 N'Kozyatağı Mahallesi, Kozyatağı Caddesi No:89', N'İstanbul', N'Kadıköy', N'34742', 
 N'Normal', N'Karma', N'Yok', N'Kısa saç kesimi tercih ediyor', 
 1, 1, 0, N'Standart', 800.00, CAST(N'2025-01-08T09:30:00' AS DateTime), 12, 
 CAST(N'2025-01-08T09:30:00' AS DateTime), NULL, NULL, N'token204', 1, 
 CAST(N'2025-01-04T16:00:00' AS DateTime), CAST(N'2025-01-08T09:30:00' AS DateTime), 1),

(1, N'elif.celik@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt205', N'Elif Çelik', N'0536 555 6677', 
 CAST(N'1992-09-25' AS Date), N'Kadın', N'/images/customers/elif-celik.jpg', 
 N'Bostancı Mahallesi, Bostancı Caddesi No:156', N'İstanbul', N'Kadıköy', N'34744', 
 N'Kuru', N'Kuru', N'Parfüm alerjisi', N'Makyaj hizmeti de alıyor', 
 1, 1, 1, N'VIP', 1800.00, CAST(N'2025-01-13T15:00:00' AS DateTime), 18, 
 CAST(N'2025-01-13T15:00:00' AS DateTime), NULL, NULL, N'token205', 1, 
 CAST(N'2025-01-05T11:30:00' AS DateTime), CAST(N'2025-01-13T15:00:00' AS DateTime), 1),

-- Beşiktaş Şube Müşterileri (IsletmeId = 2)
(2, N'selin.arslan@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt206', N'Selin Arslan', N'0537 666 7788', 
 CAST(N'1987-12-03' AS Date), N'Kadın', N'/images/customers/selin-arslan.jpg', 
 N'Etiler Mahallesi, Etiler Caddesi No:234', N'İstanbul', N'Beşiktaş', N'34337', 
 N'Normal', N'Karma', N'Yok', N'Highlight seviyor', 
 1, 1, 1, N'VIP', 2100.00, CAST(N'2025-01-11T13:30:00' AS DateTime), 16, 
 CAST(N'2025-01-11T13:30:00' AS DateTime), NULL, NULL, N'token206', 1, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-11T13:30:00' AS DateTime), 1),

(2, N'berkay.sahin@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt207', N'Berkay Şahin', N'0538 777 8899', 
 CAST(N'1993-04-12' AS Date), N'Erkek', N'/images/customers/berkay-sahin.jpg', 
 N'Levent Mahallesi, Levent Caddesi No:345', N'İstanbul', N'Beşiktaş', N'34330', 
 N'Yağlı', N'Yağlı', N'Yok', N'Sakal bakımı da yaptırıyor', 
 1, 1, 0, N'Standart', 950.00, CAST(N'2025-01-09T10:00:00' AS DateTime), 14, 
 CAST(N'2025-01-09T10:00:00' AS DateTime), NULL, NULL, N'token207', 1, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-09T10:00:00' AS DateTime), 1),

(2, N'deniz.karaca@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt208', N'Deniz Karaca', N'0539 888 9900', 
 CAST(N'1991-08-20' AS Date), N'Kadın', N'/images/customers/deniz-karaca.jpg', 
 N'Ortaköy Mahallesi, Ortaköy Caddesi No:456', N'İstanbul', N'Beşiktaş', N'34347', 
 N'Kuru', N'Kuru', N'Amonyak alerjisi', N'Keratin bakımı yaptırıyor', 
 1, 1, 1, N'VIP', 2800.00, CAST(N'2025-01-15T12:00:00' AS DateTime), 20, 
 CAST(N'2025-01-15T12:00:00' AS DateTime), NULL, NULL, N'token208', 1, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T12:00:00' AS DateTime), 1),

-- Şişli Şube Müşterileri (IsletmeId = 3)
(3, N'gizem.ozkan@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt209', N'Gizem Özkan', N'0540 999 0011', 
 CAST(N'1986-06-14' AS Date), N'Kadın', N'/images/customers/gizem-ozkan.jpg', 
 N'Mecidiyeköy Mahallesi, Mecidiyeköy Caddesi No:567', N'İstanbul', N'Şişli', N'34387', 
 N'Normal', N'Karma', N'Yok', N'Balayage yaptırıyor', 
 1, 1, 1, N'VIP', 1950.00, CAST(N'2025-01-12T14:30:00' AS DateTime), 17, 
 CAST(N'2025-01-12T14:30:00' AS DateTime), NULL, NULL, N'token209', 1, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-01-12T14:30:00' AS DateTime), 1),

(3, N'emre.yilmaz@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt210', N'Emre Yılmaz', N'0541 000 1122', 
 CAST(N'1990-01-28' AS Date), N'Erkek', N'/images/customers/emre-yilmaz.jpg', 
 N'Nişantaşı Mahallesi, Nişantaşı Caddesi No:678', N'İstanbul', N'Şişli', N'34371', 
 N'Yağlı', N'Yağlı', N'Yok', N'Modern saç kesimi tercih ediyor', 
 1, 1, 0, N'Standart', 1100.00, CAST(N'2025-01-14T11:30:00' AS DateTime), 13, 
 CAST(N'2025-01-14T11:30:00' AS DateTime), NULL, NULL, N'token210', 1, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-01-14T11:30:00' AS DateTime), 1),

(3, N'pinar.koc@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt211', N'Pınar Koç', N'0542 111 2233', 
 CAST(N'1994-10-05' AS Date), N'Kadın', N'/images/customers/pinar-koc.jpg', 
 N'Maslak Mahallesi, Maslak Caddesi No:789', N'İstanbul', N'Şişli', N'34485', 
 N'Kuru', N'Kuru', N'Paraben alerjisi', N'Ombre yaptırıyor', 
 1, 1, 1, N'VIP', 2400.00, CAST(N'2025-01-13T16:00:00' AS DateTime), 19, 
 CAST(N'2025-01-13T16:00:00' AS DateTime), NULL, NULL, N'token211', 1, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-01-13T16:00:00' AS DateTime), 1),

-- Ankara Şube Müşterileri (IsletmeId = 4)
(4, N'canan.demir@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt212', N'Canan Demir', N'0543 222 3344', 
 CAST(N'1983-03-30' AS Date), N'Kadın', N'/images/customers/canan-demir.jpg', 
 N'Kızılay Mahallesi, Atatürk Bulvarı No:890', N'Ankara', N'Çankaya', N'06420', 
 N'Normal', N'Karma', N'Yok', N'Keratin bakımı yaptırıyor', 
 1, 1, 1, N'VIP', 1650.00, CAST(N'2025-01-11T15:30:00' AS DateTime), 14, 
 CAST(N'2025-01-11T15:30:00' AS DateTime), NULL, NULL, N'token212', 1, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-01-11T15:30:00' AS DateTime), 1),

(4, N'ozlem.yildiz@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt213', N'Özlem Yıldız', N'0544 333 4455', 
 CAST(N'1988-07-18' AS Date), N'Kadın', N'/images/customers/ozlem-yildiz.jpg', 
 N'Çankaya Mahallesi, Çankaya Caddesi No:901', N'Ankara', N'Çankaya', N'06420', 
 N'Yağlı', N'Yağlı', N'SLS alerjisi', N'Highlight seviyor', 
 1, 1, 0, N'Standart', 1200.00, CAST(N'2025-01-10T13:00:00' AS DateTime), 11, 
 CAST(N'2025-01-10T13:00:00' AS DateTime), NULL, NULL, N'token213', 1, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-01-10T13:00:00' AS DateTime), 1),

(4, N'ahmet.kaya@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt214', N'Ahmet Kaya', N'0545 444 5566', 
 CAST(N'1985-11-12' AS Date), N'Erkek', N'/images/customers/ahmet-kaya.jpg', 
 N'Kızılay Mahallesi, Sakarya Caddesi No:012', N'Ankara', N'Çankaya', N'06420', 
 N'Normal', N'Karma', N'Yok', N'Kısa saç kesimi tercih ediyor', 
 1, 1, 0, N'Standart', 750.00, CAST(N'2025-01-09T10:30:00' AS DateTime), 9, 
 CAST(N'2025-01-09T10:30:00' AS DateTime), NULL, NULL, N'token214', 1, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-01-09T10:30:00' AS DateTime), 1),

-- Üsküdar Mahalle Kuaförü Müşterileri (IsletmeId = 5)
(5, N'sevim.ozturk@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt215', N'Sevim Öztürk', N'0546 555 6677', 
 CAST(N'1975-09-25' AS Date), N'Kadın', N'/images/customers/sevim-ozturk.jpg', 
 N'Cumhuriyet Mahallesi, İstiklal Sokak No:123', N'İstanbul', N'Üsküdar', N'34664', 
 N'Kuru', N'Kuru', N'Yok', N'Basit saç kesimi tercih ediyor', 
 1, 1, 0, N'Standart', 600.00, CAST(N'2025-01-08T14:00:00' AS DateTime), 8, 
 CAST(N'2025-01-08T14:00:00' AS DateTime), NULL, NULL, N'token215', 1, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-01-08T14:00:00' AS DateTime), 1),

(5, N'mehmet.celik@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt216', N'Mehmet Çelik', N'0547 666 7788', 
 CAST(N'1980-04-15' AS Date), N'Erkek', N'/images/customers/mehmet-celik.jpg', 
 N'Cumhuriyet Mahallesi, Cumhuriyet Caddesi No:234', N'İstanbul', N'Üsküdar', N'34664', 
 N'Normal', N'Normal', N'Yok', N'Geleneksel erkek saç kesimi', 
 1, 1, 0, N'Standart', 450.00, CAST(N'2025-01-07T09:30:00' AS DateTime), 6, 
 CAST(N'2025-01-07T09:30:00' AS DateTime), NULL, NULL, N'token216', 1, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-01-07T09:30:00' AS DateTime), 1),

(5, N'ayse.sahin@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt217', N'Ayşe Şahin', N'0548 777 8899', 
 CAST(N'1978-12-08' AS Date), N'Kadın', N'/images/customers/ayse-sahin.jpg', 
 N'Cumhuriyet Mahallesi, Atatürk Sokak No:345', N'İstanbul', N'Üsküdar', N'34664', 
 N'Yağlı', N'Yağlı', N'Yok', N'Basit saç boyama yaptırıyor', 
 1, 1, 0, N'Standart', 800.00, CAST(N'2025-01-06T15:30:00' AS DateTime), 10, 
 CAST(N'2025-01-06T15:30:00' AS DateTime), NULL, NULL, N'token217', 1, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-01-06T15:30:00' AS DateTime), 1),

-- Pasif Müşteriler
(1, N'emine.karaca@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt218', N'Emine Karaca', N'0549 888 9900', 
 CAST(N'1996-02-20' AS Date), N'Kadın', N'/images/customers/emine-karaca.jpg', 
 N'Moda Mahallesi, Moda Caddesi No:456', N'İstanbul', N'Kadıköy', N'34710', 
 N'Normal', N'Karma', N'Yok', N'Uzun süredir gelmiyor', 
 1, 1, 0, N'Standart', 300.00, CAST(N'2024-12-15T14:00:00' AS DateTime), 3, 
 CAST(N'2024-12-15T14:00:00' AS DateTime), NULL, NULL, N'token218', 1, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2024-12-15T14:00:00' AS DateTime), 0),

-- Yeni Müşteriler
(1, N'zeynep.demir@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt219', N'Zeynep Demir', N'0550 999 0011', 
 CAST(N'2000-06-10' AS Date), N'Kadın', N'/images/customers/zeynep-demir.jpg', 
 N'Fenerbahçe Mahallesi, Fenerbahçe Caddesi No:567', N'İstanbul', N'Kadıköy', N'34710', 
 N'Normal', N'Karma', N'Yok', N'İlk kez geliyor', 
 1, 1, 1, N'Standart', 0.00, NULL, 0, 
 NULL, NULL, NULL, N'token219', 1, 
 CAST(N'2025-01-15T16:00:00' AS DateTime), CAST(N'2025-01-15T16:00:00' AS DateTime), 1),

(2, N'berkay.ozturk@email.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt220', N'Berkay Öztürk', N'0551 000 1122', 
 CAST(N'1998-08-30' AS Date), N'Erkek', N'/images/customers/berkay-ozturk.jpg', 
 N'Etiler Mahallesi, Etiler Caddesi No:678', N'İstanbul', N'Beşiktaş', N'34337', 
 N'Yağlı', N'Yağlı', N'Yok', N'Yeni müşteri', 
 1, 1, 0, N'Standart', 0.00, NULL, 0, 
 NULL, NULL, NULL, N'token220', 1, 
 CAST(N'2025-01-15T17:00:00' AS DateTime), CAST(N'2025-01-15T17:00:00' AS DateTime), 1)

GO

SET IDENTITY_INSERT [dbo].[Musteriler] OFF
GO

PRINT 'Müşteriler tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
