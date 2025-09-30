using System.Text.Json;
using System.Text;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Services;

public abstract class BaseApiService
{
    protected readonly HttpClient _httpClient;
    protected readonly JsonSerializerOptions _jsonOptions;

    protected BaseApiService(IHttpClientFactory httpClientFactory, string clientName)
    {
        _httpClient = httpClientFactory.CreateClient(clientName);
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    protected async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
    {
        try
        {
            var response = await _httpClient.GetAsync(endpoint);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(content, _jsonOptions);
                return result ?? ApiResponse<T>.ErrorResult("Deserialization failed");
            }

            var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content, _jsonOptions);
            return errorResponse ?? ApiResponse<T>.ErrorResult($"HTTP {response.StatusCode}: {response.ReasonPhrase}");
        }
        catch (Exception ex)
        {
            return ApiResponse<T>.ErrorResult($"Request failed: {ex.Message}");
        }
    }

    protected async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, _jsonOptions);
                return result ?? ApiResponse<T>.ErrorResult("Deserialization failed");
            }

            var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, _jsonOptions);
            return errorResponse ?? ApiResponse<T>.ErrorResult($"HTTP {response.StatusCode}: {response.ReasonPhrase}");
        }
        catch (Exception ex)
        {
            return ApiResponse<T>.ErrorResult($"Request failed: {ex.Message}");
        }
    }

    protected async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(endpoint, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, _jsonOptions);
                return result ?? ApiResponse<T>.ErrorResult("Deserialization failed");
            }

            var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, _jsonOptions);
            return errorResponse ?? ApiResponse<T>.ErrorResult($"HTTP {response.StatusCode}: {response.ReasonPhrase}");
        }
        catch (Exception ex)
        {
            return ApiResponse<T>.ErrorResult($"Request failed: {ex.Message}");
        }
    }

    protected async Task<ApiResponse<T>> DeleteAsync<T>(string endpoint)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(endpoint);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(content, _jsonOptions);
                return result ?? ApiResponse<T>.ErrorResult("Deserialization failed");
            }

            var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content, _jsonOptions);
            return errorResponse ?? ApiResponse<T>.ErrorResult($"HTTP {response.StatusCode}: {response.ReasonPhrase}");
        }
        catch (Exception ex)
        {
            return ApiResponse<T>.ErrorResult($"Request failed: {ex.Message}");
        }
    }
}
