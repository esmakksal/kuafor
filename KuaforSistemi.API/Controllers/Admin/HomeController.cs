using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace KuaforSistemi.API.Controllers.Admin
{
    /// <summary>
    /// Admin paneli ana controller'ı
    /// </summary>
    [Area("Admin")]
    [Route("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Admin paneli ana sayfası
        /// </summary>
        /// <returns>Dashboard görünümü</returns>
        [HttpGet("")]
        [HttpGet("dashboard")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            return View();
        }

        /// <summary>
        /// Ürünler yönetimi sayfası
        /// </summary>
        /// <returns>Ürünler görünümü</returns>
        [HttpGet("products")]
        public IActionResult Products()
        {
            ViewData["Title"] = "Ürün Yönetimi";
            return View();
        }

        /// <summary>
        /// Kategoriler yönetimi sayfası
        /// </summary>
        /// <returns>Kategoriler görünümü</returns>
        [HttpGet("categories")]
        public IActionResult Categories()
        {
            ViewData["Title"] = "Kategori Yönetimi";
            return View();
        }

        /// <summary>
        /// Markalar yönetimi sayfası
        /// </summary>
        /// <returns>Markalar görünümü</returns>
        [HttpGet("brands")]
        public IActionResult Brands()
        {
            ViewData["Title"] = "Marka Yönetimi";
            return View();
        }

        /// <summary>
        /// Stok yönetimi sayfası
        /// </summary>
        /// <returns>Stok görünümü</returns>
        [HttpGet("stock")]
        public IActionResult Stock()
        {
            ViewData["Title"] = "Stok Yönetimi";
            return View();
        }

        /// <summary>
        /// Siparişler yönetimi sayfası
        /// </summary>
        /// <returns>Siparişler görünümü</returns>
        [HttpGet("orders")]
        public IActionResult Orders()
        {
            ViewData["Title"] = "Sipariş Yönetimi";
            return View();
        }

        /// <summary>
        /// Müşteriler yönetimi sayfası
        /// </summary>
        /// <returns>Müşteriler görünümü</returns>
        [HttpGet("customers")]
        public IActionResult Customers()
        {
            ViewData["Title"] = "Müşteri Yönetimi";
            return View();
        }

        /// <summary>
        /// Randevular yönetimi sayfası
        /// </summary>
        /// <returns>Randevular görünümü</returns>
        [HttpGet("appointments")]
        public IActionResult Appointments()
        {
            ViewData["Title"] = "Randevu Yönetimi";
            return View();
        }

        /// <summary>
        /// Hizmetler yönetimi sayfası
        /// </summary>
        /// <returns>Hizmetler görünümü</returns>
        [HttpGet("services")]
        public IActionResult Services()
        {
            ViewData["Title"] = "Hizmet Yönetimi";
            return View();
        }

        /// <summary>
        /// İşletmeler yönetimi sayfası
        /// </summary>
        /// <returns>İşletmeler görünümü</returns>
        [HttpGet("businesses")]
        public IActionResult Businesses()
        {
            ViewData["Title"] = "İşletme Yönetimi";
            return View();
        }

        /// <summary>
        /// Raporlar sayfası
        /// </summary>
        /// <returns>Raporlar görünümü</returns>
        [HttpGet("reports")]
        public IActionResult Reports()
        {
            ViewData["Title"] = "Raporlar";
            return View();
        }

        /// <summary>
        /// Ayarlar sayfası
        /// </summary>
        /// <returns>Ayarlar görünümü</returns>
        [HttpGet("settings")]
        public IActionResult Settings()
        {
            ViewData["Title"] = "Sistem Ayarları";
            return View();
        }

        /// <summary>
        /// Kullanıcılar yönetimi sayfası
        /// </summary>
        /// <returns>Kullanıcılar görünümü</returns>
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public IActionResult Users()
        {
            ViewData["Title"] = "Kullanıcı Yönetimi";
            return View();
        }

        /// <summary>
        /// Profil sayfası
        /// </summary>
        /// <returns>Profil görünümü</returns>
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            ViewData["Title"] = "Profil";
            return View();
        }

        /// <summary>
        /// Çıkış işlemi
        /// </summary>
        /// <returns>Login sayfasına yönlendirme</returns>
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // JWT token'ı temizle (client-side)
            return RedirectToAction("Login", "Auth");
        }
    }
}
