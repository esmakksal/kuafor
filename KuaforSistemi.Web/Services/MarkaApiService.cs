using System.Text.Json;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public class MarkaApiService : IMarkaApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MarkaApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public MarkaApiService(IHttpClientFactory httpClientFactory, ILogger<MarkaApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("KuaforSistemiAPI");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ApiResponse<List<MarkaDto>>> GetMarkalarAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/markalar");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<List<MarkaDto>>>(content, _jsonOptions);
                return result ?? new ApiResponse<List<MarkaDto>> { Success = false, Message = "Veri alınamadı" };
            }
            
            return new ApiResponse<List<MarkaDto>> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Markalar getirilirken hata oluştu");
            return new ApiResponse<List<MarkaDto>> 
            { 
                Success = false, 
                Message = "Markalar yüklenirken bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<MarkaDto>> GetMarkaAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/markalar/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<MarkaDto>>(content, _jsonOptions);
                return result ?? new ApiResponse<MarkaDto> { Success = false, Message = "Veri alınamadı" };
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return new ApiResponse<MarkaDto> 
                { 
                    Success = false, 
                    Message = "Marka bulunamadı" 
                };
            }
            
            return new ApiResponse<MarkaDto> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Marka getirilirken hata oluştu. ID: {MarkaId}", id);
            return new ApiResponse<MarkaDto> 
            { 
                Success = false, 
                Message = "Marka yüklenirken bir hata oluştu" 
            };
        }
    }
}
