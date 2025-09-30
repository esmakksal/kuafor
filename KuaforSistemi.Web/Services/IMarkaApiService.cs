using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public interface IMarkaApiService
{
    Task<ApiResponse<List<MarkaDto>>> GetMarkalarAsync();
    Task<ApiResponse<MarkaDto>> GetMarkaAsync(int id);
}
