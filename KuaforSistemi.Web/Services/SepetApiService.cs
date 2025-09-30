using KuaforSistemi.Core.DTOs;
using System.Net.Http.Json;

namespace KuaforSistemi.Web.Services
{
    public class SepetApiService : BaseApiService, ISepetApiService
    {
        public SepetApiService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "KuaforSistemiAPI") { }

        public async Task<ApiResponse<List<SepetItemDto>>> GetSepetAsync()
        {
            return await GetAsync<List<SepetItemDto>>("sepet");
        }

        public async Task<ApiResponse<SepetItemDto>> AddToSepetAsync(SepetEkleDto sepetEkleDto)
        {
            return await PostAsync<SepetItemDto>("sepet", sepetEkleDto);
        }

        public async Task<ApiResponse<SepetItemDto>> UpdateSepetItemAsync(int sepetId, int miktar)
        {
            return await PutAsync<SepetItemDto>($"sepet/{sepetId}", new { Miktar = miktar });
        }

        public async Task<ApiResponse<bool>> RemoveFromSepetAsync(int sepetId)
        {
            return await DeleteAsync<bool>($"sepet/{sepetId}");
        }

        public async Task<ApiResponse<bool>> ClearSepetAsync()
        {
            return await DeleteAsync<bool>("sepet/clear");
        }

        public async Task<ApiResponse<SepetOzetDto>> GetSepetOzetAsync()
        {
            return await GetAsync<SepetOzetDto>("sepet/ozet");
        }
    }
}
