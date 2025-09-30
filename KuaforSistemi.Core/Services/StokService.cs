using AutoMapper;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KuaforSistemi.Core.Services
{
    public class StokService : IStokService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<StokService> _logger;

        public StokService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<StokService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<StokListDto>> GetAllStoklarAsync()
        {
            try
            {
                var stoklar = await _unitOfWork.Repository<Stok>()
                    .GetAllAsync(include: s => s.Include(x => x.Urun)
                                               .Include(x => x.Isletme));

                return _mapper.Map<IEnumerable<StokListDto>>(stoklar);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stoklar getirilirken hata oluştu");
                return new List<StokListDto>();
            }
        }

        public async Task<StokDetayDto?> GetStokByIdAsync(int id)
        {
            try
            {
                var stok = await _unitOfWork.Repository<Stok>()
                    .GetByIdAsync(id, include: s => s.Include(x => x.Urun)
                                                    .Include(x => x.Isletme)
                                                    .Include(x => x.StokHareketleri));

                return stok != null ? _mapper.Map<StokDetayDto>(stok) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok getirilirken hata oluştu. Id: {Id}", id);
                return null;
            }
        }

        public async Task<bool> StokGirisiAsync(StokGirisDto dto)
        {
            try
            {
                var stok = await _unitOfWork.Repository<Stok>().GetByIdAsync(dto.StokId);
                if (stok == null) return false;

                stok.MevcutStok += dto.Miktar;
                stok.SonGirisTarihi = DateTime.Now;

                _unitOfWork.Repository<Stok>().Update(stok);

                // Stok hareketi kaydet
                var hareket = new StokHareket
                {
                    StokId = dto.StokId,
                    HareketTipi = "Giris",
                    Miktar = dto.Miktar,
                    BirimMaliyet = dto.BirimMaliyet,
                    Aciklama = dto.Aciklama,
                    ReferansNo = dto.ReferansNo,
                    Tarih = DateTime.Now
                };

                await _unitOfWork.Repository<StokHareket>().AddAsync(hareket);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok girişi yapılırken hata oluştu");
                return false;
            }
        }

        public async Task<bool> StokCikisiAsync(StokCikisDto dto)
        {
            try
            {
                var stok = await _unitOfWork.Repository<Stok>().GetByIdAsync(dto.StokId);
                if (stok == null || stok.MevcutStok < dto.Miktar) return false;

                stok.MevcutStok -= dto.Miktar;
                stok.SonCikisTarihi = DateTime.Now;

                _unitOfWork.Repository<Stok>().Update(stok);

                // Stok hareketi kaydet
                var hareket = new StokHareket
                {
                    StokId = dto.StokId,
                    HareketTipi = "Cikis",
                    Miktar = dto.Miktar,
                    BirimMaliyet = dto.BirimMaliyet,
                    Aciklama = dto.Aciklama,
                    ReferansNo = dto.ReferansNo,
                    Tarih = DateTime.Now
                };

                await _unitOfWork.Repository<StokHareket>().AddAsync(hareket);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok çıkışı yapılırken hata oluştu");
                return false;
            }
        }

        public async Task<bool> StokTransferiAsync(StokTransferDto dto)
        {
            try
            {
                // Kaynak işletmeden ürün stokunu bul
                var kaynakStok = await _unitOfWork.Repository<Stok>()
                    .GetFirstOrDefaultAsync(predicate: s => s.IsletmeId == dto.KaynakIsletmeId && s.UrunId == dto.UrunId);
                
                if (kaynakStok == null || kaynakStok.MevcutStok < dto.TransferMiktari) return false;

                kaynakStok.MevcutStok -= dto.TransferMiktari;
                _unitOfWork.Repository<Stok>().Update(kaynakStok);

                // Hedef işletmede ürün stokunu bul veya oluştur
                var hedefStok = await _unitOfWork.Repository<Stok>()
                    .GetFirstOrDefaultAsync(predicate: s => s.IsletmeId == dto.HedefIsletmeId && s.UrunId == dto.UrunId);
                
                if (hedefStok == null)
                {
                    hedefStok = new Stok
                    {
                        IsletmeId = dto.HedefIsletmeId,
                        UrunId = dto.UrunId,
                        VaryantId = dto.UrunVaryantId,
                        MevcutStok = dto.TransferMiktari
                    };
                    await _unitOfWork.Repository<Stok>().AddAsync(hedefStok);
                }
                else
                {
                    hedefStok.MevcutStok += dto.TransferMiktari;
                    _unitOfWork.Repository<Stok>().Update(hedefStok);
                }

                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok transferi yapılırken hata oluştu");
                return false;
            }
        }

        public async Task<bool> StokSayimiAsync(StokSayimDto dto)
        {
            try
            {
                foreach (var detay in dto.SayimDetaylari)
                {
                    var stok = await _unitOfWork.Repository<Stok>().GetByIdAsync(detay.StokId);
                    if (stok == null) continue;

                    var fark = detay.SayilanMiktar - stok.MevcutStok;
                    stok.MevcutStok = detay.SayilanMiktar;
                    stok.SonSayimTarihi = dto.SayimTarihi;

                    _unitOfWork.Repository<Stok>().Update(stok);

                    // Sayım hareketi kaydet
                    var hareket = new StokHareket
                    {
                        StokId = detay.StokId,
                        HareketTipi = "Sayim",
                        Miktar = Math.Abs(fark),
                        Aciklama = $"Sayım farkı: {fark}. {detay.Aciklama}",
                        Tarih = dto.SayimTarihi
                    };

                    await _unitOfWork.Repository<StokHareket>().AddAsync(hareket);
                }

                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok sayımı yapılırken hata oluştu");
                return false;
            }
        }

        public async Task<IEnumerable<StokUyariDto>> GetDusukStokUyarilariAsync()
        {
            try
            {
                var stoklar = await _unitOfWork.Repository<Stok>()
                    .GetAllAsync(
                        predicate: s => s.MevcutStok <= s.Urun.MinimumStok,
                        include: s => s.Include(x => x.Urun).Include(x => x.Isletme)
                    );

                return _mapper.Map<IEnumerable<StokUyariDto>>(stoklar);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Düşük stok uyarıları getirilirken hata oluştu");
                return new List<StokUyariDto>();
            }
        }

        public async Task<IEnumerable<StokHareketDto>> GetStokHareketleriAsync(int? urunId = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null)
        {
            try
            {
                IQueryable<StokHareket> query = _unitOfWork.Repository<StokHareket>().GetQueryable()
                    .Include(h => h.Stok)
                    .ThenInclude(s => s.Urun);

                if (urunId.HasValue)
                    query = query.Where(h => h.Stok.UrunId == urunId.Value);

                if (baslangicTarihi.HasValue)
                    query = query.Where(h => h.Tarih >= baslangicTarihi.Value);

                if (bitisTarihi.HasValue)
                    query = query.Where(h => h.Tarih <= bitisTarihi.Value);

                var hareketler = await query.OrderByDescending(h => h.Tarih).ToListAsync();
                return _mapper.Map<IEnumerable<StokHareketDto>>(hareketler);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok hareketleri getirilirken hata oluştu");
                return new List<StokHareketDto>();
            }
        }

        public async Task<StokIstatistikDto> GetStokIstatistikleriAsync(int? isletmeId = null)
        {
            try
            {
                var stoklar = await _unitOfWork.Repository<Stok>()
                    .GetAllAsync(include: s => s.Include(x => x.Urun));

                var istatistik = new StokIstatistikDto
                {
                    ToplamUrunSayisi = stoklar.Count(),
                    ToplamStokMiktari = stoklar.Sum(s => s.MevcutStok),
                    DusukStokUyarisiSayisi = stoklar.Count(s => s.MevcutStok <= s.Urun.MinimumStok),
                    StokYokUrunSayisi = stoklar.Count(s => s.MevcutStok == 0),
                    StokVarUrunSayisi = stoklar.Count(s => s.MevcutStok > 0)
                };

                return istatistik;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok istatistikleri hesaplanırken hata oluştu");
                return new StokIstatistikDto();
            }
        }

        public async Task<(IEnumerable<StokListDto> Items, int TotalCount)> GetPagedStoklarAsync(
            int page, int pageSize, string? searchTerm = null, int? kategoriId = null, string? stokDurumu = null)
        {
            try
            {
                IQueryable<Stok> query = _unitOfWork.Repository<Stok>().GetQueryable()
                    .Include(s => s.Urun)
                    .Include(s => s.Isletme);

                if (!string.IsNullOrEmpty(searchTerm))
                    query = query.Where(s => s.Urun.UrunAdi.Contains(searchTerm));

                if (kategoriId.HasValue)
                    query = query.Where(s => s.Urun.KategoriId == kategoriId.Value);

                if (!string.IsNullOrEmpty(stokDurumu))
                {
                    switch (stokDurumu.ToLower())
                    {
                        case "dusuk":
                            query = query.Where(s => s.MevcutStok <= s.Urun.MinimumStok);
                            break;
                        case "tukendi":
                            query = query.Where(s => s.MevcutStok == 0);
                            break;
                    }
                }

                var totalCount = await query.CountAsync();
                var stoklar = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var mappedStoklar = _mapper.Map<IEnumerable<StokListDto>>(stoklar);
                return (mappedStoklar, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sayfalı stoklar getirilirken hata oluştu");
                return (new List<StokListDto>(), 0);
            }
        }

        // Dashboard için ek method
        public async Task<IEnumerable<StokUyariDto>?> GetStokUyarilariAsync(int isletmeId)
        {
            try
            {
                var stoklar = await _unitOfWork.Repository<Stok>()
                    .GetAllAsync(
                        predicate: s => s.IsletmeId == isletmeId && s.MevcutStok <= s.Urun.MinimumStok,
                        include: s => s.Include(x => x.Urun));

                var uyarilar = stoklar.Select(s => new StokUyariDto
                {
                    UrunId = s.UrunId,
                    MevcutMiktar = s.MevcutStok,
                    MinimumStokMiktari = s.Urun.MinimumStok,
                    UyariMesaji = $"{s.Urun?.UrunAdi} ürünü için stok yetersiz",
                    UyariTarihi = DateTime.Now,
                    Okundu = false
                });

                return uyarilar;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok uyarıları getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return null;
            }
        }

        public async Task<IEnumerable<StokUyariDto>?> GetKritikStokUyarilariAsync(int isletmeId, int limit = 10)
        {
            try
            {
                var stoklar = await _unitOfWork.Repository<Stok>()
                    .GetAllAsync(
                        predicate: s => s.IsletmeId == isletmeId && s.MevcutStok <= 10, // Minimum stok 10 olarak kabul ediyoruz
                        include: s => s.Include(x => x.Urun),
                        orderBy: s => s.OrderBy(x => x.MevcutStok)
                    );

                return stoklar.Take(limit).Select(s => new StokUyariDto
                {
                    UrunId = s.UrunId,
                    UrunAdi = s.Urun?.UrunAdi ?? "",
                    MevcutMiktar = s.MevcutStok,
                    MinimumStokMiktari = 10, // Sabit minimum stok değeri
                    UyariMesaji = $"{s.Urun?.UrunAdi} stoku kritik seviyede ({s.MevcutStok}/10)",
                    UyariTarihi = DateTime.Now,
                    Okundu = false
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kritik stok uyarıları getirilirken hata oluştu");
                return new List<StokUyariDto>();
            }
        }
    }
}