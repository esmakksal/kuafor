using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Data.Context;

namespace KuaforSistemi.Data.Repositories;

/// <summary>
/// Unit of Work pattern implementation
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly KuaforSistemiDbContext _context;
    private IDbContextTransaction? _transaction;

    // Repository'ler - Lazy loading
    private IRepository<Isletme>? _isletmeler;
    private IRepository<Kullanici>? _kullanicilar;
    private IRepository<Musteri>? _musteriler;
    private IRepository<Hizmet>? _hizmetler;
    private IRepository<KuaforCalismaSaati>? _kuaforCalismaSaatleri;
    private IRepository<RandevuSlot>? _randevuSlotlari;
    private IRepository<Randevu>? _randevular;
    private IRepository<RandevuEkHizmet>? _randevuEkHizmetler;
    private IRepository<Kategori>? _kategoriler;
    private IRepository<Marka>? _markalar;
    private IRepository<Urun>? _urunler;
    private IRepository<UrunVaryant>? _urunVaryantlari;
    private IRepository<Stok>? _stoklar;
    private IRepository<StokHareket>? _stokHareketleri;
    private IRepository<Siparis>? _siparisler;
    private IRepository<SiparisDetay>? _siparisDetaylari;
    private IRepository<MusteriSepet>? _musteriSepetleri;
    private IRepository<MusteriFavori>? _musteriFavorileri;
    private IRepository<Kampanya>? _kampanyalar;
    private IRepository<OdemeIslem>? _odemeIslemleri;
    private IRepository<UrunYorum>? _urunYorumlari;
    private IRepository<HizmetDegerlendirme>? _hizmetDegerlendirmeleri;

    public UnitOfWork(KuaforSistemiDbContext context)
    {
        _context = context;
    }

    // Repository Properties - Lazy initialization
    public IRepository<Isletme> Isletmeler => _isletmeler ??= new Repository<Isletme>(_context);
    public IRepository<Kullanici> Kullanicilar => _kullanicilar ??= new Repository<Kullanici>(_context);
    public IRepository<Musteri> Musteriler => _musteriler ??= new Repository<Musteri>(_context);
    public IRepository<Hizmet> Hizmetler => _hizmetler ??= new Repository<Hizmet>(_context);
    public IRepository<KuaforCalismaSaati> KuaforCalismaSaatleri => _kuaforCalismaSaatleri ??= new Repository<KuaforCalismaSaati>(_context);
    public IRepository<RandevuSlot> RandevuSlotlari => _randevuSlotlari ??= new Repository<RandevuSlot>(_context);
    public IRepository<Randevu> Randevular => _randevular ??= new Repository<Randevu>(_context);
    public IRepository<RandevuEkHizmet> RandevuEkHizmetler => _randevuEkHizmetler ??= new Repository<RandevuEkHizmet>(_context);
    public IRepository<Kategori> Kategoriler => _kategoriler ??= new Repository<Kategori>(_context);
    public IRepository<Marka> Markalar => _markalar ??= new Repository<Marka>(_context);
    public IRepository<Urun> Urunler => _urunler ??= new Repository<Urun>(_context);
    public IRepository<UrunVaryant> UrunVaryantlari => _urunVaryantlari ??= new Repository<UrunVaryant>(_context);
    public IRepository<Stok> Stoklar => _stoklar ??= new Repository<Stok>(_context);
    public IRepository<StokHareket> StokHareketleri => _stokHareketleri ??= new Repository<StokHareket>(_context);
    public IRepository<Siparis> Siparisler => _siparisler ??= new Repository<Siparis>(_context);
    public IRepository<SiparisDetay> SiparisDetaylari => _siparisDetaylari ??= new Repository<SiparisDetay>(_context);
    public IRepository<MusteriSepet> MusteriSepetleri => _musteriSepetleri ??= new Repository<MusteriSepet>(_context);
    public IRepository<MusteriFavori> MusteriFavorileri => _musteriFavorileri ??= new Repository<MusteriFavori>(_context);
    public IRepository<Kampanya> Kampanyalar => _kampanyalar ??= new Repository<Kampanya>(_context);
    public IRepository<OdemeIslem> OdemeIslemleri => _odemeIslemleri ??= new Repository<OdemeIslem>(_context);
    public IRepository<UrunYorum> UrunYorumlari => _urunYorumlari ??= new Repository<UrunYorum>(_context);
    public IRepository<HizmetDegerlendirme> HizmetDegerlendirmeleri => _hizmetDegerlendirmeleri ??= new Repository<HizmetDegerlendirme>(_context);

    // Generic Repository
    public IRepository<T> Repository<T>() where T : BaseEntity
    {
        return new Repository<T>(_context);
    }

    // Transaction işlemleri
    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void BeginTransaction()
    {
        _transaction = _context.Database.BeginTransaction();
    }

    public void CommitTransaction()
    {
        try
        {
            _context.SaveChanges();
            _transaction?.Commit();
        }
        catch
        {
            _transaction?.Rollback();
            throw;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            await _transaction!.CommitAsync();
        }
        catch
        {
            await _transaction!.RollbackAsync();
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    // Dispose pattern
    private bool _disposed = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
        }
        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
