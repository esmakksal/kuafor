-- Kullanıcılar Tablosu Insert Verileri
USE [KuaforSistemi]
GO

-- Mevcut verileri temizle
DELETE FROM [dbo].[Kullanicilar]
GO

-- Kullanıcı verilerini ekle
SET IDENTITY_INSERT [dbo].[Kullanicilar] ON
GO

INSERT INTO [dbo].[Kullanicilar] (
    [KullaniciId], [IsletmeId], [KullaniciAdi], [Email], [Sifre], [SifreSalt], [AdSoyad], [Telefon], 
    [DogumTarihi], [Cinsiyet], [ProfilFotoUrl], [Rol], [Uzmanlik], [Deneyim], 
    [SonGirisTarihi], [SifreResetToken], [SifreResetSuresi], [EmailOnayToken], 
    [EmailOnaylandi], [IkiFaktorAktif], [KayitTarihi], [SonGuncelleme], [Aktif], 
    [OlusturanKullaniciId], [GuncelleyenKullaniciId], [SilenKullaniciId], [SilindiMi], [SilinmeTarihi]
) VALUES
-- Sistem Admin
(1,1, N'admin', N'admin@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt123', N'Esma Yılmaz', N'0212 555 0101', 
 CAST(N'1985-05-15' AS Date), N'Kadın', N'/images/profiles/admin.jpg', N'SistemAdmin', N'Sistem Yönetimi', 10, 
 CAST(N'2025-01-15T10:30:00' AS DateTime), NULL, NULL, N'token123', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T10:30:00' AS DateTime), 1, 
 1, 1, NULL, 0, NULL),

-- İşletme Sahibi
(2,1, N'esma_yilmaz', N'esma@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt124', N'Esma Yılmaz', N'0212 555 0102', 
 CAST(N'1985-05-15' AS Date), N'Kadın', N'/images/profiles/esma.jpg', N'IsletmeAdmin', N'Kuaförlük', 15, 
 CAST(N'2025-01-15T09:15:00' AS DateTime), NULL, NULL, N'token124', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T09:15:00' AS DateTime), 1, 
 1, 1, NULL, 0, NULL),

-- Ana Salon Kuaförleri
(3,1, N'ayse_demir', N'ayse@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt125', N'Ayşe Demir', N'0212 555 0103', 
 CAST(N'1990-03-20' AS Date), N'Kadın', N'/images/profiles/ayse.jpg', N'Kuafor', N'Saç Kesimi, Boyama', 8, 
 CAST(N'2025-01-15T08:45:00' AS DateTime), NULL, NULL, N'token125', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T08:45:00' AS DateTime), 1, 
 2, 2, NULL, 0, NULL),

(4,1, N'fatma_kaya', N'fatma@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt126', N'Fatma Kaya', N'0212 555 0104', 
 CAST(N'1988-07-12' AS Date), N'Kadın', N'/images/profiles/fatma.jpg', N'Kuafor', N'Highlight, Balayage', 10, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), NULL, NULL, N'token126', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1, 
 2, 2, NULL, 0, NULL),

(5,1, N'zeynep_ozturk', N'zeynep@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt127', N'Zeynep Öztürk', N'0212 555 0105', 
 CAST(N'1992-11-08' AS Date), N'Kadın', N'/images/profiles/zeynep.jpg', N'Kuafor', N'Saç Bakımı, Keratin', 6, 
 CAST(N'2025-01-15T10:00:00' AS DateTime), NULL, NULL, N'token127', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T10:00:00' AS DateTime), 1, 
 2, 2, NULL, 0, NULL),

-- Ana Salon Çalışanları
(6,1, N'mehmet_celik', N'mehmet@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt128', N'Mehmet Çelik', N'0212 555 0106', 
 CAST(N'1987-04-25' AS Date), N'Erkek', N'/images/profiles/mehmet.jpg', N'Calisan', N'Saç Yıkama, Şekillendirme', 5, 
 CAST(N'2025-01-15T08:30:00' AS DateTime), NULL, NULL, N'token128', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T08:30:00' AS DateTime), 1, 
 2, 2, NULL, 0, NULL),

(7,1, N'elif_yildiz', N'elif@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt129', N'Elif Yıldız', N'0212 555 0107', 
 CAST(N'1995-09-14' AS Date), N'Kadın', N'/images/profiles/elif.jpg', N'Calisan', N'Makyaj, Kaş Bakımı', 3, 
 CAST(N'2025-01-15T09:30:00' AS DateTime), NULL, NULL, N'token129', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-15T09:30:00' AS DateTime), 1, 
 2, 2, NULL, 0, NULL),

-- Beşiktaş Şube
    (8,1, N'deniz_aksoy', N'deniz@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt130', N'Deniz Aksoy', N'0212 555 0108', 
 CAST(N'1989-12-03' AS Date), N'Kadın', N'/images/profiles/deniz.jpg', N'IsletmeAdmin', N'Kuaförlük', 12, 
 CAST(N'2025-01-15T08:00:00' AS DateTime), NULL, NULL, N'token130', 
 1, 0, CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T08:00:00' AS DateTime), 1, 
 1, 1, NULL, 0, NULL),

(9,1, N'selin_karaca', N'selin@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt131', N'Selin Karaca', N'0212 555 0109', 
 CAST(N'1991-06-18' AS Date), N'Kadın', N'/images/profiles/selin.jpg', N'Kuafor', N'Saç Kesimi, Boyama', 7, 
 CAST(N'2025-01-15T09:15:00' AS DateTime), NULL, NULL, N'token131', 
 1, 0, CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:15:00' AS DateTime), 1, 
 8, 8, NULL, 0, NULL),

