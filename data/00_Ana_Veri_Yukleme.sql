-- Ana SQL Dosyası - Tüm Verileri Çalıştır
USE [KuaforSistemi]
GO

PRINT 'Kuaför Sistemi Veri Yükleme Başlıyor...'
PRINT '====================================='

-- 1. İşletmeler
PRINT '1. İşletmeler yükleniyor...'
:r data/01_Isletmeler.sql

-- 2. Kategoriler
PRINT '2. Kategoriler yükleniyor...'
:r data/02_Kategoriler.sql

-- 3. Markalar
PRINT '3. Markalar yükleniyor...'
:r data/03_Markalar.sql

-- 4. Kullanıcılar
PRINT '4. Kullanıcılar yükleniyor...'
:r data/04_Kullanicilar.sql

-- 5. Hizmetler
PRINT '5. Hizmetler yükleniyor...'
:r data/05_Hizmetler.sql

-- 6. Ürünler
PRINT '6. Ürünler yükleniyor...'
:r data/06_Urunler.sql

-- 7. Müşteriler
PRINT '7. Müşteriler yükleniyor...'
:r data/07_Musteriler.sql

-- 8. Stok
PRINT '8. Stok yükleniyor...'
:r data/08_Stok.sql

-- 9. Randevular
PRINT '9. Randevular yükleniyor...'
:r data/09_Randevular.sql

-- 10. Siparişler
PRINT '10. Siparişler yükleniyor...'
:r data/10_Siparisler.sql

-- 11. Sipariş Detayları
PRINT '11. Sipariş Detayları yükleniyor...'
:r data/11_SiparisDetaylari.sql

-- 12. Müşteri Sepeti
PRINT '12. Müşteri Sepeti yükleniyor...'
:r data/12_MusteriSepeti.sql

-- 13. Ödeme İşlemleri
PRINT '13. Ödeme İşlemleri yükleniyor...'
:r data/13_OdemeIslemleri.sql

-- 14. Ürün Yorumları
PRINT '14. Ürün Yorumları yükleniyor...'
:r data/14_UrunYorumlari.sql

-- 15. Kampanyalar
PRINT '15. Kampanyalar yükleniyor...'
:r data/15_Kampanyalar.sql

-- 16. Kuaför Çalışma Saatleri
PRINT '16. Kuaför Çalışma Saatleri yükleniyor...'
:r data/16_KuaforCalismaSaatleri.sql

-- 17. Randevu Slotları
PRINT '17. Randevu Slotları yükleniyor...'
:r data/17_RandevuSlotlari.sql

-- 18. Stok Hareketleri
PRINT '18. Stok Hareketleri yükleniyor...'
:r data/18_StokHareketleri.sql

PRINT '====================================='
PRINT 'Kuaför Sistemi Veri Yükleme Tamamlandı!'
PRINT '====================================='

-- Özet Bilgiler
PRINT ''
PRINT 'YÜKLENEN VERİ ÖZETİ:'
PRINT '==================='

SELECT 'İşletmeler' AS Tablo, COUNT(*) AS KayitSayisi FROM [dbo].[Isletmeler]
UNION ALL
SELECT 'Kategoriler', COUNT(*) FROM [dbo].[Kategoriler]
UNION ALL
SELECT 'Markalar', COUNT(*) FROM [dbo].[Markalar]
UNION ALL
SELECT 'Kullanıcılar', COUNT(*) FROM [dbo].[Kullanicilar]
UNION ALL
SELECT 'Hizmetler', COUNT(*) FROM [dbo].[Hizmetler]
UNION ALL
SELECT 'Ürünler', COUNT(*) FROM [dbo].[Urunler]
UNION ALL
SELECT 'Müşteriler', COUNT(*) FROM [dbo].[Musteriler]
UNION ALL
SELECT 'Stok', COUNT(*) FROM [dbo].[Stok]
UNION ALL
SELECT 'Randevular', COUNT(*) FROM [dbo].[Randevular]
UNION ALL
SELECT 'Siparişler', COUNT(*) FROM [dbo].[Siparisler]
UNION ALL
SELECT 'Sipariş Detayları', COUNT(*) FROM [dbo].[SiparisDetaylari]
UNION ALL
SELECT 'Müşteri Sepeti', COUNT(*) FROM [dbo].[MusteriSepeti]
UNION ALL
SELECT 'Ödeme İşlemleri', COUNT(*) FROM [dbo].[OdemeIslemleri]
UNION ALL
SELECT 'Ürün Yorumları', COUNT(*) FROM [dbo].[UrunYorumlari]
UNION ALL
SELECT 'Kampanyalar', COUNT(*) FROM [dbo].[Kampanyalar]
UNION ALL
SELECT 'Kuaför Çalışma Saatleri', COUNT(*) FROM [dbo].[KuaforCalismaSaatleri]
UNION ALL
SELECT 'Randevu Slotları', COUNT(*) FROM [dbo].[RandevuSlotlari]
UNION ALL
SELECT 'Stok Hareketleri', COUNT(*) FROM [dbo].[StokHareketleri]

ORDER BY Tablo

GO
