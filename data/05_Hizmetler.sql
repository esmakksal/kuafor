-- Hizmetler Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Hizmetler]
GO

-- Hizmet verilerini ekle
SET IDENTITY_INSERT [dbo].[Hizmetler] ON
GO

INSERT INTO [dbo].[Hizmetler] (
    [HizmetId], [IsletmeId], [HizmetAdi], [Kategori], [Aciklama], [DetayliAciklama], [Fiyat], [IndirimFiyat], 
    [Sure], [HazirlikSuresi], [ResimUrl], [PopulerMi], [YeniMi], [OnlineRezervasyonAktif], 
    [MinYas], [MaxYas], [Cinsiyet], [SiraNo], [KayitTarihi], [SonGuncelleme], [Aktif]
) VALUES
-- Ana Salon Hizmetleri (IsletmeId = 1)
(1,1, N'Kadın Saç Kesimi', N'Saç Kesimi', N'Profesyonel kadın saç kesimi', N'Deneyimli kuaförlerimiz tarafından modern tekniklerle yapılan kadın saç kesimi hizmeti. Saç tipinize ve yüz şeklinize uygun kesim önerileri sunulur.', 
 150.00, 120.00, 45, 5, N'/images/services/kadin-sac-kesimi.jpg', 1, 0, 1, 12, 80, N'Kadın', 1, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(2,1, N'Erkek Saç Kesimi', N'Saç Kesimi', N'Profesyonel erkek saç kesimi', N'Modern ve klasik erkek saç kesimi teknikleriyle yapılan profesyonel hizmet. Sakal düzeltme dahil.', 
 80.00, 60.00, 30, 5, N'/images/services/erkek-sac-kesimi.jpg', 1, 0, 1, 8, 80, N'Erkek', 2, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(3,1, N'Saç Boyama', N'Saç Boyama', N'Profesyonel saç boyama', N'Kaliteli boyalarla yapılan profesyonel saç boyama hizmeti. Ön konsültasyon dahil.', 
 300.00, 250.00, 120, 10, N'/images/services/sac-boyama.jpg', 1, 0, 1, 16, 70, N'Kadın', 3, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(4,1, N'Highlight', N'Saç Boyama', N'Profesyonel highlight', N'Modern highlight teknikleriyle saçlarınıza doğal ışıltı kazandırın.', 
 400.00, 350.00, 150, 15, N'/images/services/highlight.jpg', 1, 1, 1, 16, 70, N'Kadın', 4, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(5,1, N'Balayage', N'Saç Boyama', N'Profesyonel balayage', N'Doğal görünümlü balayage tekniği ile saçlarınızı güzelleştirin.', 
 450.00, 400.00, 180, 20, N'/images/services/balayage.jpg', 1, 1, 1, 16, 70, N'Kadın', 5, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(6,1, N'Keratin Bakımı', N'Saç Bakımı', N'Keratin ile saç düzleştirme', N'Keratin bakımı ile saçlarınızı düzleştirin ve parlaklık kazandırın.', 
 500.00, 450.00, 120, 10, N'/images/services/keratin-bakimi.jpg', 1, 0, 1, 16, 70, N'Kadın', 6, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(7,1, N'Saç Yıkama & Şekillendirme', N'Saç Bakımı', N'Profesyonel saç yıkama ve şekillendirme', N'Kaliteli şampuanlarla saç yıkama ve fön ile şekillendirme.', 
 100.00, 80.00, 60, 5, N'/images/services/sac-yikama-sekillendirme.jpg', 1, 0, 1, 12, 80, N'Kadın', 7, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(8,1, N'Makyaj', N'Makyaj', N'Profesyonel makyaj', N'Özel günler için profesyonel makyaj hizmeti.', 
 200.00, 180.00, 90, 10, N'/images/services/makyaj.jpg', 1, 0, 1, 16, 70, N'Kadın', 8, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(9,1, N'Kaş Dizaynı', N'Kaş Bakımı', N'Profesyonel kaş dizaynı', N'Kaş şekillendirme ve boyama hizmeti.', 
 80.00, 70.00, 45, 5, N'/images/services/kas-dizayni.jpg', 1, 0, 1, 16, 70, N'Kadın', 9, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(10,1, N'Kirpik Lifting', N'Kirpik Bakımı', N'Kirpik lifting ve boyama', N'Kirpiklerinizi kıvırın ve boyayın.', 
 120.00, 100.00, 60, 5, N'/images/services/kirpik-lifting.jpg', 0, 1, 1, 16, 70, N'Kadın', 10, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Beşiktaş Şube Hizmetleri (IsletmeId = 2)
(11,2, N'Kadın Saç Kesimi', N'Saç Kesimi', N'Profesyonel kadın saç kesimi', N'Beşiktaş şubemizde profesyonel kadın saç kesimi hizmeti.', 
 160.00, 130.00, 45, 5, N'/images/services/kadin-sac-kesimi-besiktas.jpg', 1, 0, 1, 12, 80, N'Kadın', 1, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1),

(12,2, N'Erkek Saç Kesimi', N'Saç Kesimi', N'Profesyonel erkek saç kesimi', N'Modern erkek saç kesimi ve sakal bakımı.', 
 90.00, 70.00, 30, 5, N'/images/services/erkek-sac-kesimi-besiktas.jpg', 1, 0, 1, 8, 80, N'Erkek', 2, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1),

(13,2, N'Saç Boyama', N'Saç Boyama', N'Profesyonel saç boyama', N'Kaliteli boyalarla saç boyama hizmeti.', 
 320.00, 270.00, 120, 10, N'/images/services/sac-boyama-besiktas.jpg', 1, 0, 1, 16, 70, N'Kadın', 3, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1),

(14,2, N'Highlight', N'Saç Boyama', N'Profesyonel highlight', N'Modern highlight teknikleri.', 
 420.00, 370.00, 150, 15, N'/images/services/highlight-besiktas.jpg', 1, 1, 1, 16, 70, N'Kadın', 4, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1),

(15,2, N'Saç Yıkama & Şekillendirme', N'Saç Bakımı', N'Profesyonel saç yıkama ve şekillendirme', N'Saç yıkama ve fön ile şekillendirme.', 
 110.00, 90.00, 60, 5, N'/images/services/sac-yikama-sekillendirme-besiktas.jpg', 1, 0, 1, 12, 80, N'Kadın', 5, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1),

-- Şişli Şube Hizmetleri (IsletmeId = 3)
(16,3, N'Kadın Saç Kesimi', N'Saç Kesimi', N'Profesyonel kadın saç kesimi', N'Şişli şubemizde profesyonel kadın saç kesimi.', 
 155.00, 125.00, 45, 5, N'/images/services/kadin-sac-kesimi-sisli.jpg', 1, 0, 1, 12, 80, N'Kadın', 1, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-02-01T09:00:00' AS DateTime), 1),

(17,3, N'Erkek Saç Kesimi', N'Saç Kesimi', N'Profesyonel erkek saç kesimi', N'Erkek saç kesimi ve sakal bakımı.', 
 85.00, 65.00, 30, 5, N'/images/services/erkek-sac-kesimi-sisli.jpg', 1, 0, 1, 8, 80, N'Erkek', 2, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-02-01T09:00:00' AS DateTime), 1),

(18,3, N'Saç Boyama', N'Saç Boyama', N'Profesyonel saç boyama', N'Profesyonel saç boyama hizmeti.', 
 310.00, 260.00, 120, 10, N'/images/services/sac-boyama-sisli.jpg', 1, 0, 1, 16, 70, N'Kadın', 3, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-02-01T09:00:00' AS DateTime), 1),

(19,3, N'Keratin Bakımı', N'Saç Bakımı', N'Keratin ile saç düzleştirme', N'Keratin bakımı ile saç düzleştirme.', 
 480.00, 430.00, 120, 10, N'/images/services/keratin-bakimi-sisli.jpg', 1, 0, 1, 16, 70, N'Kadın', 4, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-02-01T09:00:00' AS DateTime), 1),

(20,3, N'Saç Yıkama & Şekillendirme', N'Saç Bakımı', N'Profesyonel saç yıkama ve şekillendirme', N'Saç yıkama ve şekillendirme.', 
 105.00, 85.00, 60, 5, N'/images/services/sac-yikama-sekillendirme-sisli.jpg', 1, 0, 1, 12, 80, N'Kadın', 5, 
 CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-02-01T09:00:00' AS DateTime), 1),

-- Ankara Şube Hizmetleri (IsletmeId = 4)
(21,4, N'Kadın Saç Kesimi', N'Saç Kesimi', N'Profesyonel kadın saç kesimi', N'Ankara şubemizde profesyonel kadın saç kesimi.', 
 140.00, 110.00, 45, 5, N'/images/services/kadin-sac-kesimi-ankara.jpg', 1, 0, 1, 12, 80, N'Kadın', 1, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-02-15T09:00:00' AS DateTime), 1),

(22,4, N'Erkek Saç Kesimi', N'Saç Kesimi', N'Profesyonel erkek saç kesimi', N'Erkek saç kesimi ve sakal bakımı.', 
 75.00, 55.00, 30, 5, N'/images/services/erkek-sac-kesimi-ankara.jpg', 1, 0, 1, 8, 80, N'Erkek', 2, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-02-15T09:00:00' AS DateTime), 1),

(23,4, N'Saç Boyama', N'Saç Boyama', N'Profesyonel saç boyama', N'Profesyonel saç boyama hizmeti.', 
 280.00, 230.00, 120, 10, N'/images/services/sac-boyama-ankara.jpg', 1, 0, 1, 16, 70, N'Kadın', 3, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-02-15T09:00:00' AS DateTime), 1),

(24,4, N'Saç Yıkama & Şekillendirme', N'Saç Bakımı', N'Profesyonel saç yıkama ve şekillendirme', N'Saç yıkama ve şekillendirme.', 
 95.00, 75.00, 60, 5, N'/images/services/sac-yikama-sekillendirme-ankara.jpg', 1, 0, 1, 12, 80, N'Kadın', 4, 
 CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-02-15T09:00:00' AS DateTime), 1),

-- Üsküdar Mahalle Kuaförü Hizmetleri (IsletmeId = 5)
(25,5, N'Kadın Saç Kesimi', N'Saç Kesimi', N'Mahalle kuaförü kadın saç kesimi', N'Samimi ortamda kadın saç kesimi hizmeti.', 
 100.00, 80.00, 40, 5, N'/images/services/kadin-sac-kesimi-mahalle.jpg', 1, 0, 0, 12, 80, N'Kadın', 1, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-03-01T08:00:00' AS DateTime), 1),

(26,5, N'Erkek Saç Kesimi', N'Saç Kesimi', N'Mahalle kuaförü erkek saç kesimi', N'Erkek saç kesimi ve sakal bakımı.', 
 60.00, 50.00, 25, 5, N'/images/services/erkek-sac-kesimi-mahalle.jpg', 1, 0, 0, 8, 80, N'Erkek', 2, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-03-01T08:00:00' AS DateTime), 1),

(27,5, N'Saç Boyama', N'Saç Boyama', N'Basit saç boyama', N'Temel saç boyama hizmeti.', 
 200.00, 180.00, 90, 10, N'/images/services/sac-boyama-mahalle.jpg', 1, 0, 0, 16, 70, N'Kadın', 3, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-03-01T08:00:00' AS DateTime), 1),

(28,5, N'Saç Yıkama', N'Saç Bakımı', N'Saç yıkama hizmeti', N'Basit saç yıkama hizmeti.', 
 50.00, 40.00, 30, 5, N'/images/services/sac-yikama-mahalle.jpg', 1, 0, 0, 12, 80, N'Kadın', 4, 
 CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-03-01T08:00:00' AS DateTime), 1)

GO

SET IDENTITY_INSERT [dbo].[Hizmetler] OFF
GO

PRINT 'Hizmetler tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
