-- Ürün Yorumları Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[UrunYorumlari]
GO

-- Ürün yorumu verilerini ekle
SET IDENTITY_INSERT [dbo].[UrunYorumlari] ON
GO

INSERT INTO [dbo].[UrunYorumlari] (
    [YorumId], [UrunId], [MusteriId], [Puan], [Yorum], [YorumTarihi], [Onaylandi]
) VALUES
-- L'Oreal Elvive Şampuan Yorumları
(1, 1, 5, N'Çok memnun kaldım! Saçlarım çok yumuşak ve parlak oldu. Kesinlikle tavsiye ederim.', CAST(N'2025-01-06T10:00:00' AS DateTime), 1),
(1, 2, 4, N'Güzel bir şampuan, saçlarımı temizliyor ama biraz pahalı.', CAST(N'2025-01-09T14:30:00' AS DateTime), 1),
(1, 3, 5, N'Mükemmel! Saçlarımın kalitesi çok arttı. Tekrar alacağım.', CAST(N'2025-01-11T16:45:00' AS DateTime), 1),
(1, 4, 3, N'Fena değil ama beklediğim kadar etkili olmadı.', CAST(N'2025-01-07T12:20:00' AS DateTime), 1),
(1, 5, 4, N'İyi bir ürün, saçlarımı besliyor.', CAST(N'2025-01-15T09:30:00' AS DateTime), 1),

-- Schwarzkopf BC Şampuan Yorumları
(2, 6, 5, N'Kuru saçlarım için mükemmel! Çok nemlendirici.', CAST(N'2025-01-10T11:15:00' AS DateTime), 1),
(2, 7, 4, N'Güzel bir şampuan, saçlarım yumuşak oldu.', CAST(N'2025-01-12T15:45:00' AS DateTime), 1),
(2, 8, 5, N'Çok memnunum! Saçlarımın kalitesi çok arttı.', CAST(N'2025-01-14T17:20:00' AS DateTime), 1),
(2, 9, 3, N'Beklediğim kadar etkili olmadı.', CAST(N'2025-01-08T13:10:00' AS DateTime), 1),
(2, 10, 4, N'İyi bir ürün, tekrar alabilirim.', CAST(N'2025-01-13T10:30:00' AS DateTime), 1),

-- Pantene Pro-V Şampuan Yorumları
(3, 11, 4, N'Saç dökülmesi için iyi bir ürün, etkisini görmeye başladım.', CAST(N'2025-01-08T14:20:00' AS DateTime), 1),
(3, 12, 3, N'Fena değil ama çok etkili olmadı.', CAST(N'2025-01-09T16:45:00' AS DateTime), 1),
(3, 13, 4, N'Uygun fiyatlı ve kaliteli bir ürün.', CAST(N'2025-01-12T11:30:00' AS DateTime), 1),
(3, 14, 5, N'Çok memnunum! Saç dökülmem azaldı.', CAST(N'2025-01-15T08:15:00' AS DateTime), 1),
(3, 15, 4, N'İyi bir şampuan, tavsiye ederim.', CAST(N'2025-01-06T12:45:00' AS DateTime), 1),

-- L'Oreal Elvive Saç Kremi Yorumları
(4, 1, 5, N'Mükemmel bir saç kremi! Saçlarım çok yumuşak oldu.', CAST(N'2025-01-07T09:30:00' AS DateTime), 1),
(4, 2, 4, N'Güzel bir krem, saçlarımı besliyor.', CAST(N'2025-01-10T15:20:00' AS DateTime), 1),
(4, 3, 5, N'Çok memnunum! Kesinlikle tekrar alacağım.', CAST(N'2025-01-12T17:10:00' AS DateTime), 1),
(4, 4, 3, N'Fena değil ama beklediğim kadar etkili olmadı.', CAST(N'2025-01-08T11:45:00' AS DateTime), 1),
(4, 5, 4, N'İyi bir ürün, saçlarımı yumuşatıyor.', CAST(N'2025-01-16T10:00:00' AS DateTime), 1),

-- Moroccanoil Treatment Yorumları
(5, 6, 5, N'Harika bir ürün! Saçlarım çok parlak ve yumuşak oldu.', CAST(N'2025-01-11T12:30:00' AS DateTime), 1),
(5, 7, 5, N'Mükemmel! Argan yağının etkisini hissediyorum.', CAST(N'2025-01-13T14:45:00' AS DateTime), 1),
(5, 8, 4, N'Güzel bir ürün ama biraz pahalı.', CAST(N'2025-01-15T16:20:00' AS DateTime), 1),
(5, 9, 5, N'Çok memnunum! Saçlarımın kalitesi çok arttı.', CAST(N'2025-01-09T18:15:00' AS DateTime), 1),
(5, 10, 4, N'İyi bir ürün, tekrar alabilirim.', CAST(N'2025-01-14T13:30:00' AS DateTime), 1),

