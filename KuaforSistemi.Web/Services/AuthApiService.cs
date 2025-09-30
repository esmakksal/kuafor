using System.Text.Json;
using System.Text;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public class AuthApiService : IAuthApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public AuthApiService(IHttpClientFactory httpClientFactory, ILogger<AuthApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("KuaforSistemiAPI");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto loginDto)
    {
        try
        {
            var json = JsonSerializer.Serialize(loginDto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("api/auth/login", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<LoginResponseDto>>(responseContent, _jsonOptions);
                return result ?? new ApiResponse<LoginResponseDto> { Success = false, Message = "Veri alınamadı" };
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return new ApiResponse<LoginResponseDto> 
                { 
                    Success = false, 
                    Message = "Geçersiz kullanıcı adı veya şifre" 
                };
            }
            
            return new ApiResponse<LoginResponseDto> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Giriş yapılırken hata oluştu");
            return new ApiResponse<LoginResponseDto> 
            { 
                Success = false, 
                Message = "Giriş yapılırken bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<bool>> LogoutAsync()
    {
        try
        {
            var response = await _httpClient.PostAsync("api/auth/logout", null);
            
            if (response.IsSuccessStatusCode)
            {
                return new ApiResponse<bool> 
                { 
                    Success = true, 
                    Data = true, 
                    Message = "Çıkış başarılı" 
                };
            }
            
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çıkış yapılırken hata oluştu");
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Çıkış yapılırken bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<UserDto>> GetCurrentUserAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/auth/me");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<UserDto>>(content, _jsonOptions);
                return result ?? new ApiResponse<UserDto> { Success = false, Message = "Veri alınamadı" };
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return new ApiResponse<UserDto> 
                { 
                    Success = false, 
                    Message = "Oturum süresi dolmuş" 
                };
            }
            
            return new ApiResponse<UserDto> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı bilgileri getirilirken hata oluştu");
            return new ApiResponse<UserDto> 
            { 
                Success = false, 
                Message = "Kullanıcı bilgileri yüklenirken bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<bool>> RegisterAsync(RegisterDto registerDto)
    {
        try
        {
            var response = await _httpClient.PostAsync("/api/auth/register", 
                new StringContent(JsonSerializer.Serialize(registerDto, _jsonOptions), 
                Encoding.UTF8, "application/json"));

            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return JsonSerializer.Deserialize<ApiResponse<bool>>(content, _jsonOptions) 
                    ?? new ApiResponse<bool> { Success = false, Message = "Kayıt işlemi başarısız" };
            }

            var errorResponse = JsonSerializer.Deserialize<ApiResponse<bool>>(content, _jsonOptions);
            return errorResponse ?? new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Kayıt işlemi başarısız" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Kayıt işlemi sırasında bir hata oluştu" 
            };
        }
    }

    public async Task<ApiResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
    {
        try
        {
            var json = JsonSerializer.Serialize(forgotPasswordDto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("api/auth/forgot-password", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<bool>>(responseContent, _jsonOptions);
                return result ?? new ApiResponse<bool> { Success = false, Message = "Şifre sıfırlama işlemi başarısız" };
            }
            
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = $"API hatası: {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Şifre sıfırlama işlemi sırasında hata oluştu");
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Şifre sıfırlama işlemi sırasında bir hata oluştu" 
            };
        }
    }
}
