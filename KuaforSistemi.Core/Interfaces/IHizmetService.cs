using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;

namespace KuaforSistemi.Core.Interfaces
{
    public interface IHizmetService
    {
        Task<ApiResponse<List<HizmetListDto>>> GetAllAsync();
        Task<ApiResponse<List<HizmetListDto>>> GetByIsletmeIdAsync(int isletmeId);
        Task<ApiResponse<HizmetDetayDto>> GetByIdAsync(int id);
        Task<ApiResponse<HizmetDetayDto>> CreateAsync(HizmetCreateDto dto);
        Task<ApiResponse<HizmetDetayDto>> UpdateAsync(int id, HizmetUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<bool>> SetActiveStatusAsync(int id, bool isActive);
        Task<ApiResponse<List<HizmetListDto>>> SearchAsync(string searchTerm);
        Task<ApiResponse<List<HizmetListDto>>> GetByKategoriAsync(int kategoriId);
        Task<ApiResponse<List<HizmetListDto>>> GetPopularServicesAsync(int count = 10);
        Task<ApiResponse<Dictionary<string, decimal>>> GetPriceRangeAsync();
        Task<ApiResponse<List<HizmetDegerlendirmeDto>>> GetReviewsAsync(int hizmetId);
        Task<ApiResponse<HizmetDegerlendirmeDto>> AddReviewAsync(HizmetDegerlendirmeCreateDto dto);

        // Dashboard için ek method
        Task<List<HizmetListDto>?> GetAllHizmetlerAsync();
    }
}
