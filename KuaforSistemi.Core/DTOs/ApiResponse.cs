using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// API Response wrapper sınıfı
/// </summary>
/// <typeparam name="T">Response data tipi</typeparam>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public int? TotalCount { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public int? TotalPages { get; set; }

    public static ApiResponse<T> SuccessResult(T data, string message = "İşlem başarılı")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> SuccessResult(T data, int totalCount, int pageNumber, int pageSize, string message = "İşlem başarılı")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    public static ApiResponse<T> ErrorResult(string message, List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<string>()
        };
    }

    public static ApiResponse<T> ValidationErrorResult(List<string> errors)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = "Doğrulama hatası",
            Errors = errors
        };
    }
}

/// <summary>
/// Sayfalama için request DTO'su
/// </summary>
public class PagedRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
    public Dictionary<string, object> Filters { get; set; } = new();

    public int Skip => (PageNumber - 1) * PageSize;
}

/// <summary>
/// Sayfalama için response DTO'su
/// </summary>
/// <typeparam name="T">Data tipi</typeparam>
public class PagedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PagedResponse(List<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
    }
}

/// <summary>
/// Sayfalama sonucu için DTO
/// </summary>
/// <typeparam name="T">Veri tipi</typeparam>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

/// <summary>
/// Dropdown için basit DTO
/// </summary>
public class DropdownDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Value { get; set; }
    public bool Selected { get; set; } = false;
    public bool Disabled { get; set; } = false;
}

/// <summary>
/// Arama sonuçları için DTO
/// </summary>
/// <typeparam name="T">Sonuç tipi</typeparam>
public class SearchResult<T>
{
    public List<T> Results { get; set; } = new();
    public int TotalCount { get; set; }
    public string SearchTerm { get; set; } = string.Empty;
    public TimeSpan SearchDuration { get; set; }
    public Dictionary<string, int> Facets { get; set; } = new();
}

/// <summary>
/// Bulk işlemler için DTO
/// </summary>
public class BulkOperationDto
{
    public List<int> Ids { get; set; } = new();
    public string Operation { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
}

/// <summary>
/// Bulk işlem sonuçları için DTO
/// </summary>
public class BulkOperationResult
{
    public int TotalCount { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<int> FailedIds { get; set; } = new();
}
