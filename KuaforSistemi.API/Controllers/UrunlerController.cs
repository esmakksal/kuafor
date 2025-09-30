using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KuaforSistemi.Core.Interfaces;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using AutoMapper;

namespace KuaforSistemi.API.Controllers
{
    /// <summary>
    /// Ürün yönetimi API controller'ı
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UrunlerController : BaseApiController
    {
        private readonly IUrunService _urunService;
        private readonly IMapper _mapper;
        private readonly ILogger<UrunlerController> _logger;

        public UrunlerController(
            IUrunService urunService,
            IMapper mapper,
            ILogger<UrunlerController> logger)
        {
            _urunService = urunService;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Tüm ürünleri getirir (sayfalama ile)
        /// </summary>
        /// <param name="pageNumber">Sayfa numarası</param>
        /// <param name="pageSize">Sayfa boyutu</param>
        /// <param name="searchTerm">Arama terimi</param>
        /// <param name="kategoriId">Kategori ID</param>
        /// <param name="markaId">Marka ID</param>
        /// <param name="minFiyat">Minimum fiyat</param>
        /// <param name="maxFiyat">Maksimum fiyat</param>
        /// <param name="sadeceStoktakiler">Sadece stokta olanlar</param>
        /// <returns>Sayfalanmış ürün listesi</returns>
        [HttpGet]
        public async Task<ActionResult<PagedResponse<UrunListDto>>> GetUrunler(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? kategoriId = null,
            [FromQuery] int? markaId = null,
            [FromQuery] decimal? minFiyat = null,
            [FromQuery] decimal? maxFiyat = null,
            [FromQuery] bool sadeceStoktakiler = false)
        {
            try
            {
                var result = await _urunService.GetPagedUrunlerAsync(
                    pageNumber, pageSize, searchTerm, kategoriId, markaId, 
                    minFiyat, maxFiyat, sadeceStoktakiler);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürünler getirilirken hata oluştu");
                return StatusCode(500, Error<UrunDetayDto>("Ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Belirtilen ID'ye sahip ürünü getirir
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <returns>Ürün detayları</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UrunDetayDto>>> GetUrun(int id)
        {
            try
            {
                var urun = await _urunService.GetUrunByIdAsync(id);
                if (urun == null)
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                return Ok(Success(urun, "Ürün başarıyla getirildi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün getirilirken hata oluştu. ID: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Yeni ürün oluşturur
        /// </summary>
        /// <param name="createDto">Ürün oluşturma DTO'su</param>
        /// <returns>Oluşturulan ürün</returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> CreateUrun([FromBody] UrunCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<UrunDetayDto>(GetModelStateErrors());
                }

                var urun = await _urunService.CreateUrunAsync(createDto);
                return CreatedAtAction(nameof(GetUrun), new { id = urun.Id }, 
                    Success(urun, "Ürün başarıyla oluşturuldu"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(Error<UrunDetayDto>(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün oluşturulurken hata oluştu");
                return StatusCode(500, Error<UrunDetayDto>("Ürün oluşturulurken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürünü günceller
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <param name="updateDto">Ürün güncelleme DTO'su</param>
        /// <returns>Güncellenmiş ürün</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateUrun(int id, [FromBody] UrunUpdateDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<UrunDetayDto>(GetModelStateErrors());
                }

                var urun = await _urunService.UpdateUrunAsync(id, updateDto);
                if (urun == null)
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                return Ok(Success(urun, "Ürün başarıyla güncellendi"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(Error<UrunDetayDto>(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün güncellenirken hata oluştu. ID: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün güncellenirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürünü siler
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <returns>Silme sonucu</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteUrun(int id)
        {
            try
            {
                var result = await _urunService.DeleteUrunAsync(id);
                if (!result)
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                return Ok(Success(true, "Ürün başarıyla silindi"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(Error<UrunDetayDto>(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün silinirken hata oluştu. ID: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün silinirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürün fiyatını günceller
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <param name="yeniFiyat">Yeni fiyat</param>
        /// <returns>Güncelleme sonucu</returns>
        [HttpPatch("{id}/fiyat")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateUrunFiyat(int id, [FromBody] decimal yeniFiyat)
        {
            try
            {
                if (yeniFiyat <= 0)
                {
                    return BadRequest(Error<UrunDetayDto>("Fiyat sıfırdan büyük olmalıdır"));
                }

                var result = await _urunService.UpdateUrunFiyatAsync(id, yeniFiyat);
                if (!result)
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                return Ok(Success(true, "Ürün fiyatı başarıyla güncellendi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün fiyatı güncellenirken hata oluştu. ID: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün fiyatı güncellenirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürün durumunu günceller (aktif/pasif)
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <param name="aktif">Aktif durumu</param>
        /// <returns>Güncelleme sonucu</returns>
        [HttpPatch("{id}/durum")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateUrunDurum(int id, [FromBody] bool aktif)
        {
            try
            {
                var result = await _urunService.UpdateUrunDurumAsync(id, aktif);
                if (!result)
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                var mesaj = aktif ? "Ürün aktif hale getirildi" : "Ürün pasif hale getirildi";
                return Ok(Success(true, mesaj));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün durumu güncellenirken hata oluştu. ID: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün durumu güncellenirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Popüler ürünleri getirir
        /// </summary>
        /// <param name="limit">Getirilen ürün sayısı</param>
        /// <returns>Popüler ürün listesi</returns>
        [HttpGet("populer")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<UrunListDto>>>> GetPopulerUrunler([FromQuery] int limit = 10)
        {
            try
            {
                var urunler = await _urunService.GetPopulerUrunlerAsync(limit);
                return Ok(Success(urunler, "Popüler ürünler başarıyla getirildi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Popüler ürünler getirilirken hata oluştu");
                return StatusCode(500, Error<UrunDetayDto>("Popüler ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Yeni ürünleri getirir
        /// </summary>
        /// <param name="limit">Getirilen ürün sayısı</param>
        /// <returns>Yeni ürün listesi</returns>
        [HttpGet("yeni")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<UrunListDto>>>> GetYeniUrunler([FromQuery] int limit = 10)
        {
            try
            {
                var urunler = await _urunService.GetYeniUrunlerAsync(limit);
                return Ok(Success(urunler, "Yeni ürünler başarıyla getirildi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yeni ürünler getirilirken hata oluştu");
                return StatusCode(500, Error<UrunDetayDto>("Yeni ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// İndirimli ürünleri getirir
        /// </summary>
        /// <param name="limit">Getirilen ürün sayısı</param>
        /// <returns>İndirimli ürün listesi</returns>
        [HttpGet("indirimli")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<UrunListDto>>>> GetIndirimlUrunler([FromQuery] int limit = 10)
        {
            try
            {
                var urunler = await _urunService.GetIndirimliUrunlerAsync(limit);
                return Ok(Success(urunler, "İndirimli ürünler başarıyla getirildi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İndirimli ürünler getirilirken hata oluştu");
                return StatusCode(500, Error<UrunDetayDto>("İndirimli ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Kategoriye göre ürünleri getirir
        /// </summary>
        /// <param name="kategoriId">Kategori ID</param>
        /// <param name="pageNumber">Sayfa numarası</param>
        /// <param name="pageSize">Sayfa boyutu</param>
        /// <returns>Kategoriye ait ürün listesi</returns>
        [HttpGet("kategori/{kategoriId}")]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResponse<UrunListDto>>> GetUrunlerByKategori(
            int kategoriId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _urunService.GetUrunlerByKategoriAsync(kategoriId, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategoriye göre ürünler getirilirken hata oluştu. KategoriId: {KategoriId}", kategoriId);
                return StatusCode(500, Error<UrunDetayDto>("Kategoriye göre ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Markaya göre ürünleri getirir
        /// </summary>
        /// <param name="markaId">Marka ID</param>
        /// <param name="pageNumber">Sayfa numarası</param>
        /// <param name="pageSize">Sayfa boyutu</param>
        /// <returns>Markaya ait ürün listesi</returns>
        [HttpGet("marka/{markaId}")]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResponse<UrunListDto>>> GetUrunlerByMarka(
            int markaId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _urunService.GetUrunlerByMarkaAsync(markaId, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Markaya göre ürünler getirilirken hata oluştu. MarkaId: {MarkaId}", markaId);
                return StatusCode(500, Error<UrunDetayDto>("Markaya göre ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Benzer ürünleri getirir
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <param name="limit">Getirilen ürün sayısı</param>
        /// <returns>Benzer ürün listesi</returns>
        [HttpGet("{id}/benzer")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<UrunListDto>>>> GetBenzerUrunler(int id, [FromQuery] int limit = 5)
        {
            try
            {
                var urunler = await _urunService.GetBenzerUrunlerAsync(id, limit);
                return Ok(Success(urunler, "Benzer ürünler başarıyla getirildi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Benzer ürünler getirilirken hata oluştu. UrunId: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Benzer ürünler getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürün arama yapar
        /// </summary>
        /// <param name="searchTerm">Arama terimi</param>
        /// <param name="pageNumber">Sayfa numarası</param>
        /// <param name="pageSize">Sayfa boyutu</param>
        /// <returns>Arama sonuçları</returns>
        [HttpGet("ara")]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResponse<UrunListDto>>> SearchUrunler(
            [FromQuery] string searchTerm,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(Error<UrunDetayDto>("Arama terimi boş olamaz"));
                }

                var result = await _urunService.SearchUrunlerAsync(searchTerm, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün arama yapılırken hata oluştu. SearchTerm: {SearchTerm}", searchTerm);
                return StatusCode(500, Error<UrunDetayDto>("Ürün arama yapılırken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürün resmi yükler
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <param name="file">Resim dosyası</param>
        /// <returns>Yükleme sonucu</returns>
        [HttpPost("{id}/resim")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<string>>> UploadUrunResim(int id, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(Error<UrunDetayDto>("Resim dosyası seçilmedi"));
                }

                // Dosya türü kontrolü
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType.ToLower()))
                {
                    return BadRequest(Error<UrunDetayDto>("Sadece JPEG, PNG ve GIF formatları desteklenir"));
                }

                // Dosya boyutu kontrolü (5MB)
                if (file.Length > 5 * 1024 * 1024)
                {
                    return BadRequest(Error<UrunDetayDto>("Dosya boyutu 5MB'dan büyük olamaz"));
                }

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var fileData = memoryStream.ToArray();
                
                var resimUrl = await _urunService.UploadUrunResimAsync(id, fileData, file.FileName);
                if (string.IsNullOrEmpty(resimUrl))
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                return Ok(Success(resimUrl, "Ürün resmi başarıyla yüklendi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün resmi yüklenirken hata oluştu. UrunId: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün resmi yüklenirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Ürün istatistiklerini getirir
        /// </summary>
        /// <param name="id">Ürün ID</param>
        /// <returns>Ürün istatistikleri</returns>
        [HttpGet("{id}/istatistikler")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<UrunIstatistikDto>>> GetUrunIstatistikleri(int id)
        {
            try
            {
                var istatistikler = await _urunService.GetUrunIstatistikleriAsync(id);
                if (istatistikler == null)
                {
                    return NotFound(Error<UrunDetayDto>("Ürün bulunamadı"));
                }

                return Ok(Success(istatistikler, "Ürün istatistikleri başarıyla getirildi"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün istatistikleri getirilirken hata oluştu. UrunId: {UrunId}", id);
                return StatusCode(500, Error<UrunDetayDto>("Ürün istatistikleri getirilirken bir hata oluştu"));
            }
        }

        /// <summary>
        /// Toplu ürün işlemleri
        /// </summary>
        /// <param name="request">Toplu işlem isteği</param>
        /// <returns>İşlem sonucu</returns>
        [HttpPost("toplu-islem")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> TopluUrunIslem([FromBody] TopluUrunIslemDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ValidationError<UrunDetayDto>(GetModelStateErrors());
                }

                var sonuc = await _urunService.TopluUrunIslemAsync(request);
                return Ok(Success(sonuc, "Toplu işlem başarıyla tamamlandı"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(Error<UrunDetayDto>(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplu ürün işlemi yapılırken hata oluştu");
                return StatusCode(500, Error<UrunDetayDto>("Toplu ürün işlemi yapılırken bir hata oluştu"));
            }
        }
    }
}
