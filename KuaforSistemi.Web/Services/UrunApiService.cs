using System.Text.Json;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public class UrunApiService : IUrunApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UrunApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public UrunApiService(IHttpClientFactory httpClientFactory, ILogger<UrunApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("KuaforSistemiAPI");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ApiResponse<PagedResult<UrunListDto>>> GetUrunlerAsync(UrunSearchDto searchDto)
    {
        try
        {
            var queryParams = new List<string>();
            
            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
                queryParams.Add($"searchTerm={Uri.EscapeDataString(searchDto.SearchTerm)}");
            
            if (searchDto.KategoriId.HasValue)
                queryParams.Add($"kategoriId={searchDto.KategoriId}");
            
            if (searchDto.MarkaId.HasValue)
                queryParams.Add($"markaId={searchDto.MarkaId}");
            
            if (searchDto.MinFiyat.HasValue)
                queryParams.Add($"minFiyat={searchDto.MinFiyat}");
            
            if (searchDto.MaxFiyat.HasValue)
                queryParams.Add($"maxFiyat={searchDto.MaxFiyat}");
            
            if (searchDto.PopulerMi.HasValue)
                queryParams.Add($"populerMi={searchDto.PopulerMi}");
            
            if (searchDto.YeniMi.HasValue)
                queryParams.Add($"yeniMi={searchDto.YeniMi}");
            
            if (searchDto.IndirimliMi.HasValue)
                queryParams.Add($"indirimliMi={searchDto.IndirimliMi}");
            
            queryParams.Add($"page={searchDto.PageNumber}");
            queryParams.Add($"pageSize={searchDto.PageSize}");
            
            var queryString = string.Join("&", queryParams);
            var response = await _httpClient.GetAsync($"api/urunler?{queryString}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<PagedResult<UrunListDto>>>(content, _jsonOptions);
                return result ?? new ApiResponse<PagedResult<UrunListDto>> { Success = false, Message = "Veri alınamadı" };
            }
            
            return new ApiResponse<PagedResult<UrunListDto>> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ürünler getirilirken hata oluştu");
            return new ApiResponse<PagedResult<UrunListDto>> 
            { 
                Success = false, 
                Message = "Ürünler yüklenirken bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<UrunDetayDto>> GetUrunDetayAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/urunler/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<UrunDetayDto>>(content, _jsonOptions);
                return result ?? new ApiResponse<UrunDetayDto> { Success = false, Message = "Veri alınamadı" };
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return new ApiResponse<UrunDetayDto> 
                { 
                    Success = false, 
                    Message = "Ürün bulunamadı" 
                };
            }
            
            return new ApiResponse<UrunDetayDto> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ürün detayı getirilirken hata oluştu. ID: {UrunId}", id);
            return new ApiResponse<UrunDetayDto> 
            { 
                Success = false, 
                Message = "Ürün detayı yüklenirken bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<List<UrunListDto>>> GetBenzerUrunlerAsync(int urunId, int kategoriId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/urunler/benzer?urunId={urunId}&kategoriId={kategoriId}&limit=4");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<List<UrunListDto>>>(content, _jsonOptions);
                return result ?? new ApiResponse<List<UrunListDto>> { Success = false, Message = "Veri alınamadı" };
            }
            
            return new ApiResponse<List<UrunListDto>> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Benzer ürünler getirilirken hata oluştu. UrunId: {UrunId}, KategoriId: {KategoriId}", urunId, kategoriId);
            return new ApiResponse<List<UrunListDto>> 
            { 
                Success = false, 
                Message = "Benzer ürünler yüklenirken bir hata oluştu" 
            };
        }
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
}
