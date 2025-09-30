using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Core.Interfaces
{
    public interface IUrunService
    {
        // Temel CRUD işlemleri
        Task<PagedResponse<UrunListDto>> GetPagedUrunlerAsync(
            int pageNumber, int pageSize, string? searchTerm = null, int? kategoriId = null, 
            int? markaId = null, decimal? minFiyat = null, decimal? maxFiyat = null, bool sadeceStoktakiler = false);
        Task<UrunDetayDto?> GetUrunByIdAsync(int id);
        Task<UrunDetayDto> CreateUrunAsync(UrunCreateDto createDto);
        Task<UrunDetayDto?> UpdateUrunAsync(int id, UrunUpdateDto updateDto);
        Task<bool> DeleteUrunAsync(int id);

        // Fiyat ve durum güncellemeleri
        Task<bool> UpdateUrunFiyatAsync(int id, decimal yeniFiyat);
        Task<bool> UpdateUrunDurumAsync(int id, bool aktif);

        // Özel listeler
        Task<List<UrunListDto>> GetPopulerUrunlerAsync(int limit = 10);
        Task<List<UrunListDto>> GetYeniUrunlerAsync(int limit = 10);
        Task<List<UrunListDto>> GetIndirimliUrunlerAsync(int limit = 10);

        // Kategori ve marka bazlı sorgular
        Task<PagedResponse<UrunListDto>> GetUrunlerByKategoriAsync(int kategoriId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResponse<UrunListDto>> GetUrunlerByMarkaAsync(int markaId, int pageNumber = 1, int pageSize = 10);

        // Benzer ürünler ve arama
        Task<List<UrunListDto>> GetBenzerUrunlerAsync(int urunId, int limit = 5);
        Task<PagedResponse<UrunListDto>> SearchUrunlerAsync(string searchTerm, int pageNumber = 1, int pageSize = 10);

        // Dosya yükleme
        Task<string?> UploadUrunResimAsync(int urunId, byte[] fileData, string fileName);

        // İstatistikler
        Task<UrunIstatistikDto?> GetUrunIstatistikleriAsync(int urunId);

        // Toplu işlemler
        Task<TopluIslemSonucDto> TopluUrunIslemAsync(TopluUrunIslemDto request);

        // Eski metodlar (geriye uyumluluk için)
        Task<IEnumerable<UrunListDto>> GetAllUrunlerAsync();
        Task<bool> ToggleUrunStatusAsync(int id);
        Task<UrunIstatistikDto> GetUrunIstatistikleriAsync();
        Task<bool> BulkUpdatePricesAsync(IEnumerable<int> urunIds, decimal percentage, bool isIncrease);
        Task<bool> BulkUpdateStatusAsync(IEnumerable<int> urunIds, bool aktif);
        Task<bool> BulkUpdateCategoryAsync(IEnumerable<int> urunIds, int kategoriId);
    }
}
