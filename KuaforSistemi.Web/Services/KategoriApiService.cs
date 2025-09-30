using System.Text.Json;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public class KategoriApiService : IKategoriApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<KategoriApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public KategoriApiService(IHttpClientFactory httpClientFactory, ILogger<KategoriApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("KuaforSistemiAPI");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ApiResponse<List<KategoriDto>>> GetKategorilerAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/kategoriler");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<List<KategoriDto>>>(content, _jsonOptions);
                return result ?? new ApiResponse<List<KategoriDto>> { Success = false, Message = "Veri alınamadı" };
            }
            
            return new ApiResponse<List<KategoriDto>> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kategoriler getirilirken hata oluştu");
            return new ApiResponse<List<KategoriDto>> 
            { 
                Success = false, 
                Message = "Kategoriler yüklenirken bir hata oluştu" 
            };
        }
    }
    

           public async Task<ApiResponse<List<KategoriDto>>> GetPopulerKategorilerAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/popular");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<List<KategoriDto>>>(content, _jsonOptions);
                return result ?? new ApiResponse<List<KategoriDto>> { Success = false, Message = "Veri alınamadı" };
            }

            return new ApiResponse<List<KategoriDto>>
            {
                Success = false,
                Message = $"API hatası: {response.StatusCode}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kategoriler getirilirken hata oluştu");
            return new ApiResponse<List<KategoriDto>>
            {
                Success = false,
                Message = "Kategoriler yüklenirken bir hata oluştu"
            };
        }
    }
    public async Task<ApiResponse<KategoriDto>> GetKategoriAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/kategoriler/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<KategoriDto>>(content, _jsonOptions);
                return result ?? new ApiResponse<KategoriDto> { Success = false, Message = "Veri alınamadı" };
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return new ApiResponse<KategoriDto> 
                { 
                    Success = false, 
                    Message = "Kategori bulunamadı" 
                };
            }
            
            return new ApiResponse<KategoriDto> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kategori getirilirken hata oluştu. ID: {KategoriId}", id);
            return new ApiResponse<KategoriDto> 
            { 
                Success = false, 
                Message = "Kategori yüklenirken bir hata oluştu" 
            };
        }
    }
}
