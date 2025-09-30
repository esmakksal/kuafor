using Microsoft.EntityFrameworkCore;
using KuaforSistemi.Core.Entities;

namespace KuaforSistemi.Data.Context;

/// <summary>
/// Kuaför Sistemi Database Context
/// </summary>
public class KuaforSistemiDbContext : DbContext
{
    public KuaforSistemiDbContext(DbContextOptions<KuaforSistemiDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<Isletme> Isletmeler { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Musteri> Musteriler { get; set; }
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<KuaforCalismaSaati> KuaforCalismaSaatleri { get; set; }
    public DbSet<RandevuSlot> RandevuSlotlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<RandevuEkHizmet> RandevuEkHizmetler { get; set; }
    public DbSet<Kategori> Kategoriler { get; set; }
    public DbSet<Marka> Markalar { get; set; }
    public DbSet<Urun> Urunler { get; set; }
    public DbSet<UrunVaryant> UrunVaryantlari { get; set; }
    public DbSet<Stok> Stok { get; set; }
    public DbSet<StokHareket> StokHareketleri { get; set; }
    public DbSet<Siparis> Siparisler { get; set; }
    public DbSet<SiparisDetay> SiparisDetaylari { get; set; }
    public DbSet<MusteriSepet> MusteriSepeti { get; set; }
    public DbSet<MusteriFavori> MusteriFavorileri { get; set; }
    public DbSet<Kampanya> Kampanyalar { get; set; }
    public DbSet<OdemeIslem> OdemeIslemleri { get; set; }
    public DbSet<UrunYorum> UrunYorumlari { get; set; }
    public DbSet<HizmetDegerlendirme> HizmetDegerlendirmeleri { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tablo adlarını Türkçe olarak ayarla
        modelBuilder.Entity<Isletme>().ToTable("Isletmeler");
        modelBuilder.Entity<Kullanici>().ToTable("Kullanicilar");
        modelBuilder.Entity<Musteri>().ToTable("Musteriler");
        modelBuilder.Entity<Hizmet>().ToTable("Hizmetler");
        modelBuilder.Entity<KuaforCalismaSaati>().ToTable("KuaforCalismaSaatleri");
        modelBuilder.Entity<RandevuSlot>().ToTable("RandevuSlotlari");
        modelBuilder.Entity<Randevu>().ToTable("Randevular");
        modelBuilder.Entity<RandevuEkHizmet>().ToTable("RandevuEkHizmetler");
        modelBuilder.Entity<Kategori>().ToTable("Kategoriler");
        modelBuilder.Entity<Marka>().ToTable("Markalar");
        modelBuilder.Entity<Urun>().ToTable("Urunler");
        modelBuilder.Entity<UrunVaryant>().ToTable("UrunVaryantlari");
        modelBuilder.Entity<Stok>().ToTable("Stok");
        modelBuilder.Entity<StokHareket>().ToTable("StokHareketleri");
        modelBuilder.Entity<Siparis>().ToTable("Siparisler");
        modelBuilder.Entity<SiparisDetay>().ToTable("SiparisDetaylari");
        modelBuilder.Entity<MusteriSepet>().ToTable("MusteriSepeti");
        modelBuilder.Entity<MusteriFavori>().ToTable("MusteriFavorileri");
        modelBuilder.Entity<Kampanya>().ToTable("Kampanyalar");
        modelBuilder.Entity<OdemeIslem>().ToTable("OdemeIslemleri");
        modelBuilder.Entity<UrunYorum>().ToTable("UrunYorumlari");
        modelBuilder.Entity<HizmetDegerlendirme>().ToTable("HizmetDegerlendirmeleri");

        // Primary Key konfigürasyonları
        modelBuilder.Entity<Isletme>().HasKey(e => e.Id);
        modelBuilder.Entity<Isletme>().Property(e => e.Id).HasColumnName("IsletmeId");
        
        modelBuilder.Entity<Kullanici>().HasKey(e => e.Id);
        modelBuilder.Entity<Kullanici>().Property(e => e.Id).HasColumnName("KullaniciId");
        
        modelBuilder.Entity<Musteri>().HasKey(e => e.Id);
        modelBuilder.Entity<Musteri>().Property(e => e.Id).HasColumnName("MusteriId");
        
        modelBuilder.Entity<Hizmet>().HasKey(e => e.Id);
        modelBuilder.Entity<Hizmet>().Property(e => e.Id).HasColumnName("HizmetId");
        
        modelBuilder.Entity<Randevu>().HasKey(e => e.Id);
        modelBuilder.Entity<Randevu>().Property(e => e.Id).HasColumnName("RandevuId");
        
        modelBuilder.Entity<Kategori>().HasKey(e => e.Id);
        modelBuilder.Entity<Kategori>().Property(e => e.Id).HasColumnName("KategoriId");
        
        modelBuilder.Entity<Marka>().HasKey(e => e.Id);
        modelBuilder.Entity<Marka>().Property(e => e.Id).HasColumnName("MarkaId");
        
        modelBuilder.Entity<Urun>().HasKey(e => e.Id);
        modelBuilder.Entity<Urun>().Property(e => e.Id).HasColumnName("UrunId");
        
        modelBuilder.Entity<UrunVaryant>().HasKey(e => e.Id);
        modelBuilder.Entity<UrunVaryant>().Property(e => e.Id).HasColumnName("VaryantId");
        
        modelBuilder.Entity<Stok>().HasKey(e => e.Id);
        modelBuilder.Entity<Stok>().Property(e => e.Id).HasColumnName("StokId");
        
        modelBuilder.Entity<StokHareket>().HasKey(e => e.Id);
        modelBuilder.Entity<StokHareket>().Property(e => e.Id).HasColumnName("HareketId");
        
        modelBuilder.Entity<Siparis>().HasKey(e => e.Id);
        modelBuilder.Entity<Siparis>().Property(e => e.Id).HasColumnName("SiparisId");
        
        modelBuilder.Entity<SiparisDetay>().HasKey(e => e.Id);
        modelBuilder.Entity<SiparisDetay>().Property(e => e.Id).HasColumnName("DetayId");
        
        modelBuilder.Entity<MusteriSepet>().HasKey(e => e.Id);
        modelBuilder.Entity<MusteriSepet>().Property(e => e.Id).HasColumnName("SepetId");
        
        modelBuilder.Entity<Kampanya>().HasKey(e => e.Id);
        modelBuilder.Entity<Kampanya>().Property(e => e.Id).HasColumnName("KampanyaId");
        
        modelBuilder.Entity<OdemeIslem>().HasKey(e => e.Id);
        modelBuilder.Entity<OdemeIslem>().Property(e => e.Id).HasColumnName("OdemeId");
        
        modelBuilder.Entity<UrunYorum>().HasKey(e => e.Id);
        modelBuilder.Entity<UrunYorum>().Property(e => e.Id).HasColumnName("YorumId");
        
        modelBuilder.Entity<HizmetDegerlendirme>().HasKey(e => e.Id);
        modelBuilder.Entity<HizmetDegerlendirme>().Property(e => e.Id).HasColumnName("DegerlendirmeId");

        // Unique constraints
        modelBuilder.Entity<Kullanici>()
            .HasIndex(e => e.KullaniciAdi)
            .IsUnique();
            
        modelBuilder.Entity<Kullanici>()
            .HasIndex(e => e.Email)
            .IsUnique();
            
        modelBuilder.Entity<Musteri>()
            .HasIndex(e => e.Email)
            .IsUnique();
            
        modelBuilder.Entity<Kategori>()
            .HasIndex(e => e.KategoriSlug)
            .IsUnique();
            
        modelBuilder.Entity<Marka>()
            .HasIndex(e => e.MarkaSlug)
            .IsUnique();
            
        modelBuilder.Entity<Urun>()
            .HasIndex(e => e.UrunSlug)
            .IsUnique();
            
        modelBuilder.Entity<Urun>()
            .HasIndex(e => e.UrunKodu)
            .IsUnique();

        // Composite unique constraints
        modelBuilder.Entity<KuaforCalismaSaati>()
            .HasIndex(e => new { e.KuaforId, e.Gun })
            .IsUnique();
            
        modelBuilder.Entity<RandevuSlot>()
            .HasIndex(e => new { e.KuaforId, e.SlotTarihi, e.SlotSaati })
            .IsUnique();
            
        modelBuilder.Entity<Stok>()
            .HasIndex(e => new { e.IsletmeId, e.UrunId, e.VaryantId })
            .IsUnique();
            
        modelBuilder.Entity<MusteriSepet>()
            .HasIndex(e => new { e.MusteriId, e.UrunId })
            .IsUnique();

        // Computed columns - Geçici olarak kapalı
        // modelBuilder.Entity<Stok>()
        //     .Property(e => e.SatilabirStok)
        //     .HasComputedColumnSql("[MevcutStok] - [RezerveStok]");
        //     
        // modelBuilder.Entity<SiparisDetay>()
        //     .Property(e => e.ToplamFiyat)
        //     .HasComputedColumnSql("([Miktar] * [BirimFiyat]) - [IndirimTutari]");

        // Check constraints
        modelBuilder.Entity<UrunYorum>()
            .HasCheckConstraint("CK_UrunYorumlari_Puan", "[Puan] >= 1 AND [Puan] <= 5");
            
        modelBuilder.Entity<HizmetDegerlendirme>()
            .HasCheckConstraint("CK_HizmetDegerlendirmeleri_GenelPuan", "[GenelPuan] >= 1 AND [GenelPuan] <= 5");

        // Default values
        ConfigureDefaultValues(modelBuilder);
        
        // Relationships
        ConfigureRelationships(modelBuilder);
    }

    private void ConfigureDefaultValues(ModelBuilder modelBuilder)
    {
        // BaseEntity defaults
        modelBuilder.Entity<Isletme>().Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Isletme>().Property(e => e.Aktif).HasDefaultValue(true);
        modelBuilder.Entity<Isletme>().Property(e => e.OnayDurumu).HasDefaultValue("Beklemede");
        
        modelBuilder.Entity<Kullanici>().Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Kullanici>().Property(e => e.Aktif).HasDefaultValue(true);
        modelBuilder.Entity<Kullanici>().Property(e => e.Rol).HasDefaultValue("Calisan");
        modelBuilder.Entity<Kullanici>().Property(e => e.EmailOnaylandi).HasDefaultValue(false);
        modelBuilder.Entity<Kullanici>().Property(e => e.IkiFaktorAktif).HasDefaultValue(false);
        
        modelBuilder.Entity<Musteri>().Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Musteri>().Property(e => e.Aktif).HasDefaultValue(true);
        modelBuilder.Entity<Musteri>().Property(e => e.EmailBildirimi).HasDefaultValue(true);
        modelBuilder.Entity<Musteri>().Property(e => e.SmsBildirimi).HasDefaultValue(true);
        modelBuilder.Entity<Musteri>().Property(e => e.PazarlamaOnay).HasDefaultValue(false);
        modelBuilder.Entity<Musteri>().Property(e => e.MusteriTipi).HasDefaultValue("Standart");
        modelBuilder.Entity<Musteri>().Property(e => e.ToplamHarcama).HasDefaultValue(0);
        modelBuilder.Entity<Musteri>().Property(e => e.RandevuSayisi).HasDefaultValue(0);
        modelBuilder.Entity<Musteri>().Property(e => e.EmailOnaylandi).HasDefaultValue(false);
        
        // Diğer entity'ler için default değerler...
        modelBuilder.Entity<Hizmet>().Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Hizmet>().Property(e => e.Aktif).HasDefaultValue(true);
        modelBuilder.Entity<Hizmet>().Property(e => e.PopulerMi).HasDefaultValue(false);
        modelBuilder.Entity<Hizmet>().Property(e => e.YeniMi).HasDefaultValue(false);
        modelBuilder.Entity<Hizmet>().Property(e => e.OnlineRezervasyonAktif).HasDefaultValue(true);
        
        modelBuilder.Entity<Randevu>().Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Randevu>().Property(e => e.Durum).HasDefaultValue("Beklemede");
        modelBuilder.Entity<Randevu>().Property(e => e.OdemeDurumu).HasDefaultValue("Beklemede");
        modelBuilder.Entity<Randevu>().Property(e => e.IndirimTutari).HasDefaultValue(0);
        modelBuilder.Entity<Randevu>().Property(e => e.SmsGonderildi).HasDefaultValue(false);
        modelBuilder.Entity<Randevu>().Property(e => e.EmailGonderildi).HasDefaultValue(false);
        modelBuilder.Entity<Randevu>().Property(e => e.OnlineRandevuMu).HasDefaultValue(false);
        
        modelBuilder.Entity<Stok>().Property(e => e.MevcutStok).HasDefaultValue(0);
        modelBuilder.Entity<Stok>().Property(e => e.RezerveStok).HasDefaultValue(0);
        modelBuilder.Entity<Stok>().Property(e => e.SonGuncelleme).HasDefaultValueSql("GETDATE()");
        
        modelBuilder.Entity<StokHareket>().Property(e => e.Tarih).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<StokHareket>().Property(e => e.OnayDurumu).HasDefaultValue("Onaylandi");
        
        modelBuilder.Entity<Siparis>().Property(e => e.SiparisTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<Siparis>().Property(e => e.Durum).HasDefaultValue("Hazirlaniyor");
        modelBuilder.Entity<Siparis>().Property(e => e.OdemeDurumu).HasDefaultValue("Beklemede");
        
        modelBuilder.Entity<MusteriSepet>().Property(e => e.EklenmeTarihi).HasDefaultValueSql("GETDATE()");
        
        modelBuilder.Entity<OdemeIslem>().Property(e => e.OdemeTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<OdemeIslem>().Property(e => e.Durum).HasDefaultValue("Basarili");
        modelBuilder.Entity<OdemeIslem>().Property(e => e.TaksitSayisi).HasDefaultValue(1);
        
        modelBuilder.Entity<UrunYorum>().Property(e => e.YorumTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<UrunYorum>().Property(e => e.Onaylandi).HasDefaultValue(false);
        modelBuilder.Entity<UrunYorum>().Property(e => e.FaydaliSayisi).HasDefaultValue(0);
        modelBuilder.Entity<UrunYorum>().Property(e => e.FaydaliOlmayanSayisi).HasDefaultValue(0);
        
        modelBuilder.Entity<HizmetDegerlendirme>().Property(e => e.DegerlendirmeTarihi).HasDefaultValueSql("GETDATE()");
        modelBuilder.Entity<HizmetDegerlendirme>().Property(e => e.Onaylandi).HasDefaultValue(true);
    }

    private void ConfigureRelationships(ModelBuilder modelBuilder)
    {
        // İşletme ilişkileri
        modelBuilder.Entity<Kullanici>()
            .HasOne(e => e.Isletme)
            .WithMany(e => e.Kullanicilar)
            .HasForeignKey(e => e.IsletmeId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Musteri>()
            .HasOne(e => e.Isletme)
            .WithMany(e => e.Musteriler)
            .HasForeignKey(e => e.IsletmeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Randevu ilişkileri
        modelBuilder.Entity<Randevu>()
            .HasOne(e => e.Musteri)
            .WithMany(e => e.Randevular)
            .HasForeignKey(e => e.MusteriId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Randevu>()
            .HasOne(e => e.Kuafor)
            .WithMany(e => e.Randevular)
            .HasForeignKey(e => e.KuaforId)
            .OnDelete(DeleteBehavior.Restrict);

        // Stok ilişkileri
        modelBuilder.Entity<Stok>()
            .HasOne(e => e.Urun)
            .WithMany(e => e.Stoklar)
            .HasForeignKey(e => e.UrunId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Stok>()
            .HasOne(e => e.Varyant)
            .WithMany(e => e.Stoklar)
            .HasForeignKey(e => e.VaryantId)
            .OnDelete(DeleteBehavior.SetNull);

        // Sipariş ilişkileri
        modelBuilder.Entity<SiparisDetay>()
            .HasOne(e => e.Siparis)
            .WithMany(e => e.SiparisDetaylari)
            .HasForeignKey(e => e.SiparisId)
            .OnDelete(DeleteBehavior.Cascade);

        // Kategori self-reference
        modelBuilder.Entity<Kategori>()
            .HasOne(e => e.UstKategori)
            .WithMany(e => e.AltKategoriler)
            .HasForeignKey(e => e.UstKategoriId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.KayitTarihi = DateTime.Now;
            }

            if (entry.State == EntityState.Modified)
            {
                entity.SonGuncelleme = DateTime.Now;
            }
        }
    }
}
