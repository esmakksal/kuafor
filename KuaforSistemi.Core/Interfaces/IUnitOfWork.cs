using KuaforSistemi.Core.Entities;

namespace KuaforSistemi.Core.Interfaces;

/// <summary>
/// Unit of Work pattern interface
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // Repository'ler
    IRepository<Isletme> Isletmeler { get; }
    IRepository<Kullanici> Kullanicilar { get; }
    IRepository<Musteri> Musteriler { get; }
    IRepository<Hizmet> Hizmetler { get; }
    IRepository<KuaforCalismaSaati> KuaforCalismaSaatleri { get; }
    IRepository<RandevuSlot> RandevuSlotlari { get; }
    IRepository<Randevu> Randevular { get; }
    IRepository<RandevuEkHizmet> RandevuEkHizmetler { get; }
    IRepository<Kategori> Kategoriler { get; }
    IRepository<Marka> Markalar { get; }
    IRepository<Urun> Urunler { get; }
    IRepository<UrunVaryant> UrunVaryantlari { get; }
    IRepository<Stok> Stoklar { get; }
    IRepository<StokHareket> StokHareketleri { get; }
    IRepository<Siparis> Siparisler { get; }
    IRepository<SiparisDetay> SiparisDetaylari { get; }
    IRepository<MusteriSepet> MusteriSepetleri { get; }
    IRepository<MusteriFavori> MusteriFavorileri { get; }
    IRepository<Kampanya> Kampanyalar { get; }
    IRepository<OdemeIslem> OdemeIslemleri { get; }
    IRepository<UrunYorum> UrunYorumlari { get; }
    IRepository<HizmetDegerlendirme> HizmetDegerlendirmeleri { get; }
    
    // Generic Repository
    IRepository<T> Repository<T>() where T : BaseEntity;
    
    // Transaction işlemleri
    int SaveChanges();
    Task<int> SaveChangesAsync();
    
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
    
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
