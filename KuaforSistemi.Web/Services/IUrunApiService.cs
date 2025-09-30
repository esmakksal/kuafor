using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public interface IUrunApiService
{
    Task<ApiResponse<PagedResult<UrunListDto>>> GetUrunlerAsync(UrunSearchDto searchDto);
    Task<ApiResponse<UrunDetayDto>> GetUrunDetayAsync(int id);
    Task<ApiResponse<List<UrunListDto>>> GetBenzerUrunlerAsync(int urunId, int kategoriId);
    Task<ApiResponse<List<KategoriDto>>> GetKategorilerAsync();
    Task<ApiResponse<List<MarkaDto>>> GetMarkalarAsync();
}
