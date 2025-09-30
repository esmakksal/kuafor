using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;

namespace KuaforSistemi.Core.Interfaces;

/// <summary>
/// İşletme servisi interface
/// </summary>
public interface IIsletmeService
{
    // Temel CRUD işlemleri
    Task<ApiResponse<IEnumerable<Isletme>>> GetAllAsync();
    Task<ApiResponse<Isletme>> GetByIdAsync(int id);
    Task<ApiResponse<Isletme>> CreateAsync(Isletme isletme);
    Task<ApiResponse<Isletme>> UpdateAsync(Isletme isletme);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    
    // Özel işlemler
    Task<ApiResponse<PagedResult<Isletme>>> GetPagedAsync(PagedRequest request);
    Task<ApiResponse<IEnumerable<Isletme>>> GetActiveAsync();
    Task<ApiResponse<IEnumerable<Isletme>>> GetByStatusAsync(string status);
    Task<ApiResponse<bool>> ChangeStatusAsync(int id, string status);
    Task<ApiResponse<IEnumerable<Isletme>>> SearchAsync(string searchTerm);
    
    // Coğrafi işlemler
    Task<ApiResponse<IEnumerable<Isletme>>> GetByCityAsync(string city);
    Task<ApiResponse<IEnumerable<Isletme>>> GetNearbyAsync(decimal latitude, decimal longitude, double radiusKm);
    
    // İstatistikler
    Task<ApiResponse<int>> GetTotalCountAsync();
    Task<ApiResponse<int>> GetActiveCountAsync();
    Task<ApiResponse<Dictionary<string, int>>> GetCountByCityAsync();
    Task<ApiResponse<IsletmeIstatistikDto>> GetIsletmeIstatistikleriAsync();
}