-- Schwarzkopf Igora Royal Boya Yorumları
(6, 11, 4, N'Profesyonel bir boya, renk kalıcı.', CAST(N'2025-01-09T15:20:00' AS DateTime), 1),
(6, 12, 5, N'Mükemmel! Renk çok güzel ve kalıcı.', CAST(N'2025-01-11T17:45:00' AS DateTime), 1),
(6, 13, 3, N'Fena değil ama beklediğim kadar kalıcı olmadı.', CAST(N'2025-01-08T14:10:00' AS DateTime), 1),
(6, 14, 4, N'İyi bir boya, renk güzel.', CAST(N'2025-01-12T16:30:00' AS DateTime), 1),
(6, 15, 5, N'Çok memnunum! Renk çok güzel oldu.', CAST(N'2025-01-15T11:15:00' AS DateTime), 1),

-- L'Oreal Majirel Boya Yorumları
(7, 16, 4, N'Güzel bir boya, renk kalıcı.', CAST(N'2025-01-10T13:25:00' AS DateTime), 1),
(7, 17, 5, N'Mükemmel! Renk çok güzel ve parlak.', CAST(N'2025-01-12T15:40:00' AS DateTime), 1),
(7, 18, 3, N'Beklediğim kadar etkili olmadı.', CAST(N'2025-01-09T12:15:00' AS DateTime), 1),
(7, 1, 4, N'İyi bir ürün, tekrar alabilirim.', CAST(N'2025-01-13T14:50:00' AS DateTime), 1),
(7, 2, 5, N'Çok memnunum! Renk çok güzel oldu.', CAST(N'2025-01-16T09:20:00' AS DateTime), 1),

-- Wella Blondor Highlight Powder Yorumları
(8, 3, 5, N'Profesyonel highlight ürünü, çok etkili.', CAST(N'2025-01-11T16:35:00' AS DateTime), 1),
(8, 4, 4, N'Güzel bir ürün, highlight yapmak için ideal.', CAST(N'2025-01-13T18:20:00' AS DateTime), 1),
(8, 5, 5, N'Mükemmel! Highlight çok güzel oldu.', CAST(N'2025-01-15T10:45:00' AS DateTime), 1),
(8, 6, 3, N'Fena değil ama beklediğim kadar etkili olmadı.', CAST(N'2025-01-08T15:30:00' AS DateTime), 1),
(8, 7, 4, N'İyi bir ürün, tekrar alabilirim.', CAST(N'2025-01-14T12:15:00' AS DateTime), 1),

-- La Mer The Moisturizing Cream Yorumları
(9, 8, 5, N'Lüks bir ürün! Cildim çok yumuşak oldu.', CAST(N'2025-01-12T19:10:00' AS DateTime), 1),
(9, 9, 5, N'Mükemmel! Cilt bakımı için harika.', CAST(N'2025-01-14T21:25:00' AS DateTime), 1),
(9, 10, 4, N'Güzel bir krem ama çok pahalı.', CAST(N'2025-01-11T17:40:00' AS DateTime), 1),
(9, 11, 5, N'Çok memnunum! Cildimin kalitesi arttı.', CAST(N'2025-01-13T20:15:00' AS DateTime), 1),
(9, 12, 4, N'İyi bir ürün ama fiyatı yüksek.', CAST(N'2025-01-16T11:30:00' AS DateTime), 1),

-- Estée Lauder Advanced Night Repair Yorumları
(10, 13, 5, N'Gece serumu olarak mükemmel! Cildim çok iyileşti.', CAST(N'2025-01-10T22:45:00' AS DateTime), 1),
(10, 14, 4, N'Güzel bir serum, cildimi besliyor.', CAST(N'2025-01-12T23:20:00' AS DateTime), 1),
(10, 15, 5, N'Çok memnunum! Anti-aging etkisi var.', CAST(N'2025-01-14T21:35:00' AS DateTime), 1),
(10, 16, 3, N'Fena değil ama beklediğim kadar etkili olmadı.', CAST(N'2025-01-09T20:50:00' AS DateTime), 1),
(10, 17, 4, N'İyi bir ürün, tekrar alabilirim.', CAST(N'2025-01-15T19:15:00' AS DateTime), 1),

