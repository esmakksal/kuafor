using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public interface IKategoriApiService
{
    Task<ApiResponse<List<KategoriDto>>> GetKategorilerAsync();
    Task<ApiResponse<List<KategoriDto>>> GetPopulerKategorilerAsync();
    Task<ApiResponse<KategoriDto>> GetKategoriAsync(int id);
}
