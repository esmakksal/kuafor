using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.API.Controllers
{
    /// <summary>
    /// Dashboard istatistik API controller'ı
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly IUrunService _urunService;
        private readonly IStokService _stokService;
        private readonly IRandevuService _randevuService;
        private readonly IIsletmeService _isletmeService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            IUrunService urunService,
            IStokService stokService,
            IRandevuService randevuService,
            IIsletmeService isletmeService,
            ILogger<DashboardController> logger)
        {
            _urunService = urunService;
            _stokService = stokService;
            _randevuService = randevuService;
            _isletmeService = isletmeService;
            _logger = logger;
        }

        /// <summary>
        /// Ana dashboard istatistiklerini getir
        /// </summary>
        /// <returns>Dashboard istatistikleri</returns>
        [HttpGet("stats")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                
                // Paralel olarak tüm istatistikleri al
                var urunTask = _urunService.GetUrunIstatistikleriAsync();
                var stokTask = _stokService.GetStokIstatistikleriAsync(isletmeId ?? 0);
                var randevuTask = _randevuService.GetRandevuIstatistikleriAsync(isletmeId ?? 0);
                var isletmeTask = _isletmeService.GetIsletmeIstatistikleriAsync();

                await Task.WhenAll(urunTask, stokTask, randevuTask, isletmeTask);

                var dashboardStats = new DashboardStatsDto
                {
                    UrunIstatistikleri = await urunTask,
                    StokIstatistikleri = await stokTask,
                    RandevuIstatistikleri = (await randevuTask).Data,
                    IsletmeIstatistikleri = (await isletmeTask).Data
                };

                return Success(dashboardStats, "Dashboard istatistikleri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard istatistikleri getirilirken hata oluştu");
                return ServerError<DashboardStatsDto>("Dashboard istatistikleri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Ürün istatistiklerini getir
        /// </summary>
        /// <returns>Ürün istatistikleri</returns>
        [HttpGet("urun-stats")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetUrunStats()
        {
            try
            {
                var stats = await _urunService.GetUrunIstatistikleriAsync();
                return Success(stats, "Ürün istatistikleri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün istatistikleri getirilirken hata oluştu");
                return ServerError<UrunIstatistikDto>("Ürün istatistikleri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Stok istatistiklerini getir
        /// </summary>
        /// <returns>Stok istatistikleri</returns>
        [HttpGet("stok-stats")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetStokStats()
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                var stats = await _stokService.GetStokIstatistikleriAsync(isletmeId ?? 0);
                return Success(stats, "Stok istatistikleri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok istatistikleri getirilirken hata oluştu");
                return ServerError<StokIstatistikDto>("Stok istatistikleri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Randevu istatistiklerini getir
        /// </summary>
        /// <returns>Randevu istatistikleri</returns>
        [HttpGet("randevu-stats")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetRandevuStats()
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                var stats = await _randevuService.GetRandevuIstatistikleriAsync(isletmeId ?? 0);
                return Success(stats, "Randevu istatistikleri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu istatistikleri getirilirken hata oluştu");
                return ServerError<RandevuIstatistikDto>("Randevu istatistikleri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// İşletme istatistiklerini getir
        /// </summary>
        /// <returns>İşletme istatistikleri</returns>
        [HttpGet("isletme-stats")]
        [Authorize(Roles = "SistemAdmin")]
        public async Task<IActionResult> GetIsletmeStats()
        {
            try
            {
                var stats = await _isletmeService.GetIsletmeIstatistikleriAsync();
                return Success(stats, "İşletme istatistikleri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İşletme istatistikleri getirilirken hata oluştu");
                return ServerError<IsletmeIstatistikDto>("İşletme istatistikleri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Son aktiviteleri getir
        /// </summary>
        /// <param name="limit">Getirilen aktivite sayısı</param>
        /// <returns>Son aktiviteler</returns>
        [HttpGet("recent-activities")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetRecentActivities([FromQuery] int limit = 10)
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                
                // Son randevuları al
                var recentRandevular = await _randevuService.GetSonRandevularAsync(isletmeId ?? 0, limit);
                
                var activities = new List<ActivityDto>();
                
                foreach (var randevu in recentRandevular)
                {
                    activities.Add(new ActivityDto
                    {
                        Id = randevu.Id,
                        Type = "Randevu",
                        Title = $"{randevu.MusteriAdi} - {randevu.HizmetAdi}",
                        Description = $"Randevu tarihi: {randevu.RandevuTarihi:dd.MM.yyyy HH:mm}",
                        Date = randevu.KayitTarihi,
                        Status = randevu.Durum.ToString()
                    });
                }

                return Success(activities.Take(limit).ToList(), "Son aktiviteler getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Son aktiviteler getirilirken hata oluştu");
                return ServerError<List<ActivityDto>>("Son aktiviteler getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Kritik stok uyarılarını getir
        /// </summary>
        /// <returns>Kritik stok uyarıları</returns>
        [HttpGet("critical-stock-alerts")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetCriticalStockAlerts()
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                var alerts = await _stokService.GetKritikStokUyarilariAsync(isletmeId ?? 0);
                return Success(alerts, "Kritik stok uyarıları getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kritik stok uyarıları getirilirken hata oluştu");
                return ServerError<List<StokUyariDto>>("Kritik stok uyarıları getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Bugünkü randevuları getir
        /// </summary>
        /// <returns>Bugünkü randevular</returns>
        [HttpGet("todays-appointments")]
        [Authorize(Roles = "Admin,Manager,Kuafor")]
        public async Task<IActionResult> GetTodaysAppointments()
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                var today = DateTime.Today;
                var appointments = await _randevuService.GetGunlukRandevularAsync(isletmeId ?? 0, null, today);
                return Success(appointments, "Bugünkü randevular getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bugünkü randevular getirilirken hata oluştu");
                return ServerError<List<RandevuListDto>>("Bugünkü randevular getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Haftalık gelir grafiği verilerini getir
        /// </summary>
        /// <returns>Haftalık gelir verileri</returns>
        [HttpGet("weekly-revenue")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetWeeklyRevenue()
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                var startDate = DateTime.Today.AddDays(-7);
                var endDate = DateTime.Today;
                
                var revenueData = await _randevuService.GetGelirIstatistikleriAsync(isletmeId ?? 0, startDate, endDate);
                return Success(revenueData, "Haftalık gelir verileri getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Haftalık gelir verileri getirilirken hata oluştu");
                return ServerError<List<GelirIstatistikDto>>("Haftalık gelir verileri getirme işlemi sırasında bir hata oluştu");
            }
        }

        /// <summary>
        /// Popüler hizmetleri getir
        /// </summary>
        /// <param name="limit">Getirilen hizmet sayısı</param>
        /// <returns>Popüler hizmetler</returns>
        [HttpGet("popular-services")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetPopularServices([FromQuery] int limit = 5)
        {
            try
            {
                var isletmeId = GetCurrentUserIsletmeId();
                var popularServices = await _randevuService.GetPopulerHizmetlerAsync(isletmeId ?? 0, limit);
                return Success(popularServices, "Popüler hizmetler getirildi");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Popüler hizmetler getirilirken hata oluştu");
                return ServerError<List<PopulerHizmetDto>>("Popüler hizmetler getirme işlemi sırasında bir hata oluştu");
            }
        }
    }

    /// <summary>
    /// Dashboard istatistikleri DTO'su
    /// </summary>
    public class DashboardStatsDto
    {
        public UrunIstatistikDto UrunIstatistikleri { get; set; } = new();
        public StokIstatistikDto StokIstatistikleri { get; set; } = new();
        public RandevuIstatistikDto RandevuIstatistikleri { get; set; } = new();
        public IsletmeIstatistikDto IsletmeIstatistikleri { get; set; } = new();
    }

    /// <summary>
    /// Aktivite DTO'su
    /// </summary>
    public class ActivityDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Gelir istatistik DTO'su
    /// </summary>
    public class GelirIstatistikDto
    {
        public DateTime Tarih { get; set; }
        public decimal Gelir { get; set; }
        public int RandevuSayisi { get; set; }
    }

    /// <summary>
    /// Popüler hizmet DTO'su
    /// </summary>
    public class PopulerHizmetDto
    {
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public int KullanimSayisi { get; set; }
        public decimal ToplamGelir { get; set; }
    }
}