(10,1, N'berkay_sahin', N'berkay@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt132', N'Berkay Şahin', N'0212 555 0110', 
 CAST(N'1993-02-28' AS Date), N'Erkek', N'/images/profiles/berkay.jpg', N'Kuafor', N'Erkek Saç Kesimi', 4, 
 CAST(N'2025-01-15T10:30:00' AS DateTime), NULL, NULL, N'token132', 
 1, 0, CAST(N'2025-01-15T09:00:00' AS DateTime), CAST(N'2025-01-15T10:30:00' AS DateTime), 1, 
 8, 8, NULL, 0, NULL),

-- Şişli Şube
(11,1, N'gizem_ozkan', N'gizem@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt133', N'Gizem Özkan', N'0212 555 0111', 
 CAST(N'1986-08-22' AS Date), N'Kadın', N'/images/profiles/gizem.jpg', N'IsletmeAdmin', N'Kuaförlük', 14, 
 CAST(N'2025-01-15T07:45:00' AS DateTime), NULL, NULL, N'token133', 
 1, 0, CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-01-15T07:45:00' AS DateTime), 1, 
 1, 1, NULL, 0, NULL),

(12,1, N'emre_yilmaz', N'emre@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt134', N'Emre Yılmaz', N'0212 555 0112', 
 CAST(N'1990-01-10' AS Date), N'Erkek', N'/images/profiles/emre.jpg', N'Kuafor', N'Saç Kesimi, Sakal Bakımı', 9, 
 CAST(N'2025-01-15T08:15:00' AS DateTime), NULL, NULL, N'token134', 
 1, 0, CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-01-15T08:15:00' AS DateTime), 1, 
 11, 11, NULL, 0, NULL),

(13,1, N'pinar_koc', N'pinar@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt135', N'Pınar Koç', N'0212 555 0113', 
 CAST(N'1994-05-05' AS Date), N'Kadın', N'/images/profiles/pinar.jpg', N'Kuafor', N'Highlight, Ombre', 5, 
 CAST(N'2025-01-15T09:45:00' AS DateTime), NULL, NULL, N'token135', 
 1, 0, CAST(N'2025-02-01T09:00:00' AS DateTime), CAST(N'2025-01-15T09:45:00' AS DateTime), 1, 
 11, 11, NULL, 0, NULL),

-- Ankara Şube
(14,1, N'canan_arslan', N'canan@guzellikmerkezi.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt136', N'Canan Arslan', N'0312 555 0114', 
 CAST(N'1983-10-30' AS Date), N'Kadın', N'/images/profiles/canan.jpg', N'IsletmeAdmin', N'Kuaförlük', 16, 
 CAST(N'2025-01-15T08:30:00' AS DateTime), NULL, NULL, N'token136', 
 1, 0, CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-01-15T08:30:00' AS DateTime), 1, 
 1, 1, NULL, 0, NULL),

(15,1, N'ozlem_demir', N'ozlem@guzellikmerkezi.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt137', N'Özlem Demir', N'0312 555 0115', 
 CAST(N'1988-03-15' AS Date), N'Kadın', N'/images/profiles/ozlem.jpg', N'Kuafor', N'Saç Bakımı, Keratin', 11, 
 CAST(N'2025-01-15T09:00:00' AS DateTime), NULL, NULL, N'token137', 
 1, 0, CAST(N'2025-02-15T09:00:00' AS DateTime), CAST(N'2025-01-15T09:00:00' AS DateTime), 1, 
 14, 14, NULL, 0, NULL),

-- Üsküdar Mahalle Kuaförü
(16,1, N'ahmet_yildirim', N'ahmet@mahallekuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt138', N'Ahmet Yıldırım', N'0216 555 0116', 
 CAST(N'1975-12-20' AS Date), N'Erkek', N'/images/profiles/ahmet.jpg', N'IsletmeAdmin', N'Kuaförlük', 25, 
 CAST(N'2025-01-15T07:30:00' AS DateTime), NULL, NULL, N'token138', 
 1, 0, CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-01-15T07:30:00' AS DateTime), 1, 
 1, 1, NULL, 0, NULL),

(17,1, N'sevim_kaya', N'sevim@mahallekuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt139', N'Sevim Kaya', N'0216 555 0117', 
 CAST(N'1980-07-08' AS Date), N'Kadın', N'/images/profiles/sevim.jpg', N'Kuafor', N'Saç Kesimi, Boyama', 20, 
 CAST(N'2025-01-15T08:00:00' AS DateTime), NULL, NULL, N'token139', 
 1, 0, CAST(N'2025-03-01T08:00:00' AS DateTime), CAST(N'2025-01-15T08:00:00' AS DateTime), 1, 
 16, 16, NULL, 0, NULL),

-- Pasif Kullanıcılar
(18,1,    N'emine_ozturk', N'emine@esmakuafor.com', N'$2a$11$K8Z1fQ8hQ8hQ8hQ8hQ8hQO', N'salt140', N'Emine Öztürk', N'0212 555 0118', 
 CAST(N'1996-04-12' AS Date), N'Kadın', N'/images/profiles/emine.jpg', N'Calisan', N'Saç Yıkama', 2, 
 CAST(N'2025-01-10T09:00:00' AS DateTime), NULL, NULL, N'token140', 
 1, 0, CAST(N'2025-01-01T09:00:00' AS DateTime), CAST(N'2025-01-10T09:00:00' AS DateTime), 0, 
 2, 2, 2, 1, CAST(N'2025-01-12T10:00:00' AS DateTime2))

GO

SET IDENTITY_INSERT [dbo].[Kullanicilar] OFF
GO

PRINT 'Kullanıcılar tablosuna ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' kayıt eklendi.'
