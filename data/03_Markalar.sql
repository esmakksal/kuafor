-- Markalar Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Markalar]
GO

-- Marka verilerini ekle
SET IDENTITY_INSERT [dbo].[Markalar] ON
GO

INSERT INTO [dbo].[Markalar] (
    [MarkaId], [MarkaAdi], [MarkaSlug], [Aciklama], [LogoUrl], [Website], [Ulke], 
    [PopulerMi], [SiraNo], [KayitTarihi], [Aktif]
) VALUES
-- Uluslararası Markalar
(1, N'L''Oreal', N'loreal', N'Dünyaca ünlü kozmetik ve saç bakım markası', N'/images/brands/loreal-logo.png', N'www.loreal.com', N'Fransa', 
 1, 1, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(2, N'Schwarzkopf', N'schwarzkopf', N'Profesyonel saç bakım ve boyama ürünleri', N'/images/brands/schwarzkopf-logo.png', N'www.schwarzkopf.com', N'Almanya', 
 1, 2, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(3, N'Wella', N'wella', N'Profesyonel saç bakım ve renklendirme', N'/images/brands/wella-logo.png', N'www.wella.com', N'Almanya', 
 1, 3, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(4, N'Matrix', N'matrix', N'Profesyonel saç bakım ürünleri', N'/images/brands/matrix-logo.png', N'www.matrix.com', N'ABD', 
 1, 4, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(5, N'Redken', N'redken', N'Profesyonel saç bakım ve şekillendirme', N'/images/brands/redken-logo.png', N'www.redken.com', N'ABD', 
 1, 5, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(6, N'Kerastase', N'kerastase', N'Lüks saç bakım ürünleri', N'/images/brands/kerastase-logo.png', N'www.kerastase.com', N'Fransa', 
 1, 6, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(7, N'Moroccanoil', N'moroccanoil', N'Argan yağı bazlı saç bakım ürünleri', N'/images/brands/moroccanoil-logo.png', N'www.moroccanoil.com', N'İsrail', 
 1, 7, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(8, N'Olaplex', N'olaplex', N'Saç onarım ve güçlendirme ürünleri', N'/images/brands/olaplex-logo.png', N'www.olaplex.com', N'ABD', 
 1, 8, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Cilt Bakım Markaları
(9, N'La Mer', N'la-mer', N'Lüks cilt bakım ürünleri', N'/images/brands/la-mer-logo.png', N'www.lamer.com', N'ABD', 
 1, 9, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(10, N'SK-II', N'sk-ii', N'Japon cilt bakım teknolojisi', N'/images/brands/sk-ii-logo.png', N'www.sk-ii.com', N'Japonya', 
 1, 10, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(11, N'Estée Lauder', N'estee-lauder', N'Premium cilt bakım ve makyaj', N'/images/brands/estee-lauder-logo.png', N'www.esteelauder.com', N'ABD', 
 1, 11, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(12, N'Clinique', N'clinique', N'Hassas ciltler için bakım ürünleri', N'/images/brands/clinique-logo.png', N'www.clinique.com', N'ABD', 
 1, 12, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Makiyaj Markaları
(13, N'MAC', N'mac', N'Profesyonel makyaj ürünleri', N'/images/brands/mac-logo.png', N'www.maccosmetics.com', N'Kanada', 
 1, 13, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(14, N'Urban Decay', N'urban-decay', N'Renkli ve yaratıcı makyaj ürünleri', N'/images/brands/urban-decay-logo.png', N'www.urbandecay.com', N'ABD', 
 1, 14, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(15, N'Too Faced', N'too-faced', N'Yaratıcı ve renkli makyaj ürünleri', N'/images/brands/too-faced-logo.png', N'www.toofaced.com', N'ABD', 
 1, 15, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(16, N'Fenty Beauty', N'fenty-beauty', N'Çeşitlilik odaklı makyaj markası', N'/images/brands/fenty-beauty-logo.png', N'www.fentybeauty.com', N'ABD', 
 1, 16, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Türk Markaları
(17, N'Arko', N'arko', N'Türk kozmetik markası', N'/images/brands/arko-logo.png', N'www.arko.com.tr', N'Türkiye', 
 1, 17, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(18, N'Dalan', N'dalan', N'Doğal saç bakım ürünleri', N'/images/brands/dalan-logo.png', N'www.dalan.com.tr', N'Türkiye', 
 1, 18, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(19, N'Bioxcin', N'bioxcin', N'Saç dökülmesi önleyici ürünler', N'/images/brands/bioxcin-logo.png', N'www.bioxcin.com.tr', N'Türkiye', 
 1, 19, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(20, N'Farmasi', N'farmasi', N'Türk kozmetik ve bakım markası', N'/images/brands/farmasi-logo.png', N'www.farmasi.com.tr', N'Türkiye', 
 1, 20, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Doğal ve Organik Markalar
(21, N'The Body Shop', N'the-body-shop', N'Doğal ve etik kozmetik ürünleri', N'/images/brands/the-body-shop-logo.png', N'www.thebodyshop.com', N'İngiltere', 
 1, 21, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(22, N'Lush', N'lush', N'Taze ve doğal kozmetik ürünleri', N'/images/brands/lush-logo.png', N'www.lush.com', N'İngiltere', 
 1, 22, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(23, N'Dr. Hauschka', N'dr-hauschka', N'Doğal ve organik cilt bakımı', N'/images/brands/dr-hauschka-logo.png', N'www.drhauschka.com', N'Almanya', 
 0, 23, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(24, N'Weleda', N'weleda', N'Doğal ve organik bakım ürünleri', N'/images/brands/weleda-logo.png', N'www.weleda.com', N'Almanya', 
 0, 24, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Profesyonel Kuaför Aletleri
(25, N'Wahl', N'wahl', N'Profesyonel kuaför aletleri', N'/images/brands/wahl-logo.png', N'www.wahl.com', N'ABD', 
 1, 25, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(26, N'Andis', N'andis', N'Profesyonel saç kesim aletleri', N'/images/brands/andis-logo.png', N'www.andis.com', N'ABD', 
 1, 26, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(27, N'Oster', N'oster', N'Profesyonel kuaför ekipmanları', N'/images/brands/oster-logo.png', N'www.oster.com', N'ABD', 
 1, 27, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(28, N'Babyliss', N'babyliss', N'Profesyonel saç şekillendirme aletleri', N'/images/brands/babyliss-logo.png', N'www.babyliss.com', N'Fransa', 
 1, 28, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Ekonomik Markalar
(29, N'Pantene', N'pantene', N'Ekonomik saç bakım ürünleri', N'/images/brands/pantene-logo.png', N'www.pantene.com', N'ABD', 
 1, 29, CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(30, N'Head & Shoulders', N'head-shoulders', N'Kepek önleyici şampuanlar', N'/images/brands/head-shoulders-logo.png', N'www.headandshoulders.com', N'ABD', 
 1, 30, CAST(N'2025-01-01T09:00:00' AS DateTime), 1)

GO

SET IDENTITY_INSERT [dbo].[Markalar] OFF
GO

PRINT 'Markalar tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
