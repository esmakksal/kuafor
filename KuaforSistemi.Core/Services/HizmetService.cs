using AutoMapper;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KuaforSistemi.Core.Services
{
    public class HizmetService : IHizmetService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<HizmetService> _logger;

        public HizmetService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<HizmetService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<List<HizmetListDto>>> GetAllAsync()
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(
                        include: h => h.Include(x => x.Isletme)
                                      .Include(x => x.Degerlendirmeler)
                    );

                var result = _mapper.Map<List<HizmetListDto>>(hizmetler);
                return ApiResponse<List<HizmetListDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmetler getirilirken hata oluştu");
                return ApiResponse<List<HizmetListDto>>.ErrorResult("Hizmetler getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<HizmetListDto>>> GetByIsletmeIdAsync(int isletmeId)
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(
                        predicate: h => h.IsletmeId == isletmeId && h.Aktif,
                        include: h => h.Include(x => x.Isletme)
                                      .Include(x => x.Degerlendirmeler)
                    );

                var result = _mapper.Map<List<HizmetListDto>>(hizmetler);
                return ApiResponse<List<HizmetListDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İşletme hizmetleri getirilirken hata oluştu. IsletmeId: {IsletmeId}", isletmeId);
                return ApiResponse<List<HizmetListDto>>.ErrorResult("İşletme hizmetleri getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<HizmetDetayDto>> GetByIdAsync(int id)
        {
            try
            {
                var hizmet = await _unitOfWork.Repository<Hizmet>()
                    .GetByIdAsync(
                        id,
                        include: h => h.Include(x => x.Isletme)
                                      .Include(x => x.Degerlendirmeler)
                                      .ThenInclude(d => d.Musteri)
                    );

                if (hizmet == null)
                    return ApiResponse<HizmetDetayDto>.ErrorResult("Hizmet bulunamadı");

                var result = _mapper.Map<HizmetDetayDto>(hizmet);
                return ApiResponse<HizmetDetayDto>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet detayı getirilirken hata oluştu. Id: {Id}", id);
                return ApiResponse<HizmetDetayDto>.ErrorResult("Hizmet detayı getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<HizmetDetayDto>> CreateAsync(HizmetCreateDto dto)
        {
            try
            {
                var hizmet = _mapper.Map<Hizmet>(dto);
                hizmet.KayitTarihi = DateTime.Now;
                hizmet.Aktif = true;

                await _unitOfWork.Repository<Hizmet>().AddAsync(hizmet);
                await _unitOfWork.SaveChangesAsync();

                var result = await GetByIdAsync(hizmet.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet oluşturulurken hata oluştu");
                return ApiResponse<HizmetDetayDto>.ErrorResult("Hizmet oluşturulurken hata oluştu");
            }
        }

        public async Task<ApiResponse<HizmetDetayDto>> UpdateAsync(int id, HizmetUpdateDto dto)
        {
            try
            {
                var hizmet = await _unitOfWork.Repository<Hizmet>().GetByIdAsync(id);
                if (hizmet == null)
                    return ApiResponse<HizmetDetayDto>.ErrorResult("Hizmet bulunamadı");

                _mapper.Map(dto, hizmet);
                hizmet.SonGuncelleme = DateTime.Now;

                _unitOfWork.Repository<Hizmet>().Update(hizmet);
                await _unitOfWork.SaveChangesAsync();

                var result = await GetByIdAsync(id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet güncellenirken hata oluştu. Id: {Id}", id);
                return ApiResponse<HizmetDetayDto>.ErrorResult("Hizmet güncellenirken hata oluştu");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var hizmet = await _unitOfWork.Repository<Hizmet>().GetByIdAsync(id);
                if (hizmet == null)
                    return ApiResponse<bool>.ErrorResult("Hizmet bulunamadı");

                // Soft delete
                hizmet.Aktif = false;
                hizmet.SonGuncelleme = DateTime.Now;

                _unitOfWork.Repository<Hizmet>().Update(hizmet);
                await _unitOfWork.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResult(true, "Hizmet başarıyla silindi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet silinirken hata oluştu. Id: {Id}", id);
                return ApiResponse<bool>.ErrorResult("Hizmet silinirken hata oluştu");
            }
        }

        public async Task<ApiResponse<bool>> SetActiveStatusAsync(int id, bool isActive)
        {
            try
            {
                var hizmet = await _unitOfWork.Repository<Hizmet>().GetByIdAsync(id);
                if (hizmet == null)
                    return ApiResponse<bool>.ErrorResult("Hizmet bulunamadı");

                hizmet.Aktif = isActive;
                hizmet.SonGuncelleme = DateTime.Now;

                _unitOfWork.Repository<Hizmet>().Update(hizmet);
                await _unitOfWork.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResult(true, $"Hizmet durumu {(isActive ? "aktif" : "pasif")} olarak güncellendi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet durumu güncellenirken hata oluştu. Id: {Id}", id);
                return ApiResponse<bool>.ErrorResult("Hizmet durumu güncellenirken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<HizmetListDto>>> SearchAsync(string searchTerm)
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(
                        predicate: h => h.Aktif && 
                                       (h.HizmetAdi.Contains(searchTerm) || 
                                        h.Aciklama.Contains(searchTerm) ||
                                        (h.Kategori != null && h.Kategori.Contains(searchTerm))),
                        include: h => h.Include(x => x.Isletme)
                                      .Include(x => x.Degerlendirmeler)
                    );

                var result = _mapper.Map<List<HizmetListDto>>(hizmetler);
                return ApiResponse<List<HizmetListDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet arama yapılırken hata oluştu. SearchTerm: {SearchTerm}", searchTerm);
                return ApiResponse<List<HizmetListDto>>.ErrorResult("Hizmet arama yapılırken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<HizmetListDto>>> GetByKategoriAsync(int kategoriId)
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(
                        predicate: h => h.Aktif,
                        include: h => h.Include(x => x.Isletme)
                                      .Include(x => x.Degerlendirmeler)
                    );

                var result = _mapper.Map<List<HizmetListDto>>(hizmetler);
                return ApiResponse<List<HizmetListDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategori hizmetleri getirilirken hata oluştu. KategoriId: {KategoriId}", kategoriId);
                return ApiResponse<List<HizmetListDto>>.ErrorResult("Kategori hizmetleri getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<HizmetListDto>>> GetPopularServicesAsync(int count = 10)
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(
                        predicate: h => h.Aktif,
                        include: h => h.Include(x => x.Isletme)
                                      .Include(x => x.Degerlendirmeler)
                                      .Include(x => x.Randevular),
                        orderBy: h => h.OrderByDescending(x => x.Randevular.Count)
                                      .ThenByDescending(x => x.Degerlendirmeler.Any() ? x.Degerlendirmeler.Average(d => d.GenelPuan ?? 0) : 0),
                        take: count
                    );

                var result = _mapper.Map<List<HizmetListDto>>(hizmetler);
                return ApiResponse<List<HizmetListDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Popüler hizmetler getirilirken hata oluştu");
                return ApiResponse<List<HizmetListDto>>.ErrorResult("Popüler hizmetler getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<Dictionary<string, decimal>>> GetPriceRangeAsync()
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(predicate: h => h.Aktif);

                if (!hizmetler.Any())
                    return ApiResponse<Dictionary<string, decimal>>.SuccessResult(new Dictionary<string, decimal>());

                var priceRange = new Dictionary<string, decimal>
                {
                    { "MinPrice", hizmetler.Min(h => h.Fiyat) },
                    { "MaxPrice", hizmetler.Max(h => h.Fiyat) },
                    { "AvgPrice", hizmetler.Average(h => h.Fiyat) }
                };

                return ApiResponse<Dictionary<string, decimal>>.SuccessResult(priceRange);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fiyat aralığı hesaplanırken hata oluştu");
                return ApiResponse<Dictionary<string, decimal>>.ErrorResult("Fiyat aralığı hesaplanırken hata oluştu");
            }
        }

        public async Task<ApiResponse<List<HizmetDegerlendirmeDto>>> GetReviewsAsync(int hizmetId)
        {
            try
            {
                var degerlendirmeler = await _unitOfWork.Repository<HizmetDegerlendirme>()
                    .GetAllAsync(
                        predicate: d => d.HizmetId == hizmetId,
                        include: d => d.Include(x => x.Musteri),
                        orderBy: d => d.OrderByDescending(x => x.KayitTarihi)
                    );

                var result = _mapper.Map<List<HizmetDegerlendirmeDto>>(degerlendirmeler);
                return ApiResponse<List<HizmetDegerlendirmeDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet değerlendirmeleri getirilirken hata oluştu. HizmetId: {HizmetId}", hizmetId);
                return ApiResponse<List<HizmetDegerlendirmeDto>>.ErrorResult("Hizmet değerlendirmeleri getirilirken hata oluştu");
            }
        }

        public async Task<ApiResponse<HizmetDegerlendirmeDto>> AddReviewAsync(HizmetDegerlendirmeCreateDto dto)
        {
            try
            {
                var degerlendirme = _mapper.Map<HizmetDegerlendirme>(dto);
                degerlendirme.KayitTarihi = DateTime.Now;

                await _unitOfWork.Repository<HizmetDegerlendirme>().AddAsync(degerlendirme);
                await _unitOfWork.SaveChangesAsync();

                var result = await _unitOfWork.Repository<HizmetDegerlendirme>()
                    .GetByIdAsync(degerlendirme.Id, include: d => d.Include(x => x.Musteri));

                var mappedResult = _mapper.Map<HizmetDegerlendirmeDto>(result);
                return ApiResponse<HizmetDegerlendirmeDto>.SuccessResult(mappedResult, "Değerlendirme başarıyla eklendi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet değerlendirmesi eklenirken hata oluştu");
                return ApiResponse<HizmetDegerlendirmeDto>.ErrorResult("Hizmet değerlendirmesi eklenirken hata oluştu");
            }
        }

        // Dashboard için ek method
        public async Task<List<HizmetListDto>?> GetAllHizmetlerAsync()
        {
            try
            {
                var hizmetler = await _unitOfWork.Repository<Hizmet>()
                    .GetAllAsync(include: h => h.Include(x => x.Isletme));

                return _mapper.Map<List<HizmetListDto>>(hizmetler);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tüm hizmetler getirilirken hata oluştu");
                return null;
            }
        }
    }
}