-- MAC Studio Fix Fluid Foundation Yorumları
(11, 18, 4, N'Profesyonel fondöten, kapatıcılığı iyi.', CAST(N'2025-01-11T14:20:00' AS DateTime), 1),
(11, 19, 5, N'Mükemmel! Uzun süre kalıcı.', CAST(N'2025-01-13T16:35:00' AS DateTime), 1),
(11, 20, 3, N'Fena değil ama beklediğim kadar kalıcı olmadı.', CAST(N'2025-01-08T15:45:00' AS DateTime), 1),
(11, 1, 4, N'İyi bir fondöten, tekrar alabilirim.', CAST(N'2025-01-14T17:10:00' AS DateTime), 1),
(11, 2, 5, N'Çok memnunum! Renk uyumu mükemmel.', CAST(N'2025-01-16T12:25:00' AS DateTime), 1),

-- MAC Ruby Woo Ruj Yorumları
(12, 3, 5, N'Klasik kırmızı ruj! Çok güzel renk.', CAST(N'2025-01-12T18:30:00' AS DateTime), 1),
(12, 4, 4, N'Güzel bir ruj, uzun süre kalıcı.', CAST(N'2025-01-14T20:15:00' AS DateTime), 1),
(12, 5, 5, N'Mükemmel! Özel günler için ideal.', CAST(N'2025-01-16T14:40:00' AS DateTime), 1),
(12, 6, 3, N'Fena değil ama beklediğim kadar kalıcı olmadı.', CAST(N'2025-01-09T16:55:00' AS DateTime), 1),
(12, 7, 4, N'İyi bir ruj, tekrar alabilirim.', CAST(N'2025-01-15T19:20:00' AS DateTime), 1),

-- Wahl Professional Clipper Yorumları
(13, 8, 5, N'Profesyonel clipper! Çok kaliteli.', CAST(N'2025-01-10T11:45:00' AS DateTime), 1),
(13, 9, 4, N'Güzel bir makine, saç kesimi için ideal.', CAST(N'2025-01-12T13:20:00' AS DateTime), 1),
(13, 10, 5, N'Mükemmel! Kablosuz kullanım çok pratik.', CAST(N'2025-01-14T15:35:00' AS DateTime), 1),
(13, 11, 3, N'Fena değil ama beklediğim kadar güçlü olmadı.', CAST(N'2025-01-08T12:10:00' AS DateTime), 1),
(13, 12, 4, N'İyi bir ürün, tekrar alabilirim.', CAST(N'2025-01-15T16:25:00' AS DateTime), 1),

-- Babyliss Pro Fön Makinesi Yorumları
(14, 13, 4, N'Profesyonel fön makinesi, iyi performans.', CAST(N'2025-01-11T17:50:00' AS DateTime), 1),
(14, 14, 5, N'Mükemmel! Saç şekillendirme için harika.', CAST(N'2025-01-13T19:35:00' AS DateTime), 1),
(14, 15, 4, N'Güzel bir makine, tekrar alabilirim.', CAST(N'2025-01-15T21:20:00' AS DateTime), 1),
(14, 16, 3, N'Fena değil ama beklediğim kadar güçlü olmadı.', CAST(N'2025-01-09T18:45:00' AS DateTime), 1),
(14, 17, 4, N'İyi bir ürün, saç şekillendirme için uygun.', CAST(N'2025-01-16T13:15:00' AS DateTime), 1),

-- Onaylanmamış Yorumlar
(1, 18, 2, N'Çok kötü bir ürün, saçlarımı mahvetti!', CAST(N'2025-01-17T10:00:00' AS DateTime), 0),
(2, 19, 1, N'Hiç beğenmedim, para israfı.', CAST(N'2025-01-17T11:00:00' AS DateTime), 0),
(3, 20, 2, N'Beklediğimden çok daha kötü.', CAST(N'2025-01-17T12:00:00' AS DateTime), 0),

-- Bekleyen Yorumlar
(4, 1, 4, N'Güzel bir ürün, tavsiye ederim.', CAST(N'2025-01-18T14:00:00' AS DateTime), 0),
(5, 2, 5, N'Mükemmel! Kesinlikle tekrar alacağım.', CAST(N'2025-01-18T15:00:00' AS DateTime), 0),
(6, 3, 3, N'Fena değil ama beklediğim kadar iyi değil.', CAST(N'2025-01-18T16:00:00' AS DateTime), 0)

GO

SET IDENTITY_INSERT [dbo].[UrunYorumlari] OFF
GO

PRINT 'Ürün Yorumları tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
