using AutoMapper;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KuaforSistemi.Core.Services
{
    public class UrunService : IUrunService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UrunService> _logger;

        public UrunService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UrunService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<UrunListDto>> GetPagedUrunlerAsync(
            int pageNumber, int pageSize, string? searchTerm = null, int? kategoriId = null, 
            int? markaId = null, decimal? minFiyat = null, decimal? maxFiyat = null, bool sadeceStoktakiler = false)
        {
            try
            {
                var query = _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif);

                // Arama terimi filtresi
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(u => u.UrunAdi.Contains(searchTerm) ||
                                           (u.KisaAciklama != null && u.KisaAciklama.Contains(searchTerm)) ||
                                           (u.Etiketler != null && u.Etiketler.Contains(searchTerm)));
                }

                // Kategori filtresi
                if (kategoriId.HasValue)
                {
                    query = query.Where(u => u.KategoriId == kategoriId.Value);
                }

                // Marka filtresi
                if (markaId.HasValue)
                {
                    query = query.Where(u => u.MarkaId == markaId.Value);
                }

                // Fiyat filtreleri
                if (minFiyat.HasValue)
                {
                    query = query.Where(u => u.SatisFiyati >= minFiyat.Value);
                }

                if (maxFiyat.HasValue)
                {
                    query = query.Where(u => u.SatisFiyati <= maxFiyat.Value);
                }

                // Stok filtresi
                if (sadeceStoktakiler)
                {
                    query = query.Where(u => u.Stoklar.Sum(s => s.MevcutStok) > 0);
                }

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(u => u.KayitTarihi)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();

                return new PagedResponse<UrunListDto>(items, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sayfalı ürün listesi getirilirken hata oluştu");
                throw;
            }
        }

        public async Task<UrunDetayDto?> GetUrunByIdAsync(int id)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Varyantlar)
                    .Include(u => u.Stoklar)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (urun == null) return null;

                return new UrunDetayDto
                {
                    Id = urun.Id,
                    Ad = urun.UrunAdi,
                    KisaAciklama = urun.KisaAciklama,
                    DetayliAciklama = urun.DetayliAciklama,
                    Ozellikler = urun.Ozellikler,
                    KullanimAlanlari = urun.KullanimAlanlari,
                    Icerik = urun.Icerik,
                    KullanimTalimati = urun.KullanimTalimati,
                    Fiyat = urun.SatisFiyati,
                    AlisFiyati = urun.AlisFiyati,
                    IndirimFiyat = urun.IndirimFiyat,
                    IndirimBaslangic = urun.IndirimBaslangic,
                    IndirimBitis = urun.IndirimBitis,
                    Barkod = urun.Barkod,
                    UrunKodu = urun.UrunKodu,
                    Agirlik = urun.Agirlik,
                    Hacim = urun.Hacim,
                    Renk = urun.Renk,
                    Aroma = urun.Aroma,
                    MinimumStok = urun.MinimumStok,
                    KritikStok = urun.KritikStok,
                    ResimUrl = urun.AnaResimUrl,
                    GaleriResimleri = !string.IsNullOrEmpty(urun.GaleriResimleri) 
                        ? urun.GaleriResimleri.Split(',').ToList() 
                        : new List<string>(),
                    VideoUrl = urun.VideoUrl,
                    Etiketler = urun.Etiketler,
                    UcretsizKargoMu = urun.UcretsizKargoMu,
                    KategoriAdi = urun.Kategori?.KategoriAdi,
                    MarkaAdi = urun.Marka?.MarkaAdi,
                    StokMiktari = urun.Stoklar.Sum(s => s.MevcutStok),
                    Aktif = urun.Aktif,
                    YeniUrun = urun.YeniMi,
                    Populer = urun.PopulerMi,
                    OrtalamaPuan = urun.OrtalamaPuan,
                    YorumSayisi = urun.YorumSayisi,
                    SatisSayisi = urun.SatisSayisi,
                    GoruntulenmeSayisi = urun.GoruntulenmeSayisi,
                    KayitTarihi = urun.KayitTarihi,
                    Varyantlar = urun.Varyantlar.Select(v => new UrunVaryantDto
                    {
                        VaryantId = v.Id,
                        UrunId = v.UrunId,
                        VaryantAdi = v.VaryantAdi,
                        VaryantTipi = v.VaryantTipi,
                        EkFiyat = v.EkFiyat,
                        Barkod = v.Barkod,
                        UrunKodu = v.UrunKodu,
                        ResimUrl = v.ResimUrl,
                        SiraNo = v.SiraNo,
                        StokMiktari = v.Stoklar.Sum(s => s.MevcutStok)
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün detayı getirilirken hata oluştu. ID: {UrunId}", id);
                throw;
            }
        }

        public async Task<UrunDetayDto> CreateUrunAsync(UrunCreateDto createDto)
        {
            try
            {
                var urun = new Urun
                {
                    KategoriId = createDto.KategoriId ?? 0,
                    MarkaId = createDto.MarkaId,
                    UrunAdi = createDto.UrunAdi,
                    UrunSlug = createDto.UrunSlug ?? GenerateSlug(createDto.UrunAdi),
                    KisaAciklama = createDto.KisaAciklama,
                    DetayliAciklama = createDto.DetayliAciklama,
                    Ozellikler = createDto.Ozellikler,
                    KullanimAlanlari = createDto.KullanimAlanlari,
                    Icerik = createDto.Icerik,
                    KullanimTalimati = createDto.KullanimTalimati,
                    SatisFiyati = createDto.SatisFiyati,
                    AlisFiyati = createDto.AlisFiyati,
                    IndirimFiyat = createDto.IndirimFiyat,
                    IndirimBaslangic = createDto.IndirimBaslangic,
                    IndirimBitis = createDto.IndirimBitis,
                    Barkod = createDto.Barkod,
                    UrunKodu = createDto.UrunKodu ?? GenerateUrunKodu(),
                    Agirlik = createDto.Agirlik,
                    Hacim = createDto.Hacim,
                    Renk = createDto.Renk,
                    Aroma = createDto.Aroma,
                    MinimumStok = createDto.MinimumStok ?? 5,
                    KritikStok = createDto.KritikStok ?? 2,
                    AnaResimUrl = createDto.AnaResimUrl,
                    GaleriResimleri = createDto.GaleriResimleri,
                    VideoUrl = createDto.VideoUrl,
                    MetaTitle = createDto.MetaTitle,
                    MetaDescription = createDto.MetaDescription,
                    Etiketler = createDto.Etiketler,
                    PopulerMi = createDto.PopulerMi,
                    YeniMi = createDto.YeniMi,
                    UcretsizKargoMu = createDto.UcretsizKargoMu,
                    Aktif = true,
                    KayitTarihi = DateTime.Now,
                    OlusturanKullaniciId = GetCurrentUserId()
                };

                await _unitOfWork.Repository<Urun>().AddAsync(urun);
                await _unitOfWork.SaveChangesAsync();

                return await GetUrunByIdAsync(urun.Id) ?? throw new InvalidOperationException("Ürün oluşturulamadı");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün oluşturulurken hata oluştu");
                throw;
            }
        }

        public async Task<UrunDetayDto?> UpdateUrunAsync(int id, UrunUpdateDto updateDto)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
                if (urun == null) return null;

                urun.KategoriId = updateDto.KategoriId ?? urun.KategoriId;
                urun.MarkaId = updateDto.MarkaId;
                urun.UrunAdi = updateDto.UrunAdi;
                urun.KisaAciklama = updateDto.KisaAciklama;
                urun.DetayliAciklama = updateDto.DetayliAciklama;
                urun.Ozellikler = updateDto.Ozellikler;
                urun.KullanimAlanlari = updateDto.KullanimAlanlari;
                urun.Icerik = updateDto.Icerik;
                urun.KullanimTalimati = updateDto.KullanimTalimati;
                urun.SatisFiyati = updateDto.SatisFiyati;
                urun.AlisFiyati = updateDto.AlisFiyati;
                urun.IndirimFiyat = updateDto.IndirimFiyat;
                urun.IndirimBaslangic = updateDto.IndirimBaslangic;
                urun.IndirimBitis = updateDto.IndirimBitis;
                urun.Barkod = updateDto.Barkod;
                urun.UrunKodu = updateDto.UrunKodu;
                urun.Agirlik = updateDto.Agirlik;
                urun.Hacim = updateDto.Hacim;
                urun.Renk = updateDto.Renk;
                urun.Aroma = updateDto.Aroma;
                urun.MinimumStok = updateDto.MinimumStok ?? urun.MinimumStok;
                urun.KritikStok = updateDto.KritikStok ?? urun.KritikStok;
                urun.AnaResimUrl = updateDto.AnaResimUrl;
                urun.GaleriResimleri = string.Join(",", updateDto.GaleriResimleri);
                urun.VideoUrl = updateDto.VideoUrl;
                urun.MetaTitle = updateDto.MetaTitle;
                urun.MetaDescription = updateDto.MetaDescription;
                urun.Etiketler = updateDto.Etiketler;
                urun.PopulerMi = updateDto.PopulerMi;
                urun.YeniMi = updateDto.YeniMi;
                urun.UcretsizKargoMu = updateDto.UcretsizKargoMu;
                urun.Aktif = updateDto.Aktif;
                urun.SonGuncelleme = DateTime.Now;
                urun.GuncelleyenKullaniciId = GetCurrentUserId();

                _unitOfWork.Repository<Urun>().Update(urun);
                await _unitOfWork.SaveChangesAsync();

                return await GetUrunByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün güncellenirken hata oluştu. ID: {UrunId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteUrunAsync(int id)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
                if (urun == null) return false;

                _unitOfWork.Repository<Urun>().Delete(urun);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün silinirken hata oluştu. ID: {UrunId}", id);
                throw;
            }
        }

        public async Task<bool> UpdateUrunFiyatAsync(int id, decimal yeniFiyat)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
                if (urun == null) return false;

                urun.SatisFiyati = yeniFiyat;
                urun.SonGuncelleme = DateTime.Now;
                urun.GuncelleyenKullaniciId = GetCurrentUserId();

                _unitOfWork.Repository<Urun>().Update(urun);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün fiyatı güncellenirken hata oluştu. ID: {UrunId}", id);
                throw;
            }
        }

        public async Task<bool> UpdateUrunDurumAsync(int id, bool aktif)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
                if (urun == null) return false;

                urun.Aktif = aktif;
                urun.SonGuncelleme = DateTime.Now;
                urun.GuncelleyenKullaniciId = GetCurrentUserId();

                _unitOfWork.Repository<Urun>().Update(urun);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün durumu güncellenirken hata oluştu. ID: {UrunId}", id);
                throw;
            }
        }

        public async Task<List<UrunListDto>> GetPopulerUrunlerAsync(int limit = 10)
        {
            try
            {
                return await _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && u.PopulerMi)
                    .OrderByDescending(u => u.SatisSayisi)
                    .Take(limit)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Popüler ürünler getirilirken hata oluştu");
                throw;
            }
        }

        public async Task<List<UrunListDto>> GetYeniUrunlerAsync(int limit = 10)
        {
            try
            {
                return await _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && u.YeniMi)
                    .OrderByDescending(u => u.KayitTarihi)
                    .Take(limit)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yeni ürünler getirilirken hata oluştu");
                throw;
            }
        }

        public async Task<List<UrunListDto>> GetIndirimliUrunlerAsync(int limit = 10)
        {
            try
            {
                return await _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && u.IndirimFiyat.HasValue && u.IndirimFiyat < u.SatisFiyati)
                    .OrderByDescending(u => (u.SatisFiyati - u.IndirimFiyat) / u.SatisFiyati)
                    .Take(limit)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İndirimli ürünler getirilirken hata oluştu");
                throw;
            }
        }

        public async Task<PagedResponse<UrunListDto>> GetUrunlerByKategoriAsync(int kategoriId, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var query = _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && u.KategoriId == kategoriId);

                var totalCount = await query.CountAsync();
                var items = await query
                    .OrderByDescending(u => u.KayitTarihi)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();

                return new PagedResponse<UrunListDto>(items, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategoriye göre ürünler getirilirken hata oluştu. KategoriId: {KategoriId}", kategoriId);
                throw;
            }
        }

        public async Task<PagedResponse<UrunListDto>> GetUrunlerByMarkaAsync(int markaId, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var query = _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && u.MarkaId == markaId);

                var totalCount = await query.CountAsync();
                var items = await query
                    .OrderByDescending(u => u.KayitTarihi)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();

                return new PagedResponse<UrunListDto>(items, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Markaya göre ürünler getirilirken hata oluştu. MarkaId: {MarkaId}", markaId);
                throw;
            }
        }

        public async Task<List<UrunListDto>> GetBenzerUrunlerAsync(int urunId, int limit = 5)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(urunId);
                if (urun == null) return new List<UrunListDto>();

                return await _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && u.Id != urunId && 
                               (u.KategoriId == urun.KategoriId || u.MarkaId == urun.MarkaId))
                    .OrderByDescending(u => u.SatisSayisi)
                    .Take(limit)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Benzer ürünler getirilirken hata oluştu. UrunId: {UrunId}", urunId);
                throw;
            }
        }

        public async Task<PagedResponse<UrunListDto>> SearchUrunlerAsync(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var query = _unitOfWork.Repository<Urun>().GetQueryable()
                    .Include(u => u.Kategori)
                    .Include(u => u.Marka)
                    .Include(u => u.Stoklar)
                    .Where(u => u.Aktif && 
                               (u.UrunAdi.Contains(searchTerm) ||
                                (u.KisaAciklama != null && u.KisaAciklama.Contains(searchTerm)) ||
                                (u.DetayliAciklama != null && u.DetayliAciklama.Contains(searchTerm)) ||
                                (u.Etiketler != null && u.Etiketler.Contains(searchTerm))));

                var totalCount = await query.CountAsync();
                var items = await query
                    .OrderByDescending(u => u.GoruntulenmeSayisi)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UrunListDto
                    {
                        Id = u.Id,
                        Ad = u.UrunAdi,
                        KisaAciklama = u.KisaAciklama,
                        Fiyat = u.SatisFiyati,
                        IndirimFiyat = u.IndirimFiyat,
                        ResimUrl = u.AnaResimUrl,
                        KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : null,
                        MarkaAdi = u.Marka != null ? u.Marka.MarkaAdi : null,
                        StokMiktari = u.Stoklar.Sum(s => s.MevcutStok),
                        Aktif = u.Aktif,
                        YeniUrun = u.YeniMi,
                        Populer = u.PopulerMi,
                        OrtalamaPuan = u.OrtalamaPuan,
                        YorumSayisi = u.YorumSayisi,
                        KayitTarihi = u.KayitTarihi
                    })
                    .ToListAsync();

                return new PagedResponse<UrunListDto>(items, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün arama yapılırken hata oluştu. SearchTerm: {SearchTerm}", searchTerm);
                throw;
            }
        }

        public async Task<string?> UploadUrunResimAsync(int urunId, byte[] fileData, string fileName)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(urunId);
                if (urun == null) return null;

                var newFileName = $"urun_{urunId}_{Guid.NewGuid()}{Path.GetExtension(fileName)}";
                var filePath = Path.Combine("wwwroot", "uploads", "urunler", newFileName);
                
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                
                await File.WriteAllBytesAsync(filePath, fileData);

                var resimUrl = $"/uploads/urunler/{newFileName}";
                urun.AnaResimUrl = resimUrl;
                urun.SonGuncelleme = DateTime.Now;
                urun.GuncelleyenKullaniciId = GetCurrentUserId();

                _unitOfWork.Repository<Urun>().Update(urun);
                await _unitOfWork.SaveChangesAsync();

                return resimUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün resmi yüklenirken hata oluştu. UrunId: {UrunId}", urunId);
                throw;
            }
        }

        public async Task<UrunIstatistikDto?> GetUrunIstatistikleriAsync(int urunId)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(urunId);
                if (urun == null) return null;

                return new UrunIstatistikDto
                {
                    ToplamUrun = 1,
                    AktifUrun = urun.Aktif ? 1 : 0,
                    PasifUrun = urun.Aktif ? 0 : 1,
                    OrtalamaPiyat = urun.SatisFiyati,
                    EnYuksekFiyat = urun.SatisFiyati,
                    EnDusukFiyat = urun.SatisFiyati
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün istatistikleri getirilirken hata oluştu. UrunId: {UrunId}", urunId);
                throw;
            }
        }

        public async Task<TopluIslemSonucDto> TopluUrunIslemAsync(TopluUrunIslemDto request)
        {
            try
            {
                var sonuc = new TopluIslemSonucDto
                {
                    ToplamIslem = request.UrunIdleri.Count
                };

                foreach (var urunId in request.UrunIdleri)
                {
                    try
                    {
                        var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(urunId);
                        if (urun == null)
                        {
                            sonuc.Hatalar.Add($"Ürün bulunamadı: {urunId}");
                            sonuc.BasarisizIslem++;
                            continue;
                        }

                        switch (request.IslemTipi.ToLower())
                        {
                            case "aktif":
                                urun.Aktif = true;
                                break;
                            case "pasif":
                                urun.Aktif = false;
                                break;
                            case "sil":
                                _unitOfWork.Repository<Urun>().Delete(urun);
                                break;
                            default:
                                sonuc.Hatalar.Add($"Geçersiz işlem tipi: {request.IslemTipi}");
                                sonuc.BasarisizIslem++;
                                continue;
                        }

                        if (request.IslemTipi.ToLower() != "sil")
                        {
                            urun.SonGuncelleme = DateTime.Now;
                            urun.GuncelleyenKullaniciId = GetCurrentUserId();
                            _unitOfWork.Repository<Urun>().Update(urun);
                        }

                        sonuc.BasariliIslem++;
                    }
                    catch (Exception ex)
                    {
                        sonuc.Hatalar.Add($"Ürün {urunId} işlenirken hata: {ex.Message}");
                        sonuc.BasarisizIslem++;
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                sonuc.Mesaj = $"{sonuc.BasariliIslem} ürün başarıyla işlendi, {sonuc.BasarisizIslem} ürün işlenemedi";

                return sonuc;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplu ürün işlemi yapılırken hata oluştu");
                throw;
            }
        }

        // Eski metodlar (geriye uyumluluk için)
        public async Task<IEnumerable<UrunListDto>> GetAllUrunlerAsync()
        {
            try
            {
                var result = await GetPagedUrunlerAsync(1, 1000);
                return result.Items;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tüm ürünler getirilirken hata oluştu");
                throw;
            }
        }

        public async Task<bool> ToggleUrunStatusAsync(int id)
        {
            try
            {
                var urun = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
                if (urun == null) return false;

                return await UpdateUrunDurumAsync(id, !urun.Aktif);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün durumu değiştirilirken hata oluştu. ID: {UrunId}", id);
                throw;
            }
        }

        public async Task<UrunIstatistikDto> GetUrunIstatistikleriAsync()
        {
            try
            {
                var urunler = await _unitOfWork.Repository<Urun>().GetAllAsync();
                
                return new UrunIstatistikDto
                {
                    ToplamUrun = urunler.Count(),
                    AktifUrun = urunler.Count(u => u.Aktif),
                    PasifUrun = urunler.Count(u => !u.Aktif),
                    OrtalamaPiyat = urunler.Any() ? urunler.Average(u => u.SatisFiyati) : 0,
                    EnYuksekFiyat = urunler.Any() ? urunler.Max(u => u.SatisFiyati) : 0,
                    EnDusukFiyat = urunler.Any() ? urunler.Min(u => u.SatisFiyati) : 0
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Genel ürün istatistikleri getirilirken hata oluştu");
                throw;
            }
        }

        public async Task<bool> BulkUpdatePricesAsync(IEnumerable<int> urunIds, decimal percentage, bool isIncrease)
        {
            try
            {
                var urunler = await _unitOfWork.Repository<Urun>()
                    .GetQueryable()
                    .Where(u => urunIds.Contains(u.Id))
                    .ToListAsync();

                foreach (var urun in urunler)
                {
                    var multiplier = isIncrease ? (1 + percentage / 100) : (1 - percentage / 100);
                    urun.SatisFiyati = Math.Round(urun.SatisFiyati * multiplier, 2);
                    urun.SonGuncelleme = DateTime.Now;
                    urun.GuncelleyenKullaniciId = GetCurrentUserId();
                }

                _unitOfWork.Repository<Urun>().UpdateRange(urunler);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplu fiyat güncellemesi yapılırken hata oluştu");
                throw;
            }
        }

        public async Task<bool> BulkUpdateStatusAsync(IEnumerable<int> urunIds, bool aktif)
        {
            try
            {
                var urunler = await _unitOfWork.Repository<Urun>()
                    .GetQueryable()
                    .Where(u => urunIds.Contains(u.Id))
                    .ToListAsync();

                foreach (var urun in urunler)
                {
                    urun.Aktif = aktif;
                    urun.SonGuncelleme = DateTime.Now;
                    urun.GuncelleyenKullaniciId = GetCurrentUserId();
                }

                _unitOfWork.Repository<Urun>().UpdateRange(urunler);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplu durum güncellemesi yapılırken hata oluştu");
                throw;
            }
        }

        public async Task<bool> BulkUpdateCategoryAsync(IEnumerable<int> urunIds, int kategoriId)
        {
            try
            {
                var urunler = await _unitOfWork.Repository<Urun>()
                    .GetQueryable()
                    .Where(u => urunIds.Contains(u.Id))
                    .ToListAsync();

                foreach (var urun in urunler)
                {
                    urun.KategoriId = kategoriId;
                    urun.SonGuncelleme = DateTime.Now;
                    urun.GuncelleyenKullaniciId = GetCurrentUserId();
                }

                _unitOfWork.Repository<Urun>().UpdateRange(urunler);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplu kategori güncellemesi yapılırken hata oluştu");
                throw;
            }
        }

        private string GenerateSlug(string text)
        {
            return text.ToLowerInvariant()
                      .Replace(" ", "-")
                      .Replace("ç", "c")
                      .Replace("ğ", "g")
                      .Replace("ı", "i")
                      .Replace("ö", "o")
                      .Replace("ş", "s")
                      .Replace("ü", "u");
        }

        private string GenerateUrunKodu()
        {
            return $"URN{DateTime.Now:yyyyMMddHHmmss}";
        }

        private int? GetCurrentUserId()
        {
            // Bu metod HttpContext'ten kullanıcı ID'sini almalı
            // Şimdilik sabit değer dönüyoruz
            return 1;
        }
    }
}