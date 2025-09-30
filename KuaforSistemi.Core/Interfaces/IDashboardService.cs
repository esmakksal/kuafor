using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Core.Interfaces
{
    /// <summary>
    /// Dashboard istatistikleri ve özet bilgileri için service interface'i
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Genel dashboard özet istatistiklerini getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <returns>Dashboard özet DTO'su</returns>
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(int isletmeId);

        /// <summary>
        /// Son randevuları getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek randevu sayısı</param>
        /// <returns>Randevu listesi</returns>
        Task<List<RandevuListDto>> GetRecentAppointmentsAsync(int isletmeId, int count = 5);

        /// <summary>
        /// Yaklaşan randevuları getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek randevu sayısı</param>
        /// <returns>Randevu listesi</returns>
        Task<List<RandevuListDto>> GetUpcomingAppointmentsAsync(int isletmeId, int count = 5);

        /// <summary>
        /// Stok uyarılarını getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek uyarı sayısı</param>
        /// <returns>Stok uyarı listesi</returns>
        Task<List<StokUyariDto>> GetStockAlertsAsync(int isletmeId, int count = 5);

        /// <summary>
        /// Aylık gelir istatistiklerini getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="year">Yıl</param>
        /// <returns>Aylık gelir istatistikleri</returns>
        Task<Dictionary<string, decimal>> GetMonthlyRevenueAsync(int isletmeId, int year);

        /// <summary>
        /// En çok satan ürünleri getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek ürün sayısı</param>
        /// <returns>Ürün listesi</returns>
        Task<List<UrunListDto>> GetTopSellingProductsAsync(int isletmeId, int count = 5);

        /// <summary>
        /// En popüler hizmetleri getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek hizmet sayısı</param>
        /// <returns>Hizmet listesi</returns>
        Task<List<HizmetListDto>> GetTopServicesAsync(int isletmeId, int count = 5);
    }
}
