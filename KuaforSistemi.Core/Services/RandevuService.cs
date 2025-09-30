using AutoMapper;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KuaforSistemi.Core.Services
{
    public class RandevuService : IRandevuService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<RandevuService> _logger;

        public RandevuService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<RandevuService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<RandevuDto>> GetRandevuByIdAsync(int id)
        {
            try
            {
                var randevu = await _unitOfWork.Repository<Randevu>()
                    .GetByIdAsync(id, include: r => r.Include(x => x.Musteri)
                                                    .Include(x => x.Isletme)
                                                    .Include(x => x.Kuafor)
                                                    .Include(x => x.Hizmet));

                if (randevu == null)
                    return ApiResponse<RandevuDto>.ErrorResult("Randevu bulunamadı");

                var result = _mapper.Map<RandevuDto>(randevu);
                return ApiResponse<RandevuDto>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu getirilirken hata oluştu. Id: {Id}", id);
                return ApiResponse<RandevuDto>.ErrorResult("Randevu getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<PagedResponse<RandevuDto>>> GetRandevularAsync(RandevuSearchDto searchDto)
        {
            try
            {
                IQueryable<Randevu> query = _unitOfWork.Repository<Randevu>().GetQueryable()
                    .Include(r => r.Musteri)
                    .Include(r => r.Isletme)
                    .Include(r => r.Kuafor)
                    .Include(r => r.Hizmet);

                // Filtreleme
                if (searchDto.IsletmeId.HasValue)
                    query = query.Where(r => r.IsletmeId == searchDto.IsletmeId.Value);

                if (searchDto.MusteriId.HasValue)
                    query = query.Where(r => r.MusteriId == searchDto.MusteriId.Value);

                if (searchDto.KuaforId.HasValue)
                    query = query.Where(r => r.KuaforId == searchDto.KuaforId.Value);

                if (!string.IsNullOrEmpty(searchDto.Durum))
                    query = query.Where(r => r.Durum == searchDto.Durum);

                if (searchDto.BaslangicTarihi.HasValue)
                    query = query.Where(r => r.RandevuTarihi >= searchDto.BaslangicTarihi.Value);

                if (searchDto.BitisTarihi.HasValue)
                    query = query.Where(r => r.RandevuTarihi <= searchDto.BitisTarihi.Value);

                var totalCount = await query.CountAsync();
                var randevular = await query
                    .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                    .Take(searchDto.PageSize)
                    .OrderByDescending(r => r.RandevuTarihi)
                    .ToListAsync();

                var mappedRandevular = _mapper.Map<List<RandevuDto>>(randevular);
                var pagedResponse = new PagedResponse<RandevuDto>(
                    mappedRandevular, totalCount, searchDto.PageNumber, searchDto.PageSize);

                return ApiResponse<PagedResponse<RandevuDto>>.SuccessResult(pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevular getirilirken hata oluştu");
                return ApiResponse<PagedResponse<RandevuDto>>.ErrorResult("Randevular getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<RandevuDto>> CreateRandevuAsync(RandevuCreateDto createDto)
        {
            try
            {
                var randevu = _mapper.Map<Randevu>(createDto);
                randevu.Durum = "Beklemede";
                randevu.OdemeDurumu = "Beklemede";

                await _unitOfWork.Repository<Randevu>().AddAsync(randevu);
                await _unitOfWork.SaveChangesAsync();

                return await GetRandevuByIdAsync(randevu.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu oluşturulurken hata oluştu");
                return ApiResponse<RandevuDto>.ErrorResult("Randevu oluşturulurken hata oluştu");
            }
        }

        public async Task<ApiResponse<RandevuDto>> UpdateRandevuAsync(RandevuUpdateDto updateDto)
        {
            try
            {
                var randevu = await _unitOfWork.Repository<Randevu>().GetByIdAsync(updateDto.RandevuId);
                if (randevu == null)
                    return ApiResponse<RandevuDto>.ErrorResult("Randevu bulunamadı");

                _mapper.Map(updateDto, randevu);
                _unitOfWork.Repository<Randevu>().Update(randevu);
                await _unitOfWork.SaveChangesAsync();

                return await GetRandevuByIdAsync(randevu.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu güncellenirken hata oluştu");
                return ApiResponse<RandevuDto>.ErrorResult("Randevu güncellenirken hata oluştu");
            }
        }

        public async Task<ApiResponse<bool>> DeleteRandevuAsync(int id)
        {
            try
            {
                var randevu = await _unitOfWork.Repository<Randevu>().GetByIdAsync(id);
                if (randevu == null)
                    return ApiResponse<bool>.ErrorResult("Randevu bulunamadı");

                _unitOfWork.Repository<Randevu>().Delete(randevu);
                await _unitOfWork.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResult(true, "Randevu başarıyla silindi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu silinirken hata oluştu. Id: {Id}", id);
                return ApiResponse<bool>.ErrorResult("Randevu silinirken hata oluştu");
            }
        }

        public async Task<ApiResponse<bool>> ChangeRandevuStatusAsync(RandevuDurumDto durumDto)
        {
            try
            {
                var randevu = await _unitOfWork.Repository<Randevu>().GetByIdAsync(durumDto.RandevuId);
                if (randevu == null)
                    return ApiResponse<bool>.ErrorResult("Randevu bulunamadı");

                randevu.Durum = durumDto.Durum;
                if (!string.IsNullOrEmpty(durumDto.IptalNedeni))
                    randevu.IptalNedeni = durumDto.IptalNedeni;
                if (!string.IsNullOrEmpty(durumDto.Notlar))
                    randevu.Notlar = durumDto.Notlar;

                _unitOfWork.Repository<Randevu>().Update(randevu);
                await _unitOfWork.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResult(true, "Randevu durumu güncellendi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu durumu güncellenirken hata oluştu");
                return ApiResponse<bool>.ErrorResult("Randevu durumu güncellenirken hata oluştu");
            }
        }

        // Diğer interface metodları için basit implementasyonlar
        public async Task<ApiResponse<List<RandevuSlotDto>>> GetRandevuSlotlarAsync(int isletmeId, int? kuaforId, DateTime tarih)
        {
            // TODO: Implement
            return ApiResponse<List<RandevuSlotDto>>.SuccessResult(new List<RandevuSlotDto>());
        }

        public async Task<ApiResponse<RandevuSlotDto>> CreateRandevuSlotAsync(RandevuSlotCreateDto createDto)
        {
            // TODO: Implement
            return ApiResponse<RandevuSlotDto>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<bool>> DeleteRandevuSlotAsync(int slotId)
        {
            // TODO: Implement
            return ApiResponse<bool>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<List<MusaitSlotDto>>> GetMusaitSlotlarAsync(MusaitSlotSearchDto searchDto)
        {
            // TODO: Implement
            return ApiResponse<List<MusaitSlotDto>>.SuccessResult(new List<MusaitSlotDto>());
        }

        public async Task<ApiResponse<List<KuaforCalismaSaatiDto>>> GetKuaforCalismaSaatleriAsync(int kuaforId)
        {
            // TODO: Implement
            return ApiResponse<List<KuaforCalismaSaatiDto>>.SuccessResult(new List<KuaforCalismaSaatiDto>());
        }

        public async Task<ApiResponse<KuaforCalismaSaatiDto>> CreateOrUpdateCalismaSaatiAsync(KuaforCalismaSaatiCreateDto createDto)
        {
            // TODO: Implement
            return ApiResponse<KuaforCalismaSaatiDto>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<bool>> DeleteCalismaSaatiAsync(int id)
        {
            // TODO: Implement
            return ApiResponse<bool>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<List<RandevuTakvimDto>>> GetRandevuTakvimiAsync(int isletmeId, int? kuaforId, DateTime baslangic, DateTime bitis)
        {
            // TODO: Implement
            return ApiResponse<List<RandevuTakvimDto>>.SuccessResult(new List<RandevuTakvimDto>());
        }

        public async Task<ApiResponse<RandevuTakvimDto>> GetGunlukRandevularAsync(int isletmeId, int? kuaforId, DateTime tarih)
        {
            // TODO: Implement
            return ApiResponse<RandevuTakvimDto>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<RandevuIstatistikDto>> GetRandevuIstatistikleriAsync(int isletmeId, int? kuaforId, DateTime? baslangic, DateTime? bitis)
        {
            // TODO: Implement
            return ApiResponse<RandevuIstatistikDto>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<List<RandevuDto>>> GetGunlukRandevularListAsync(int isletmeId, DateTime tarih)
        {
            try
            {
                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.IsletmeId == isletmeId && r.RandevuTarihi.Date == tarih.Date,
                        include: r => r.Include(x => x.Musteri)
                                      .Include(x => x.Kuafor)
                                      .Include(x => x.Hizmet),
                        orderBy: r => r.OrderBy(x => x.RandevuSaati)
                    );

                var result = _mapper.Map<List<RandevuDto>>(randevular);
                return ApiResponse<List<RandevuDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Günlük randevular getirilirken hata oluştu");
                return ApiResponse<List<RandevuDto>>.ErrorResult("Günlük randevular getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<RandevuDto>>> GetKuaforRandevulariAsync(int kuaforId, DateTime tarih)
        {
            try
            {
                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.KuaforId == kuaforId && r.RandevuTarihi.Date == tarih.Date,
                        include: r => r.Include(x => x.Musteri)
                                      .Include(x => x.Isletme)
                                      .Include(x => x.Hizmet),
                        orderBy: r => r.OrderBy(x => x.RandevuSaati)
                    );

                var result = _mapper.Map<List<RandevuDto>>(randevular);
                return ApiResponse<List<RandevuDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kuaför randevuları getirilirken hata oluştu");
                return ApiResponse<List<RandevuDto>>.ErrorResult("Kuaför randevuları getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<RandevuDto>>> GetMusteriRandevulariAsync(int musteriId, bool sadeceBekleyenler = false)
        {
            try
            {
                IQueryable<Randevu> query = _unitOfWork.Repository<Randevu>().GetQueryable()
                    .Where(r => r.MusteriId == musteriId)
                    .Include(r => r.Isletme)
                    .Include(r => r.Kuafor)
                    .Include(r => r.Hizmet);

                if (sadeceBekleyenler)
                    query = query.Where(r => r.Durum == "Beklemede" || r.Durum == "Onaylandi");

                var randevular = await query
                    .OrderByDescending(r => r.RandevuTarihi)
                    .ToListAsync();

                var result = _mapper.Map<List<RandevuDto>>(randevular);
                return ApiResponse<List<RandevuDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Müşteri randevuları getirilirken hata oluştu");
                return ApiResponse<List<RandevuDto>>.ErrorResult("Müşteri randevuları getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<RandevuDto>> MusteriRandevuAlAsync(RandevuCreateDto createDto)
        {
            return await CreateRandevuAsync(createDto);
        }

        public async Task<ApiResponse<bool>> MusteriRandevuIptalAsync(int randevuId, string iptalNedeni)
        {
            var durumDto = new RandevuDurumDto
            {
                RandevuId = randevuId,
                Durum = "Iptal",
                IptalNedeni = iptalNedeni
            };
            return await ChangeRandevuStatusAsync(durumDto);
        }

        // Diğer metodlar için basit implementasyonlar
        public async Task<ApiResponse<bool>> OtomatikSlotOlusturAsync(int kuaforId, DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            return ApiResponse<bool>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<bool>> GecmisRandevulariTemizleAsync(DateTime tarih)
        {
            return ApiResponse<bool>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<List<RandevuDto>>> HatirlatmaGonderilecekRandevularAsync(int saatOncesi = 24)
        {
            return ApiResponse<List<RandevuDto>>.SuccessResult(new List<RandevuDto>());
        }

        public async Task<ApiResponse<bool>> RandevuMusaitMiAsync(int kuaforId, DateTime tarih, TimeSpan saat, int sure)
        {
            return ApiResponse<bool>.SuccessResult(true);
        }

        public async Task<ApiResponse<bool>> KuaforCalisiyorMuAsync(int kuaforId, DateTime tarih, TimeSpan saat)
        {
            return ApiResponse<bool>.SuccessResult(true);
        }

        public async Task<ApiResponse<List<string>>> RandevuCakismaKontrolAsync(int kuaforId, DateTime tarih, TimeSpan baslangic, TimeSpan bitis)
        {
            return ApiResponse<List<string>>.SuccessResult(new List<string>());
        }

        public async Task<ApiResponse<BulkOperationResult>> BulkRandevuStatusUpdateAsync(BulkOperationDto operationDto)
        {
            return ApiResponse<BulkOperationResult>.ErrorResult("Henüz implement edilmedi");
        }

        public async Task<ApiResponse<BulkOperationResult>> BulkSlotCreateAsync(List<RandevuSlotCreateDto> slots)
        {
            return ApiResponse<BulkOperationResult>.ErrorResult("Henüz implement edilmedi");
        }

        // Dashboard için ek method'lar
        public async Task<IEnumerable<RandevuListDto>?> GetRandevularByDateRangeAsync(int isletmeId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.IsletmeId == isletmeId && 
                                   r.RandevuTarihi >= startDate && 
                                   r.RandevuTarihi <= endDate,
                        include: r => r.Include(x => x.Musteri)
                                     .Include(x => x.Kuafor)
                                     .Include(x => x.Hizmet));

                return _mapper.Map<IEnumerable<RandevuListDto>>(randevular);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevular getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return null;
            }
        }

        public async Task<IEnumerable<RandevuListDto>?> GetGunlukRandevularForDashboardAsync(int isletmeId, int? kuaforId, DateTime tarih)
        {
            try
            {
                var startDate = tarih.Date;
                var endDate = startDate.AddDays(1);

                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.IsletmeId == isletmeId && 
                                   (!kuaforId.HasValue || r.KuaforId == kuaforId) &&
                                   r.RandevuTarihi >= startDate && 
                                   r.RandevuTarihi < endDate,
                        include: r => r.Include(x => x.Musteri)
                                     .Include(x => x.Kuafor)
                                     .Include(x => x.Hizmet));

                return _mapper.Map<IEnumerable<RandevuListDto>>(randevular);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Günlük randevular getirilirken hata oluştu. İşletme ID: {IsletmeId}, Tarih: {Tarih}", isletmeId, tarih);
                return null;
            }
        }

        public async Task<IEnumerable<RandevuListDto>?> GetSonRandevularAsync(int isletmeId, int limit = 10)
        {
            try
            {
                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.IsletmeId == isletmeId,
                        include: r => r.Include(x => x.Musteri)
                                      .Include(x => x.Kuafor)
                                      .Include(x => x.Hizmet),
                        orderBy: r => r.OrderByDescending(x => x.KayitTarihi)
                    );

                return randevular.Take(limit).Select(r => new RandevuListDto
                {
                    Id = r.Id,
                    MusteriAdi = r.Musteri?.AdSoyad ?? "",
                    KuaforAdi = r.Kuafor?.AdSoyad ?? "",
                    HizmetAdi = r.Hizmet?.HizmetAdi ?? "",
                    RandevuTarihi = r.RandevuTarihi,
                    Durum = r.Durum,
                    KayitTarihi = r.KayitTarihi
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Son randevular getirilirken hata oluştu");
                return new List<RandevuListDto>();
            }
        }

        public async Task<IEnumerable<RandevuListDto>?> GetGelirIstatistikleriAsync(int isletmeId, DateTime? baslangic = null, DateTime? bitis = null)
        {
            try
            {
                var startDate = baslangic ?? DateTime.Now.AddMonths(-1);
                var endDate = bitis ?? DateTime.Now;

                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.IsletmeId == isletmeId && 
                                       r.RandevuTarihi >= startDate && 
                                       r.RandevuTarihi <= endDate &&
                                       r.Durum == "Tamamlandi",
                        include: r => r.Include(x => x.Hizmet)
                    );

                return _mapper.Map<IEnumerable<RandevuListDto>>(randevular);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gelir istatistikleri getirilirken hata oluştu");
                return new List<RandevuListDto>();
            }
        }

        public async Task<IEnumerable<HizmetIstatistikDto>?> GetPopulerHizmetlerAsync(int isletmeId, int limit = 10)
        {
            try
            {
                var randevular = await _unitOfWork.Repository<Randevu>()
                    .GetAllAsync(
                        predicate: r => r.IsletmeId == isletmeId,
                        include: r => r.Include(x => x.Hizmet)
                    );

                var hizmetIstatistikleri = new List<HizmetIstatistikDto>
                {
                    new HizmetIstatistikDto
                    {
                        ToplamHizmet = randevular.Select(r => r.HizmetId).Distinct().Count(),
                        AktifHizmet = randevular.Select(r => r.HizmetId).Distinct().Count(),
                        PopulerHizmet = 1, // Şimdilik sabit değer
                        YeniHizmet = 0, // Şimdilik sabit değer
                        OnlineRezervasyonAktifHizmet = 0, // Şimdilik sabit değer
                        OrtalamaSure = 60, // Şimdilik sabit değer
                        OrtalamaTutar = randevular.Where(r => r.Hizmet != null).Average(r => r.Hizmet!.Fiyat),
                        EnYuksekTutar = randevular.Where(r => r.Hizmet != null).Max(r => r.Hizmet!.Fiyat),
                        EnDusukTutar = randevular.Where(r => r.Hizmet != null).Min(r => r.Hizmet!.Fiyat)
                    }
                }.Take(limit);

                return hizmetIstatistikleri;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Popüler hizmetler getirilirken hata oluştu");
                return new List<HizmetIstatistikDto>();
            }
        }
    }
}