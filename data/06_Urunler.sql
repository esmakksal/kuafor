-- Ürünler Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Urunler]
GO

-- Ürün verilerini ekle
SET IDENTITY_INSERT [dbo].[Urunler] ON
GO

                INSERT INTO [dbo].[Urunler] (
    [UrunId], [KategoriId], [MarkaId], [UrunAdi], [UrunSlug], [KisaAciklama], [DetayliAciklama], 
    [Ozellikler], [KullanimAlanlari], [Icerik], [KullanimTalimati], [SatisFiyati], [AlisFiyati], 
    [IndirimFiyat], [IndirimBaslangic], [IndirimBitis], [Barkod], [UrunKodu], [Agirlik], [Hacim], 
    [Renk], [Aroma], [MinimumStok], [KritikStok], [AnaResimUrl], [GaleriResimleri], [VideoUrl], 
    [MetaTitle], [MetaDescription], [Etiketler], [PopulerMi], [YeniMi], [IndirimliMi], 
    [UcretsizKargoMu], [OrtalamaPuan], [YorumSayisi], [SatisSayisi], [GoruntulenmeSayisi], 
    [KayitTarihi], [SonGuncelleme], [Aktif], [OnayDurumu]
) VALUES
-- Şampuanlar
(1,6, 1, N'L''Oreal Elvive Şampuan - Normal Saçlar', N'loreal-elvive-sampuan-normal', 
 N'Normal saçlar için besleyici şampuan', N'L''Oreal Elvive şampuanı, normal saçlar için özel olarak formüle edilmiştir. Saçları temizlerken besler ve parlaklık kazandırır.', 
 N'250ml, pH dengeli, SLS içermez', N'Günlük kullanım için ideal', N'Aqua, Sodium Laureth Sulfate, Cocamidopropyl Betaine', 
 N'Islak saça uygulayın, köpürtün ve durulayın', 45.00, 30.00, 35.00, 
 CAST(N'2025-01-01' AS Date), CAST(N'2025-01-31' AS Date), N'8690123456789', N'LOR001', 
 0.25, 0.25, N'Şeffaf', N'Çiçek', 10, 5, N'/images/products/loreal-elvive-sampuan.jpg', 
 N'/images/products/loreal-elvive-sampuan-1.jpg,/images/products/loreal-elvive-sampuan-2.jpg', 
 N'/videos/loreal-elvive-sampuan.mp4', N'L''Oreal Elvive Şampuan', N'Normal saçlar için besleyici şampuan', 
 N'şampuan,loreal,saç bakımı', 1, 0, 1, 1, 4.5, 25, 150, 500, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

(2,6, 2, N'Schwarzkopf BC Şampuan - Kuru Saçlar', N'schwarzkopf-bc-sampuan-kuru', 
 N'Kuru saçlar için nemlendirici şampuan', N'Schwarzkopf BC şampuanı, kuru saçlar için özel nemlendirici formülü ile saçları besler ve yumuşaklık kazandırır.', 
 N'250ml, Keratin içerir, Paraben içermez', N'Kuru ve yıpranmış saçlar için', N'Aqua, Sodium Laureth Sulfate, Keratin', 
 N'Islak saça uygulayın, masaj yapın ve durulayın', 55.00, 35.00, 45.00, 
 CAST(N'2025-01-15' AS Date), CAST(N'2025-02-15' AS Date), N'8690123456790', N'SCH001',         i   
 0.25, 0.25, N'Şeffaf', N'Vanilya', 8, 4, N'/images/products/schwarzkopf-bc-sampuan.jpg', 
 N'/images/products/schwarzkopf-bc-sampuan-1.jpg,/images/products/schwarzkopf-bc-sampuan-2.jpg', 
 NULL, N'Schwarzkopf BC Şampuan', N'Kuru saçlar için nemlendirici şampuan', 
 N'şampuan,schwarzkopf,kuru saç', 1, 1, 1, 1, 4.3, 18, 95, 320, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

(3,6, 29, N'Pantene Pro-V Şampuan - Saç Dökülmesi', N'pantene-pro-v-sampuan-dokulme', 
 N'Saç dökülmesine karşı güçlendirici şampuan', N'Pantene Pro-V şampuanı, saç dökülmesine karşı özel formülü ile saçları güçlendirir ve köklerini besler.', 
 N'400ml, Vitamin B5 içerir, Dermatolojik test edilmiş', N'Saç dökülmesi problemi olanlar için', N'Aqua, Sodium Laureth Sulfate, Panthenol', 
 N'Günlük kullanım için uygundur', 35.00, 25.00, 30.00, 
 NULL, NULL, N'8690123456791', N'PAN001', 
 0.40, 0.40, N'Şeffaf', N'Nötr', 15, 8, N'/images/products/pantene-pro-v-sampuan.jpg', 
 N'/images/products/pantene-pro-v-sampuan-1.jpg', 
 NULL, N'Pantene Pro-V Şampuan', N'Saç dökülmesine karşı güçlendirici şampuan', 
 N'şampuan,pantene,saç dökülmesi', 1, 0, 0, 1, 4.2, 32, 200, 750, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

-- Saç Kremleri
(4,7, 1, N'L''Oreal Elvive Saç Kremi - Normal Saçlar', N'loreal-elvive-sac-kremi-normal', 
 N'Normal saçlar için besleyici saç kremi', N'L''Oreal Elvive saç kremi, normal saçlar için özel formülü ile saçları besler ve yumuşaklık kazandırır.', 
 N'200ml, Kolay durulanır, Paraben içermez', N'Şampuan sonrası kullanım', N'Aqua, Cetearyl Alcohol, Dimethicone', 
 N'Şampuan sonrası uygulayın, 2-3 dakika bekleyin ve durulayın', 40.00, 28.00, 32.00, 
 CAST(N'2025-01-01' AS Date), CAST(N'2025-01-31' AS Date), N'8690123456792', N'LOR002', 
 0.20, 0.20, N'Beyaz', N'Çiçek', 12, 6, N'/images/products/loreal-elvive-krem.jpg', 
 N'/images/products/loreal-elvive-krem-1.jpg,/images/products/loreal-elvive-krem-2.jpg', 
 NULL, N'L''Oreal Elvive Saç Kremi', N'Normal saçlar için besleyici saç kremi', 
 N'saç kremi,loreal,bakım', 1, 0, 1, 1, 4.4, 28, 180, 420, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

(5,7, 7, N'Moroccanoil Treatment', N'moroccanoil-treatment', 
 N'Argan yağı bazlı saç bakım ürünü', N'Moroccanoil Treatment, %100 doğal argan yağı ile saçları besler, parlaklık kazandırır ve ısıya karşı korur.', 
 N'100ml, %100 doğal argan yağı, Isı koruması', N'Islak veya kuru saça uygulanabilir', N'Argania Spinosa Kernel Oil, Linseed Extract', 
 N'Islak saça uygulayın, kurutun ve şekillendirin', 180.00, 120.00, 150.00, 
 CAST(N'2025-01-10' AS Date), CAST(N'2025-02-10' AS Date), N'8690123456793', N'MOR001', 
 0.10, 0.10, N'Altın', N'Argan', 6, 3, N'/images/products/moroccanoil-treatment.jpg', 
 N'/images/products/moroccanoil-treatment-1.jpg,/images/products/moroccanoil-treatment-2.jpg', 
 N'/videos/moroccanoil-treatment.mp4', N'Moroccanoil Treatment', N'Argan yağı bazlı saç bakım ürünü', 
 N'argan yağı,moroccanoil,saç bakımı', 1, 1, 1, 1, 4.8, 45, 85, 280, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

-- Saç Boyaları
(6,9, 2, N'Schwarzkopf Igora Royal Boya - Koyu Kahverengi', N'schwarzkopf-igora-royal-koyu-kahve', 
 N'Profesyonel kalıcı saç boyası', N'Schwarzkopf Igora Royal boyası, profesyonel kalıcı renk verir. Saçları besler ve parlaklık kazandırır.', 
 N'60ml, %100 gri örtücü, Amonyak içerir', N'Profesyonel kullanım için', N'Aqua, Ammonium Hydroxide, Resorcinol', 
 N'Profesyonel kuaför tarafından uygulanmalıdır', 85.00, 60.00, 70.00, 
 CAST(N'2025-01-05' AS Date), CAST(N'2025-02-05' AS Date), N'8690123456794', N'SCH002', 
 0.06, 0.06, N'Koyu Kahverengi', N'Nötr', 20, 10, N'/images/products/schwarzkopf-igora-royal.jpg', 
 N'/images/products/schwarzkopf-igora-royal-1.jpg', 
 NULL, N'Schwarzkopf Igora Royal Boya', N'Profesyonel kalıcı saç boyası', 
 N'saç boyası,schwarzkopf,kalıcı', 1, 0, 1, 1, 4.6, 22, 120, 380, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

(7,9, 1, N'L''Oreal Majirel Boya - Sarı Blond', N'loreal-majirel-sari-blond', 
 N'Profesyonel saç boyası', N'L''Oreal Majirel boyası, profesyonel renk verir ve saçları besler.', 
 N'60ml, %100 gri örtücü, Besleyici formül', N'Profesyonel kullanım için', N'Aqua, Ammonium Hydroxide, Resorcinol', 
 N'Profesyonel kuaför tarafından uygulanmalıdır', 90.00, 65.00, 75.00, 
 CAST(N'2025-01-08' AS Date), CAST(N'2025-02-08' AS Date), N'8690123456795', N'LOR003', 
 0.06, 0.06, N'Sarı Blond', N'Nötr', 18, 9, N'/images/products/loreal-majirel.jpg', 
 N'/images/products/loreal-majirel-1.jpg,/images/products/loreal-majirel-2.jpg', 
 NULL, N'L''Oreal Majirel Boya', N'Profesyonel saç boyası', 
 N'saç boyası,loreal,profesyonel', 1, 1, 1, 1, 4.5, 35, 95, 450, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

-- Highlight Ürünleri
(8,11, 3, N'Wella Blondor Highlight Powder', N'wella-blondor-highlight-powder', 
 N'Profesyonel highlight tozu', N'Wella Blondor highlight tozu, profesyonel highlight işlemleri için özel olarak formüle edilmiştir.', 
 N'500g, Profesyonel kalite, Hızlı açılma', N'Profesyonel highlight işlemleri için', N'Ammonium Persulfate, Potassium Persulfate', 
 N'Profesyonel kuaför tarafından kullanılmalıdır', 120.00, 85.00, 100.00, 
 CAST(N'2025-01-12' AS Date), CAST(N'2025-02-12' AS Date), N'8690123456796', N'WEL001', 
 0.50, 0.50, N'Beyaz', N'Nötr', 8, 4, N'/images/products/wella-blondor.jpg', 
 N'/images/products/wella-blondor-1.jpg', 
 NULL, N'Wella Blondor Highlight Powder', N'Profesyonel highlight tozu', 
 N'highlight,wella,profesyonel', 1, 1, 1, 1, 4.7, 15, 45, 180, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

-- Cilt Bakım Ürünleri
(9,12, 9, N'La Mer The Moisturizing Cream', N'la-mer-moisturizing-cream', 
 N'Lüks nemlendirici krem', N'La Mer nemlendirici kremi, lüks cilt bakımı için özel formülü ile cildi besler ve gençleştirir.', 
 N'30ml, Deniz yosunu özü, Anti-aging', N'Geceleri kullanım için ideal', N'Seaweed Extract, Mineral Oil, Glycerin', 
 N'Temiz cilde uygulayın ve masaj yapın', 850.00, 600.00, 750.00, 
 CAST(N'2025-01-20' AS Date), CAST(N'2025-02-20' AS Date), N'8690123456797', N'LAM001', 
 0.03, 0.03, N'Beyaz', N'Deniz', 3, 2, N'/images/products/la-mer-cream.jpg', 
 N'/images/products/la-mer-cream-1.jpg,/images/products/la-mer-cream-2.jpg', 
 N'/videos/la-mer-cream.mp4', N'La Mer Nemlendirici Krem', N'Lüks nemlendirici krem', 
 N'la mer,nemlendirici,lüks', 1, 0, 1, 1, 4.9, 8, 12, 85, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

(10,12, 11, N'Estée Lauder Advanced Night Repair', N'estee-lauder-advanced-night-repair', 
 N'Gece onarım serumu', N'Estée Lauder Advanced Night Repair serumu, gece boyunca cildi onarır ve gençleştirir.', 
 N'30ml, Anti-aging serum, Gece kullanımı', N'Gece rutini için ideal', N'Bifida Ferment Lysate, Hyaluronic Acid', 
 N'Temiz cilde uygulayın, nemlendirici ile takip edin', 450.00, 320.00, 380.00, 
 CAST(N'2025-01-18' AS Date), CAST(N'2025-02-18' AS Date), N'8690123456798', N'EST001', 
 0.03, 0.03, N'Şeffaf', N'Nötr', 5, 3, N'/images/products/estee-lauder-serum.jpg', 
 N'/images/products/estee-lauder-serum-1.jpg', 
 NULL, N'Estée Lauder Advanced Night Repair', N'Gece onarım serumu', 
 N'estee lauder,serum,anti-aging', 1, 1, 1, 1, 4.6, 18, 35, 220, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

-- Makiyaj Ürünleri
(11,15, 13, N'MAC Studio Fix Fluid Foundation', N'mac-studio-fix-fluid-foundation', 
 N'Profesyonel fondöten', N'MAC Studio Fix Fluid fondöteni, profesyonel kalite ve uzun süre kalıcılık sunar.', 
 N'30ml, SPF 15, 40 farklı ton', N'Profesyonel makyaj için', N'Cyclopentasiloxane, Dimethicone, Titanium Dioxide', 
 N'Temiz cilde uygulayın ve yayın', 180.00, 130.00, 150.00, 
 CAST(N'2025-01-25' AS Date), CAST(N'2025-02-25' AS Date), N'8690123456799', N'MAC001', 
 0.03, 0.03, N'NC20', N'Nötr', 12, 6, N'/images/products/mac-studio-fix.jpg', 
 N'/images/products/mac-studio-fix-1.jpg,/images/products/mac-studio-fix-2.jpg', 
 NULL, N'MAC Studio Fix Fluid Foundation', N'Profesyonel fondöten', 
 N'mac,fondöten,profesyonel', 1, 0, 1, 1, 4.4, 42, 180, 650, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

(12,18, 13, N'MAC Ruby Woo Ruj', N'mac-ruby-woo-ruj', 
 N'Klasik kırmızı ruj', N'MAC Ruby Woo ruju, klasik kırmızı tonu ile dudakları vurgular.', 
 N'3g, Mat finish, Uzun süre kalıcı', N'Özel günler için ideal', N'Ricinus Communis Seed Oil, Carnauba Wax', 
 N'Dudaklara uygulayın', 95.00, 70.00, 80.00, 
 CAST(N'2025-01-22' AS Date), CAST(N'2025-02-22' AS Date), N'8690123456800', N'MAC002', 
 0.003, 0.003, N'Kırmızı', N'Nötr', 20, 10, N'/images/products/mac-ruby-woo.jpg', 
 N'/images/products/mac-ruby-woo-1.jpg', 
 NULL, N'MAC Ruby Woo Ruj', N'Klasik kırmızı ruj', 
 N'mac,ruj,kırmızı', 1, 1, 1, 1, 4.5, 55, 250, 800, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

-- Kuaför Aletleri
(13,19, 25, N'Wahl Professional Clipper', N'wahl-professional-clipper', 
 N'Profesyonel saç kesim makinesi', N'Wahl Professional clipper, profesyonel kuaförler için tasarlanmış yüksek kaliteli saç kesim makinesi.', 
 N'Kablosuz, 2 saatlik pil ömrü, Titreşim azaltma', N'Profesyonel saç kesimi için', N'Paslanmaz çelik bıçaklar', 
 N'Profesyonel kullanım için tasarlanmıştır', 450.00, 320.00, 380.00, 
 CAST(N'2025-01-30' AS Date), CAST(N'2025-02-28' AS Date), N'8690123456801', N'WAH001', 
 0.80, 0.80, N'Siyah', N'Nötr', 5, 3, N'/images/products/wahl-clipper.jpg', 
 N'/images/products/wahl-clipper-1.jpg,/images/products/wahl-clipper-2.jpg', 
 N'/videos/wahl-clipper.mp4', N'Wahl Professional Clipper', N'Profesyonel saç kesim makinesi', 
 N'wahl,clipper,profesyonel', 1, 1, 1, 1, 4.8, 12, 25, 120, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi'),

    (14,20, 28, N'Babyliss Pro Fön Makinesi', N'babyliss-pro-fon-makinesi', 
 N'Profesyonel fön makinesi', N'Babyliss Pro fön makinesi, profesyonel kuaförler için yüksek performanslı fön makinesi.', 
 N'2000W güç, İyon teknolojisi, Soğuk hava', N'Profesyonel saç şekillendirme için', N'Seramik kaplama, Titanyum teknolojisi', 
 N'Profesyonel kullanım için tasarlanmıştır', 380.00, 270.00, 320.00, 
 CAST(N'2025-01-28' AS Date), CAST(N'2025-02-28' AS Date), N'8690123456802', N'BAB001', 
 0.60, 0.60, N'Pembe', N'Nötr', 4, 2, N'/images/products/babyliss-fon.jpg', 
 N'/images/products/babyliss-fon-1.jpg', 
 NULL, N'Babyliss Pro Fön Makinesi', N'Profesyonel fön makinesi', 
 N'babyliss,fön,profesyonel', 1, 0, 1, 1, 4.6, 8, 18, 95, 
 CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-01T09:00:00' AS DateTime), 1, N'Onaylandi')

GO

SET IDENTITY_INSERT [dbo].[Urunler] OFF
GO

PRINT 'Ürünler tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
