-- Kategoriler Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Kategoriler]
GO

-- Kategori verilerini ekle
SET IDENTITY_INSERT [dbo].[Kategoriler] ON
GO

INSERT INTO [dbo].[Kategoriler] (
    [KategoriId], [KategoriAdi], [KategoriSlug], [Aciklama], [UstKategoriId], [ResimUrl], [IconClass],
    [SiraNo], [AnasayfadaGoster], [PopulerMi], [MetaTitle], [MetaDescription],
    [KayitTarihi], [SonGuncelleme], [Aktif]
) VALUES
-- Ana Kategoriler
(1, N'Sac Bakimi', N'sac-bakimi', N'Saç bakım ürünleri ve şampuanlar', NULL, N'/images/categories/sac-bakimi.jpg', N'fas fa-cut', 
 1, 1, 1, N'Saç Bakım Ürünleri', N'Kaliteli saç bakım ürünleri ile saçlarınızı güzelleştirin', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(2, N'Sac Boyama', N'sac-boyama', N'Saç boyama ürünleri ve boyalar', NULL, N'/images/categories/sac-boyama.jpg', N'fas fa-palette', 
 2, 1, 1, N'Saç Boyama Ürünleri', N'Profesyonel saç boyaları ve renklendirici ürünler', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(3, N'Cilt Bakimi', N'cilt-bakimi', N'Cilt bakım ürünleri ve kremler', NULL, N'/images/categories/cilt-bakimi.jpg', N'fas fa-spa', 
 3, 1, 1, N'Cilt Bakım Ürünleri', N'Doğal ve etkili cilt bakım ürünleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(4, N'Makiyaj', N'makiyaj', N'Makiyaj ürünleri ve kozmetik', NULL, N'/images/categories/makiyaj.jpg', N'fas fa-paint-brush', 
 4, 1, 0, N'Makiyaj Ürünleri', N'Profesyonel makiyaj ürünleri ve fırçalar', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(5, N'Kuaför Aletleri', N'kuafor-aletleri', N'Profesyonel kuaför aletleri', NULL, N'/images/categories/kuafor-aletleri.jpg', N'fas fa-tools', 
 5, 0, 0, N'Kuaför Aletleri', N'Profesyonel kuaför aletleri ve ekipmanları', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Alt Kategoriler - Saç Bakımı
(6, N'Şampuanlar', N'sampuanlar', N'Çeşitli saç tiplerine uygun şampuanlar', 1, N'/images/categories/sampuanlar.jpg', N'fas fa-tint', 
 1, 1, 1, N'Şampuanlar', N'Kaliteli şampuanlar ile saçlarınızı temizleyin', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(7, N'Saç Kremleri', N'sac-kremleri', N'Saç bakım kremleri ve maskeleri', 1, N'/images/categories/sac-kremleri.jpg', N'fas fa-hand-holding-heart', 
 2, 1, 1, N'Saç Kremleri', N'Besleyici saç kremleri ile saçlarınızı güçlendirin', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(8, N'Saç Yağları', N'sac-yaglari', N'Doğal saç yağları ve serumlar', 1, N'/images/categories/sac-yaglari.jpg', N'fas fa-oil-can', 
 3, 1, 0, N'Saç Yağları', N'Doğal saç yağları ile saçlarınızı besleyin', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Alt Kategoriler - Saç Boyama
(9, N'Kalıcı Boyalar', N'kalici-boyalar', N'Kalıcı saç boyaları', 2, N'/images/categories/kalici-boyalar.jpg', N'fas fa-palette', 
 1, 1, 1, N'Kalıcı Saç Boyaları', N'Uzun süre kalıcı saç boyaları', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(10, N'Geçici Boyalar', N'gecici-boyalar', N'Geçici saç boyaları ve tonlar', 2, N'/images/categories/gecici-boyalar.jpg', N'fas fa-paint-brush', 
 2, 1, 0, N'Geçici Saç Boyaları', N'Kolayca çıkan geçici saç boyaları', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(11, N'Highlight Ürünleri', N'highlight-urunleri', N'Highlight ve balayage ürünleri', 2, N'/images/categories/highlight-urunleri.jpg', N'fas fa-star', 
 3, 1, 1, N'Highlight Ürünleri', N'Profesyonel highlight ve balayage ürünleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Alt Kategoriler - Cilt Bakımı
(12, N'Yüz Kremleri', N'yuz-kremleri', N'Yüz bakım kremleri', 3, N'/images/categories/yuz-kremleri.jpg', N'fas fa-face-smile', 
 1, 1, 1, N'Yüz Kremleri', N'Besleyici yüz bakım kremleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(13, N'Göz Bakımı', N'goz-bakimi', N'Göz çevresi bakım ürünleri', 3, N'/images/categories/goz-bakimi.jpg', N'fas fa-eye', 
 2, 1, 0, N'Göz Bakım Ürünleri', N'Hassas göz çevresi bakım ürünleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(14, N'Temizlik Ürünleri', N'temizlik-urunleri', N'Cilt temizlik ürünleri', 3, N'/images/categories/temizlik-urunleri.jpg', N'fas fa-soap', 
 3, 1, 1, N'Cilt Temizlik Ürünleri', N'Etkili cilt temizlik ürünleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Alt Kategoriler - Makiyaj
(15, N'Fondötenler', N'fondotenler', N'Çeşitli fondöten ürünleri', 4, N'/images/categories/fondotenler.jpg', N'fas fa-paint-brush', 
 1, 1, 1, N'Fondötenler', N'Profesyonel fondöten ürünleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(16, N'Rujlar', N'rujlar', N'Çeşitli renklerde rujlar', 4, N'/images/categories/rujlar.jpg', N'fas fa-lips', 
 2, 1, 1, N'Rujlar', N'Uzun süre kalıcı rujlar', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(17, N'Göz Makiyajı', N'goz-makiyaji', N'Göz makyaj ürünleri', 4, N'/images/categories/goz-makiyaji.jpg', N'fas fa-eye', 
 3, 1, 0, N'Göz Makiyaj Ürünleri', N'Profesyonel göz makyaj ürünleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

-- Alt Kategoriler - Kuaför Aletleri
(18, N'Makaslar', N'makaslar', N'Profesyonel kuaför makasları', 5, N'/images/categories/makaslar.jpg', N'fas fa-cut', 
 1, 0, 0, N'Kuaför Makasları', N'Profesyonel kuaför makasları', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(19, N'Fönler', N'fonler', N'Profesyonel fön makineleri', 5, N'/images/categories/fonler.jpg', N'fas fa-wind', 
 2, 0, 0, N'Fön Makineleri', N'Profesyonel fön makineleri', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1),

(20, N'Fırçalar', N'fircalar', N'Çeşitli kuaför fırçaları', 5, N'/images/categories/fircalar.jpg', N'fas fa-paint-brush', 
 3, 0, 0, N'Kuaför Fırçaları', N'Profesyonel kuaför fırçaları', 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1)

GO

SET IDENTITY_INSERT [dbo].[Kategoriler] OFF
GO

PRINT 'Kategoriler tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
