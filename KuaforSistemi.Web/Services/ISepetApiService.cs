using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services
{
    public interface ISepetApiService
    {
        Task<ApiResponse<List<SepetItemDto>>> GetSepetAsync();
        Task<ApiResponse<SepetItemDto>> AddToSepetAsync(SepetEkleDto sepetEkleDto);
        Task<ApiResponse<SepetItemDto>> UpdateSepetItemAsync(int sepetId, int miktar);
        Task<ApiResponse<bool>> RemoveFromSepetAsync(int sepetId);
        Task<ApiResponse<bool>> ClearSepetAsync();
        Task<ApiResponse<SepetOzetDto>> GetSepetOzetAsync();
    }
}
