using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KuaforSistemi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Isletmeler",
                columns: table => new
                {
                    IsletmeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Sehir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Enlem = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Boylam = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AcilisSaati = table.Column<TimeSpan>(type: "time", nullable: true),
                    KapanisSaati = table.Column<TimeSpan>(type: "time", nullable: true),
                    HaftaSonuAcilis = table.Column<TimeSpan>(type: "time", nullable: true),
                    HaftaSonuKapanis = table.Column<TimeSpan>(type: "time", nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SosyalMedyaInstagram = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SosyalMedyaFacebook = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VergiNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OnayDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Beklemede"),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Isletmeler", x => x.IsletmeId);
                });

            migrationBuilder.CreateTable(
                name: "Kampanyalar",
                columns: table => new
                {
                    KampanyaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KampanyaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KampanyaKodu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    KampanyaTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IndirimOrani = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    IndirimTutari = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MaksimumIndirim = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MinimumTutar = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MaksimumTutar = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MinimumUrunSayisi = table.Column<int>(type: "int", nullable: true),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KullaniciBasinaLimit = table.Column<int>(type: "int", nullable: false),
                    ToplamKullanımLimit = table.Column<int>(type: "int", nullable: true),
                    MevcutKullanim = table.Column<int>(type: "int", nullable: false),
                    YeniMusteriMi = table.Column<bool>(type: "bit", nullable: false),
                    VipMusteriMi = table.Column<bool>(type: "bit", nullable: false),
                    BelirliKategoriler = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BelirliUrunler = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BannerResmi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AnasayfadaGoster = table.Column<bool>(type: "bit", nullable: false),
                    PopupGoster = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kampanyalar", x => x.KampanyaId);
                });

            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    KategoriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KategoriSlug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UstKategoriId = table.Column<int>(type: "int", nullable: true),
                    ResimUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    AnasayfadaGoster = table.Column<bool>(type: "bit", nullable: false),
                    PopulerMi = table.Column<bool>(type: "bit", nullable: false),
                    MetaTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.KategoriId);
                    table.ForeignKey(
                        name: "FK_Kategoriler_Kategoriler_UstKategoriId",
                        column: x => x.UstKategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "KategoriId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Markalar",
                columns: table => new
                {
                    MarkaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarkaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MarkaSlug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Ulke = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PopulerMi = table.Column<bool>(type: "bit", nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markalar", x => x.MarkaId);
                });

            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    HizmetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeId = table.Column<int>(type: "int", nullable: false),
                    HizmetAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DetayliAciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IndirimFiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Sure = table.Column<int>(type: "int", nullable: false),
                    HazirlikSuresi = table.Column<int>(type: "int", nullable: false),
                    ResimUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PopulerMi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    YeniMi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    OnlineRezervasyonAktif = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    MinYas = table.Column<int>(type: "int", nullable: true),
                    MaxYas = table.Column<int>(type: "int", nullable: true),
                    Cinsiyet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.HizmetId);
                    table.ForeignKey(
                        name: "FK_Hizmetler_Isletmeler_IsletmeId",
                        column: x => x.IsletmeId,
                        principalTable: "Isletmeler",
                        principalColumn: "IsletmeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeId = table.Column<int>(type: "int", nullable: true),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SifreSalt = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Cinsiyet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProfilFotoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Calisan"),
                    Uzmanlik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Deneyim = table.Column<int>(type: "int", nullable: true),
                    SonGirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SifreResetToken = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SifreResetSuresi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmailOnayToken = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmailOnaylandi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IkiFaktorAktif = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.KullaniciId);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Isletmeler_IsletmeId",
                        column: x => x.IsletmeId,
                        principalTable: "Isletmeler",
                        principalColumn: "IsletmeId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    MusteriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeId = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SifreSalt = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Cinsiyet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProfilFotoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Sehir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SacTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CiltTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Alerjiler = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmailBildirimi = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    SmsBildirimi = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    PazarlamaOnay = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    MusteriTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Standart"),
                    ToplamHarcama = table.Column<decimal>(type: "decimal(12,2)", nullable: false, defaultValue: 0m),
                    SonRandevuTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RandevuSayisi = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    SonGirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SifreResetToken = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SifreResetSuresi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmailOnayToken = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmailOnaylandi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.MusteriId);
                    table.ForeignKey(
                        name: "FK_Musteriler_Isletmeler_IsletmeId",
                        column: x => x.IsletmeId,
                        principalTable: "Isletmeler",
                        principalColumn: "IsletmeId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    UrunId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriId = table.Column<int>(type: "int", nullable: false),
                    MarkaId = table.Column<int>(type: "int", nullable: true),
                    UrunAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UrunSlug = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    KisaAciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DetayliAciklama = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Ozellikler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KullanimAlanlari = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Icerik = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KullanimTalimati = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SatisFiyati = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    AlisFiyati = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IndirimFiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IndirimBaslangic = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IndirimBitis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Barkod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UrunKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Agirlik = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    Hacim = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    Renk = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Aroma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MinimumStok = table.Column<int>(type: "int", nullable: false),
                    KritikStok = table.Column<int>(type: "int", nullable: false),
                    AnaResimUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    GaleriResimleri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MetaTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Etiketler = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PopulerMi = table.Column<bool>(type: "bit", nullable: false),
                    YeniMi = table.Column<bool>(type: "bit", nullable: false),
                    IndirimliMi = table.Column<bool>(type: "bit", nullable: false),
                    UcretsizKargoMu = table.Column<bool>(type: "bit", nullable: false),
                    OrtalamaPuan = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    YorumSayisi = table.Column<int>(type: "int", nullable: false),
                    SatisSayisi = table.Column<int>(type: "int", nullable: false),
                    GoruntulenmeSayisi = table.Column<int>(type: "int", nullable: false),
                    OnayDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.UrunId);
                    table.ForeignKey(
                        name: "FK_Urunler_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "KategoriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Urunler_Markalar_MarkaId",
                        column: x => x.MarkaId,
                        principalTable: "Markalar",
                        principalColumn: "MarkaId");
                });

            migrationBuilder.CreateTable(
                name: "KuaforCalismaSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KuaforId = table.Column<int>(type: "int", nullable: false),
                    Gun = table.Column<byte>(type: "tinyint", nullable: false),
                    BaslangicSaati = table.Column<TimeSpan>(type: "time", nullable: true),
                    BitisSaati = table.Column<TimeSpan>(type: "time", nullable: true),
                    MolaBasi = table.Column<TimeSpan>(type: "time", nullable: true),
                    MolaSonu = table.Column<TimeSpan>(type: "time", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KuaforCalismaSaatleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KuaforCalismaSaatleri_Kullanicilar_KuaforId",
                        column: x => x.KuaforId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RandevuSlotlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeId = table.Column<int>(type: "int", nullable: false),
                    KuaforId = table.Column<int>(type: "int", nullable: false),
                    SlotTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SlotSaati = table.Column<TimeSpan>(type: "time", nullable: false),
                    SlotSuresi = table.Column<int>(type: "int", nullable: false),
                    Musait = table.Column<bool>(type: "bit", nullable: false),
                    OzelDurum = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandevuSlotlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RandevuSlotlari_Isletmeler_IsletmeId",
                        column: x => x.IsletmeId,
                        principalTable: "Isletmeler",
                        principalColumn: "IsletmeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RandevuSlotlari_Kullanicilar_KuaforId",
                        column: x => x.KuaforId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    RandevuId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeId = table.Column<int>(type: "int", nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    KuaforId = table.Column<int>(type: "int", nullable: false),
                    HizmetId = table.Column<int>(type: "int", nullable: false),
                    RandevuTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RandevuSaati = table.Column<TimeSpan>(type: "time", nullable: false),
                    BitisSaati = table.Column<TimeSpan>(type: "time", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Beklemede"),
                    IptalNedeni = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IndirimTutari = table.Column<decimal>(type: "decimal(10,2)", nullable: false, defaultValue: 0m),
                    ToplamTutar = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    OdemeDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Beklemede"),
                    OdemeYontemi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MusteriNotu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    KuaforNotu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SmsGonderildi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EmailGonderildi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    HatirlatmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OnlineRandevuMu = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    OnayKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    KaydedenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.RandevuId);
                    table.ForeignKey(
                        name: "FK_Randevular_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "HizmetId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Randevular_Isletmeler_IsletmeId",
                        column: x => x.IsletmeId,
                        principalTable: "Isletmeler",
                        principalColumn: "IsletmeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Randevular_Kullanicilar_KaydedenKullaniciId",
                        column: x => x.KaydedenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_Randevular_Kullanicilar_KuaforId",
                        column: x => x.KuaforId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    SiparisId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    SiparisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Hazirlaniyor"),
                    DurumAciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AraToplam = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    KargoUcreti = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IndirimTutari = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    KampanyaIndirimi = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TeslimatAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TeslimatTelefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    TeslimatAdres = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    TeslimatSehir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TeslimatIlce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TeslimatPostakodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    FaturaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FaturaTelefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    FaturaAdres = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    FaturaSehir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FaturaIlce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FaturaPostakodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    VergiDairesi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VergiNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OdemeYontemi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OdemeDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Beklemede"),
                    KargoFirmasi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TakipNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TahminiTeslimat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TeslimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TeslimAlan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MusteriNotu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AdminNotu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    KampanyaKodu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    KampanyaId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.SiparisId);
                    table.ForeignKey(
                        name: "FK_Siparisler_Kampanyalar_KampanyaId",
                        column: x => x.KampanyaId,
                        principalTable: "Kampanyalar",
                        principalColumn: "KampanyaId");
                    table.ForeignKey(
                        name: "FK_Siparisler_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_Siparisler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusteriFavorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    EklenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriFavorileri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MusteriFavorileri_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MusteriFavorileri_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UrunVaryantlari",
                columns: table => new
                {
                    VaryantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    VaryantAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VaryantTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EkFiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Barkod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UrunKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ResimUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunVaryantlari", x => x.VaryantId);
                    table.ForeignKey(
                        name: "FK_UrunVaryantlari_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HizmetDegerlendirmeleri",
                columns: table => new
                {
                    DegerlendirmeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RandevuId = table.Column<int>(type: "int", nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    KuaforId = table.Column<int>(type: "int", nullable: false),
                    HizmetId = table.Column<int>(type: "int", nullable: false),
                    GenelPuan = table.Column<int>(type: "int", nullable: true),
                    HizmetKalitesi = table.Column<int>(type: "int", nullable: true),
                    Temizlik = table.Column<int>(type: "int", nullable: true),
                    GulerYuz = table.Column<int>(type: "int", nullable: true),
                    Zamaninda = table.Column<int>(type: "int", nullable: true),
                    Yorum = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TavsiyeEderMi = table.Column<bool>(type: "bit", nullable: true),
                    TekrarGelirMi = table.Column<bool>(type: "bit", nullable: true),
                    DegerlendirmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    Onaylandi = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HizmetDegerlendirmeleri", x => x.DegerlendirmeId);
                    table.CheckConstraint("CK_HizmetDegerlendirmeleri_GenelPuan", "[GenelPuan] >= 1 AND [GenelPuan] <= 5");
                    table.ForeignKey(
                        name: "FK_HizmetDegerlendirmeleri_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "HizmetId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HizmetDegerlendirmeleri_Kullanicilar_KuaforId",
                        column: x => x.KuaforId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HizmetDegerlendirmeleri_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HizmetDegerlendirmeleri_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "RandevuId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RandevuEkHizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RandevuId = table.Column<int>(type: "int", nullable: false),
                    HizmetId = table.Column<int>(type: "int", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandevuEkHizmetler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RandevuEkHizmetler_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "HizmetId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RandevuEkHizmetler_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "RandevuId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OdemeIslemleri",
                columns: table => new
                {
                    OdemeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: true),
                    RandevuId = table.Column<int>(type: "int", nullable: true),
                    IslemTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OdemeTutari = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OdemeYontemi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    KartSonDortHane = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    KartTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TaksitSayisi = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IslemNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OnayKodu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ReferansNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankaReferansNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Basarili"),
                    HataMesaji = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KomisyonOrani = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    KomisyonTutari = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    NetTutar = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IslemciKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdemeIslemleri", x => x.OdemeId);
                    table.ForeignKey(
                        name: "FK_OdemeIslemleri_Kullanicilar_IslemciKullaniciId",
                        column: x => x.IslemciKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_OdemeIslemleri_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "RandevuId");
                    table.ForeignKey(
                        name: "FK_OdemeIslemleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "SiparisId");
                });

            migrationBuilder.CreateTable(
                name: "UrunYorumlari",
                columns: table => new
                {
                    YorumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    SiparisId = table.Column<int>(type: "int", nullable: true),
                    Puan = table.Column<int>(type: "int", nullable: true),
                    Baslik = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Yorum = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    YorumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    KalitePuan = table.Column<int>(type: "int", nullable: true),
                    FiyatPuan = table.Column<int>(type: "int", nullable: true),
                    KargoPuan = table.Column<int>(type: "int", nullable: true),
                    FaydaliSayisi = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    FaydaliOlmayanSayisi = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Onaylandi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    OnaylayanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OnayTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RedNedeni = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AdminYaniti = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    YanitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    YanitlayanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunYorumlari", x => x.YorumId);
                    table.CheckConstraint("CK_UrunYorumlari_Puan", "[Puan] >= 1 AND [Puan] <= 5");
                    table.ForeignKey(
                        name: "FK_UrunYorumlari_Kullanicilar_OnaylayanKullaniciId",
                        column: x => x.OnaylayanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_UrunYorumlari_Kullanicilar_YanitlayanKullaniciId",
                        column: x => x.YanitlayanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_UrunYorumlari_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UrunYorumlari_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "SiparisId");
                    table.ForeignKey(
                        name: "FK_UrunYorumlari_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusteriSepeti",
                columns: table => new
                {
                    SepetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    VaryantId = table.Column<int>(type: "int", nullable: true),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    EklenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriSepeti", x => x.SepetId);
                    table.ForeignKey(
                        name: "FK_MusteriSepeti_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MusteriSepeti_UrunVaryantlari_VaryantId",
                        column: x => x.VaryantId,
                        principalTable: "UrunVaryantlari",
                        principalColumn: "VaryantId");
                    table.ForeignKey(
                        name: "FK_MusteriSepeti_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiparisDetaylari",
                columns: table => new
                {
                    DetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    VaryantId = table.Column<int>(type: "int", nullable: true),
                    UrunAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    UrunKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IndirimOrani = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    IndirimTutari = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ToplamFiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IadeMiktari = table.Column<int>(type: "int", nullable: false),
                    IadeNedeni = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IadeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisDetaylari", x => x.DetayId);
                    table.ForeignKey(
                        name: "FK_SiparisDetaylari_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "SiparisId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiparisDetaylari_UrunVaryantlari_VaryantId",
                        column: x => x.VaryantId,
                        principalTable: "UrunVaryantlari",
                        principalColumn: "VaryantId");
                    table.ForeignKey(
                        name: "FK_SiparisDetaylari_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stok",
                columns: table => new
                {
                    StokId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsletmeId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    VaryantId = table.Column<int>(type: "int", nullable: true),
                    MevcutStok = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    RezerveStok = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    SatilabirStok = table.Column<int>(type: "int", nullable: false),
                    SonGirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SonCikisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stok", x => x.StokId);
                    table.ForeignKey(
                        name: "FK_Stok_Isletmeler_IsletmeId",
                        column: x => x.IsletmeId,
                        principalTable: "Isletmeler",
                        principalColumn: "IsletmeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stok_UrunVaryantlari_VaryantId",
                        column: x => x.VaryantId,
                        principalTable: "UrunVaryantlari",
                        principalColumn: "VaryantId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Stok_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StokHareketleri",
                columns: table => new
                {
                    HareketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StokId = table.Column<int>(type: "int", nullable: false),
                    HareketTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    BirimMaliyet = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ToplamMaliyet = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ReferansNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TedarikciId = table.Column<int>(type: "int", nullable: true),
                    KullaniciId = table.Column<int>(type: "int", nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    OnayDurumu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Onaylandi"),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StokHareketleri", x => x.HareketId);
                    table.ForeignKey(
                        name: "FK_StokHareketleri_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_StokHareketleri_Stok_StokId",
                        column: x => x.StokId,
                        principalTable: "Stok",
                        principalColumn: "StokId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HizmetDegerlendirmeleri_HizmetId",
                table: "HizmetDegerlendirmeleri",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_HizmetDegerlendirmeleri_KuaforId",
                table: "HizmetDegerlendirmeleri",
                column: "KuaforId");

            migrationBuilder.CreateIndex(
                name: "IX_HizmetDegerlendirmeleri_MusteriId",
                table: "HizmetDegerlendirmeleri",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_HizmetDegerlendirmeleri_RandevuId",
                table: "HizmetDegerlendirmeleri",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_Hizmetler_IsletmeId",
                table: "Hizmetler",
                column: "IsletmeId");

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_KategoriSlug",
                table: "Kategoriler",
                column: "KategoriSlug",
                unique: true,
                filter: "[KategoriSlug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_UstKategoriId",
                table: "Kategoriler",
                column: "UstKategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_KuaforCalismaSaatleri_KuaforId_Gun",
                table: "KuaforCalismaSaatleri",
                columns: new[] { "KuaforId", "Gun" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Email",
                table: "Kullanicilar",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_IsletmeId",
                table: "Kullanicilar",
                column: "IsletmeId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Markalar_MarkaSlug",
                table: "Markalar",
                column: "MarkaSlug",
                unique: true,
                filter: "[MarkaSlug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriFavorileri_MusteriId",
                table: "MusteriFavorileri",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriFavorileri_UrunId",
                table: "MusteriFavorileri",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_Email",
                table: "Musteriler",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_IsletmeId",
                table: "Musteriler",
                column: "IsletmeId");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriSepeti_MusteriId_UrunId",
                table: "MusteriSepeti",
                columns: new[] { "MusteriId", "UrunId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MusteriSepeti_UrunId",
                table: "MusteriSepeti",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriSepeti_VaryantId",
                table: "MusteriSepeti",
                column: "VaryantId");

            migrationBuilder.CreateIndex(
                name: "IX_OdemeIslemleri_IslemciKullaniciId",
                table: "OdemeIslemleri",
                column: "IslemciKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_OdemeIslemleri_RandevuId",
                table: "OdemeIslemleri",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_OdemeIslemleri_SiparisId",
                table: "OdemeIslemleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuEkHizmetler_HizmetId",
                table: "RandevuEkHizmetler",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuEkHizmetler_RandevuId",
                table: "RandevuEkHizmetler",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_IsletmeId",
                table: "Randevular",
                column: "IsletmeId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_KaydedenKullaniciId",
                table: "Randevular",
                column: "KaydedenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_KuaforId",
                table: "Randevular",
                column: "KuaforId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_MusteriId",
                table: "Randevular",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuSlotlari_IsletmeId",
                table: "RandevuSlotlari",
                column: "IsletmeId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuSlotlari_KuaforId_SlotTarihi_SlotSaati",
                table: "RandevuSlotlari",
                columns: new[] { "KuaforId", "SlotTarihi", "SlotSaati" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiparisDetaylari_SiparisId",
                table: "SiparisDetaylari",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisDetaylari_UrunId",
                table: "SiparisDetaylari",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisDetaylari_VaryantId",
                table: "SiparisDetaylari",
                column: "VaryantId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_GuncelleyenKullaniciId",
                table: "Siparisler",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_KampanyaId",
                table: "Siparisler",
                column: "KampanyaId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_MusteriId",
                table: "Siparisler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Stok_IsletmeId_UrunId_VaryantId",
                table: "Stok",
                columns: new[] { "IsletmeId", "UrunId", "VaryantId" },
                unique: true,
                filter: "[VaryantId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Stok_UrunId",
                table: "Stok",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_Stok_VaryantId",
                table: "Stok",
                column: "VaryantId");

            migrationBuilder.CreateIndex(
                name: "IX_StokHareketleri_KullaniciId",
                table: "StokHareketleri",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_StokHareketleri_StokId",
                table: "StokHareketleri",
                column: "StokId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_KategoriId",
                table: "Urunler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_MarkaId",
                table: "Urunler",
                column: "MarkaId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_UrunKodu",
                table: "Urunler",
                column: "UrunKodu",
                unique: true,
                filter: "[UrunKodu] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_UrunSlug",
                table: "Urunler",
                column: "UrunSlug",
                unique: true,
                filter: "[UrunSlug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UrunVaryantlari_UrunId",
                table: "UrunVaryantlari",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunYorumlari_MusteriId",
                table: "UrunYorumlari",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunYorumlari_OnaylayanKullaniciId",
                table: "UrunYorumlari",
                column: "OnaylayanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunYorumlari_SiparisId",
                table: "UrunYorumlari",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunYorumlari_UrunId",
                table: "UrunYorumlari",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunYorumlari_YanitlayanKullaniciId",
                table: "UrunYorumlari",
                column: "YanitlayanKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HizmetDegerlendirmeleri");

            migrationBuilder.DropTable(
                name: "KuaforCalismaSaatleri");

            migrationBuilder.DropTable(
                name: "MusteriFavorileri");

            migrationBuilder.DropTable(
                name: "MusteriSepeti");

            migrationBuilder.DropTable(
                name: "OdemeIslemleri");

            migrationBuilder.DropTable(
                name: "RandevuEkHizmetler");

            migrationBuilder.DropTable(
                name: "RandevuSlotlari");

            migrationBuilder.DropTable(
                name: "SiparisDetaylari");

            migrationBuilder.DropTable(
                name: "StokHareketleri");

            migrationBuilder.DropTable(
                name: "UrunYorumlari");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Stok");

            migrationBuilder.DropTable(
                name: "Siparisler");

            migrationBuilder.DropTable(
                name: "Hizmetler");

            migrationBuilder.DropTable(
                name: "UrunVaryantlari");

            migrationBuilder.DropTable(
                name: "Kampanyalar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Isletmeler");

            migrationBuilder.DropTable(
                name: "Kategoriler");

            migrationBuilder.DropTable(
                name: "Markalar");
        }
    }
}
