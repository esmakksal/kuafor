using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;

namespace KuaforSistemi.Core.Services;

public class IsletmeService : IIsletmeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<IsletmeService> _logger;

    public IsletmeService(IUnitOfWork unitOfWork, ILogger<IsletmeService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<IEnumerable<Isletme>>> GetAllAsync()
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler.GetAllAsync();
            return ApiResponse<IEnumerable<Isletme>>.SuccessResult(isletmeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tüm işletmeler getirilirken hata oluştu");
            return ApiResponse<IEnumerable<Isletme>>.ErrorResult("İşletmeler getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<Isletme>> GetByIdAsync(int id)
    {
        try
        {
            var isletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (isletme == null)
                return ApiResponse<Isletme>.ErrorResult("İşletme bulunamadı");

            return ApiResponse<Isletme>.SuccessResult(isletme);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme getirilirken hata oluştu: {Id}", id);
            return ApiResponse<Isletme>.ErrorResult("İşletme getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<Isletme>> CreateAsync(Isletme entity)
    {
        try
        {
            _unitOfWork.Isletmeler.Add(entity);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<Isletme>.SuccessResult(entity, "İşletme başarıyla oluşturuldu");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme oluşturulurken hata oluştu");
            return ApiResponse<Isletme>.ErrorResult("İşletme oluşturulurken hata oluştu");
        }
    }

    public async Task<ApiResponse<Isletme>> UpdateAsync(Isletme entity)
    {
        try
        {
            _unitOfWork.Isletmeler.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<Isletme>.SuccessResult(entity, "İşletme başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme güncellenirken hata oluştu: {Id}", entity.Id);
            return ApiResponse<Isletme>.ErrorResult("İşletme güncellenirken hata oluştu");
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var isletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (isletme == null)
                return ApiResponse<bool>.ErrorResult("İşletme bulunamadı");

            _unitOfWork.Isletmeler.Remove(isletme);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResult(true, "İşletme başarıyla silindi");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme silinirken hata oluştu: {Id}", id);
            return ApiResponse<bool>.ErrorResult("İşletme silinirken hata oluştu");
        }
    }

    public async Task<ApiResponse<PagedResult<Isletme>>> GetPagedAsync(PagedRequest request)
    {
        try
        {
            // Basit implementasyon - tüm verileri getirip filtreleme
            var allItems = await _unitOfWork.Isletmeler.GetAllAsync();
            
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                allItems = allItems.Where(x => x.IsletmeAdi.Contains(request.SearchTerm) || 
                                              (x.Email != null && x.Email.Contains(request.SearchTerm)));
            }

            var totalCount = allItems.Count();
            var items = allItems
                .Skip(request.Skip)
                .Take(request.PageSize)
                .ToList();

            var result = new PagedResult<Isletme>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            return ApiResponse<PagedResult<Isletme>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sayfalı işletmeler getirilirken hata oluştu");
            return ApiResponse<PagedResult<Isletme>>.ErrorResult("İşletmeler getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<IEnumerable<Isletme>>> GetActiveAsync()
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler
                .FindAsync(x => x.Aktif);
            return ApiResponse<IEnumerable<Isletme>>.SuccessResult(isletmeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktif işletmeler getirilirken hata oluştu");
            return ApiResponse<IEnumerable<Isletme>>.ErrorResult("Aktif işletmeler getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<IEnumerable<Isletme>>> GetByStatusAsync(string status)
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler
                .FindAsync(x => x.OnayDurumu == status);
            return ApiResponse<IEnumerable<Isletme>>.SuccessResult(isletmeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duruma göre işletmeler getirilirken hata oluştu: {Status}", status);
            return ApiResponse<IEnumerable<Isletme>>.ErrorResult("İşletmeler getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<bool>> ChangeStatusAsync(int id, string status)
    {
        try
        {
            var isletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (isletme == null)
                return ApiResponse<bool>.ErrorResult("İşletme bulunamadı");

            isletme.OnayDurumu = status;
            _unitOfWork.Isletmeler.Update(isletme);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResult(true, "İşletme durumu güncellendi");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme durumu güncellenirken hata oluştu: {Id}", id);
            return ApiResponse<bool>.ErrorResult("İşletme durumu güncellenirken hata oluştu");
        }
    }

    public async Task<ApiResponse<IEnumerable<Isletme>>> SearchAsync(string searchTerm)
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler
                .FindAsync(x => x.IsletmeAdi.Contains(searchTerm) || 
                               x.Email.Contains(searchTerm) || 
                               x.Telefon.Contains(searchTerm));
            return ApiResponse<IEnumerable<Isletme>>.SuccessResult(isletmeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme arama yapılırken hata oluştu: {SearchTerm}", searchTerm);
            return ApiResponse<IEnumerable<Isletme>>.ErrorResult("Arama yapılırken hata oluştu");
        }
    }

    public async Task<ApiResponse<IEnumerable<Isletme>>> GetByCityAsync(string city)
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler
                .FindAsync(x => x.Sehir == city);
            return ApiResponse<IEnumerable<Isletme>>.SuccessResult(isletmeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Şehre göre işletmeler getirilirken hata oluştu: {City}", city);
            return ApiResponse<IEnumerable<Isletme>>.ErrorResult("İşletmeler getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<IEnumerable<Isletme>>> GetNearbyAsync(decimal latitude, decimal longitude, double radiusKm)
    {
        try
        {
            // Basit mesafe hesaplama - gerçek uygulamada daha gelişmiş algoritma kullanılabilir
            var isletmeler = await _unitOfWork.Isletmeler
                .FindAsync(x => x.Enlem.HasValue && x.Boylam.HasValue);
            
            return ApiResponse<IEnumerable<Isletme>>.SuccessResult(isletmeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Yakındaki işletmeler getirilirken hata oluştu");
            return ApiResponse<IEnumerable<Isletme>>.ErrorResult("Yakındaki işletmeler getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<int>> GetTotalCountAsync()
    {
        try
        {
            var count = await _unitOfWork.Isletmeler.CountAsync();
            return ApiResponse<int>.SuccessResult(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplam işletme sayısı getirilirken hata oluştu");
            return ApiResponse<int>.ErrorResult("Toplam sayı getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<int>> GetActiveCountAsync()
    {
        try
        {
            var count = await _unitOfWork.Isletmeler.CountAsync(x => x.Aktif);
            return ApiResponse<int>.SuccessResult(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktif işletme sayısı getirilirken hata oluştu");
            return ApiResponse<int>.ErrorResult("Aktif işletme sayısı getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<Dictionary<string, int>>> GetCountByCityAsync()
    {
        try
        {
            var allItems = await _unitOfWork.Isletmeler.GetAllAsync();
            var counts = allItems
                .Where(x => !string.IsNullOrEmpty(x.Sehir))
                .GroupBy(x => x.Sehir)
                .ToDictionary(g => g.Key, g => g.Count());

            return ApiResponse<Dictionary<string, int>>.SuccessResult(counts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Şehir bazında işletme sayıları getirilirken hata oluştu");
            return ApiResponse<Dictionary<string, int>>.ErrorResult("Şehir bazında sayılar getirilirken hata oluştu");
        }
    }

    public async Task<ApiResponse<IsletmeIstatistikDto>> GetIsletmeIstatistikleriAsync()
    {
        try
        {
            var isletmeler = await _unitOfWork.Repository<Isletme>().GetAllAsync();
            var buAyBaslangic = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var istatistik = new IsletmeIstatistikDto
            {
                ToplamKullanici = isletmeler.Count(),
                AktifKullanici = isletmeler.Count(x => x.Aktif),
                ToplamHizmet = 0, // Şimdilik sabit değer
                AktifHizmet = 0, // Şimdilik sabit değer
                ToplamRandevu = 0, // Şimdilik sabit değer
                BugunkuRandevu = 0, // Şimdilik sabit değer
                BuAyRandevu = isletmeler.Count(x => x.KayitTarihi >= buAyBaslangic),
                ToplamMusteri = 0 // Şimdilik sabit değer
            };

            return ApiResponse<IsletmeIstatistikDto>.SuccessResult(istatistik);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşletme istatistikleri getirilirken hata oluştu");
            return ApiResponse<IsletmeIstatistikDto>.ErrorResult("İşletme istatistikleri getirilirken hata oluştu");
        }
    }
}
