using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace KuaforSistemi.Core.Services
{
    /// <summary>
    /// Dashboard istatistikleri ve özet bilgileri service implementasyonu
    /// </summary>
    public class DashboardService : IDashboardService
    {
        private readonly IRandevuService _randevuService;
        private readonly IStokService _stokService;
        private readonly IUrunService _urunService;
        private readonly IHizmetService _hizmetService;
        // private readonly IMusteriService _musteriService;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            IRandevuService randevuService,
            IStokService stokService,
            IUrunService urunService,
            IHizmetService hizmetService,
            // IMusteriService musteriService,
            ILogger<DashboardService> logger)
        {
            _randevuService = randevuService;
            _stokService = stokService;
            _urunService = urunService;
            _hizmetService = hizmetService;
            // _musteriService = musteriService;
            _logger = logger;
        }

        /// <summary>
        /// Genel dashboard özet istatistiklerini getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <returns>Dashboard özet DTO'su</returns>
        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(int isletmeId)
        {
            try
            {
                var today = DateTime.Today;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);

                // Bugünkü randevu sayısı
                var todayAppointments = await _randevuService.GetGunlukRandevularForDashboardAsync(isletmeId, null, today);
                var todayAppointmentCount = todayAppointments?.Count() ?? 0;

                // Toplam müşteri sayısı (şimdilik sabit değer)
                var totalCustomerCount = 0; // await _musteriService.GetAllMusterilerAsync();

                // Bugünkü gelir (tamamlanan randevular)
                var todayRevenue = todayAppointments?
                    .Where(r => r.Durum == "Tamamlandi")
                    .Sum(r => r.ToplamTutar) ?? 0;

                // Aylık gelir
                var monthlyRevenue = await GetMonthlyRevenueForCurrentMonth(isletmeId);

                // Düşük stok ürün sayısı
                var lowStockAlerts = await _stokService.GetStokUyarilariAsync(isletmeId);
                var lowStockProductCount = lowStockAlerts?.Count() ?? 0;

                return new DashboardSummaryDto
                {
                    TodayAppointmentCount = todayAppointmentCount,
                    TotalCustomerCount = totalCustomerCount,
                    TodayRevenue = todayRevenue,
                    MonthlyRevenue = monthlyRevenue,
                    LowStockProductCount = lowStockProductCount,
                    PendingOrderCount = 0, // Sipariş sistemi için
                    ActiveEmployeeCount = 0, // Çalışan sistemi için
                    AverageRating = 4.5m // Değerlendirme sistemi için
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard özeti getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return new DashboardSummaryDto();
            }
        }

        /// <summary>
        /// Son randevuları getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek randevu sayısı</param>
        /// <returns>Randevu listesi</returns>
        public async Task<List<RandevuListDto>> GetRecentAppointmentsAsync(int isletmeId, int count = 5)
        {
            try
            {
                var endDate = DateTime.Now;
                var startDate = endDate.AddDays(-30); // Son 30 gün

                var randevular = await _randevuService.GetRandevularByDateRangeAsync(isletmeId, startDate, endDate);
                
                return randevular?
                    .OrderByDescending(r => r.RandevuTarihi)
                    .Take(count)
                    .ToList() ?? new List<RandevuListDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Son randevular getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return new List<RandevuListDto>();
            }
        }

        /// <summary>
        /// Yaklaşan randevuları getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek randevu sayısı</param>
        /// <returns>Randevu listesi</returns>
        public async Task<List<RandevuListDto>> GetUpcomingAppointmentsAsync(int isletmeId, int count = 5)
        {
            try
            {
                var startDate = DateTime.Now;
                var endDate = startDate.AddDays(30); // Gelecek 30 gün

                var randevular = await _randevuService.GetRandevularByDateRangeAsync(isletmeId, startDate, endDate);
                
                return randevular?
                    .Where(r => r.Durum == "Onaylandi" || r.Durum == "Beklemede")
                    .OrderBy(r => r.RandevuTarihi)
                    .Take(count)
                    .ToList() ?? new List<RandevuListDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yaklaşan randevular getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return new List<RandevuListDto>();
            }
        }

        /// <summary>
        /// Stok uyarılarını getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek uyarı sayısı</param>
        /// <returns>Stok uyarı listesi</returns>
        public async Task<List<StokUyariDto>> GetStockAlertsAsync(int isletmeId, int count = 5)
        {
            try
            {
                var alerts = await _stokService.GetStokUyarilariAsync(isletmeId);
                
                return alerts?
                    .OrderByDescending(a => a.UyariTarihi)
                    .Take(count)
                    .ToList() ?? new List<StokUyariDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok uyarıları getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return new List<StokUyariDto>();
            }
        }

        /// <summary>
        /// Aylık gelir istatistiklerini getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="year">Yıl</param>
        /// <returns>Aylık gelir istatistikleri</returns>
        public async Task<Dictionary<string, decimal>> GetMonthlyRevenueAsync(int isletmeId, int year)
        {
            try
            {
                var result = new Dictionary<string, decimal>();
                var months = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", 
                                   "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };

                for (int month = 1; month <= 12; month++)
                {
                    var startDate = new DateTime(year, month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);

                    var randevular = await _randevuService.GetRandevularByDateRangeAsync(isletmeId, startDate, endDate);
                    var monthlyRevenue = randevular?
                        .Where(r => r.Durum == "Tamamlandi")
                        .Sum(r => r.ToplamTutar) ?? 0;

                    result[months[month - 1]] = monthlyRevenue;
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Aylık gelir istatistikleri getirilirken hata oluştu. İşletme ID: {IsletmeId}, Yıl: {Year}", isletmeId, year);
                return new Dictionary<string, decimal>();
            }
        }

        /// <summary>
        /// En çok satan ürünleri getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek ürün sayısı</param>
        /// <returns>Ürün listesi</returns>
        public async Task<List<UrunListDto>> GetTopSellingProductsAsync(int isletmeId, int count = 5)
        {
            try
            {
                // Bu method için sipariş/satış verisi gerekli
                // Şimdilik popüler ürünleri döndürüyoruz
                var products = await _urunService.GetPopulerUrunlerAsync(count);
                return products ?? new List<UrunListDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "En çok satan ürünler getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return new List<UrunListDto>();
            }
        }

        /// <summary>
        /// En popüler hizmetleri getirir
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <param name="count">Getirilecek hizmet sayısı</param>
        /// <returns>Hizmet listesi</returns>
        public async Task<List<HizmetListDto>> GetTopServicesAsync(int isletmeId, int count = 5)
        {
            try
            {
                // Bu method için randevu/hizmet istatistikleri gerekli
                // Şimdilik tüm hizmetleri döndürüyoruz
                var services = await _hizmetService.GetAllHizmetlerAsync();
                return services?
                    .Take(count)
                    .ToList() ?? new List<HizmetListDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "En popüler hizmetler getirilirken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return new List<HizmetListDto>();
            }
        }

        /// <summary>
        /// Mevcut ay için aylık geliri hesaplar
        /// </summary>
        /// <param name="isletmeId">İşletme ID</param>
        /// <returns>Aylık gelir</returns>
        private async Task<decimal> GetMonthlyRevenueForCurrentMonth(int isletmeId)
        {
            try
            {
                var today = DateTime.Today;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                var randevular = await _randevuService.GetRandevularByDateRangeAsync(isletmeId, startOfMonth, endOfMonth);
                return randevular?
                    .Where(r => r.Durum == "Tamamlandi")
                    .Sum(r => r.ToplamTutar) ?? 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Aylık gelir hesaplanırken hata oluştu. İşletme ID: {IsletmeId}", isletmeId);
                return 0;
            }
        }
    }
}
