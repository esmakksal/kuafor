using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Entities;
using KuaforSistemi.Core.Interfaces;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// İşletmeler Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IsletmelerController : BaseApiController
{
    private readonly IUnitOfWork _unitOfWork;

    public IsletmelerController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Tüm işletmeleri getir
    /// </summary>
    /// <returns>İşletme listesi</returns>
    [HttpGet]
    [Authorize(Roles = "SistemAdmin")]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler.GetAllAsync();
            return Success(isletmeler);
        }
        catch (Exception ex)
        {
            return ServerError<IEnumerable<Isletme>>("İşletmeler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Sayfalı işletme listesi getir
    /// </summary>
    /// <param name="request">Sayfalama parametreleri</param>
    /// <returns>Sayfalı işletme listesi</returns>
    [HttpPost("paged")]
    [Authorize(Roles = "SistemAdmin")]
    public async Task<IActionResult> GetPaged([FromBody] PagedRequest request)
    {
        try
        {
            var (items, totalCount) = await _unitOfWork.Isletmeler.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                predicate: string.IsNullOrEmpty(request.SearchTerm) ? null : 
                    i => i.IsletmeAdi.Contains(request.SearchTerm) || 
                         i.Email.Contains(request.SearchTerm) ||
                         i.Sehir.Contains(request.SearchTerm),
                orderBy: query => request.SortDescending 
                    ? query.OrderByDescending(i => i.KayitTarihi)
                    : query.OrderBy(i => i.KayitTarihi)
            );

            return Success(items, totalCount, request.PageNumber, request.PageSize);
        }
        catch (Exception ex)
        {
            return ServerError<IEnumerable<Isletme>>("İşletmeler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// İşletme detayını getir
    /// </summary>
    /// <param name="id">İşletme ID</param>
    /// <returns>İşletme detayı</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Kullanıcının kendi işletmesini veya sistem admini olup olmadığını kontrol et
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != id)
            {
                return Unauthorized<Isletme>("Bu işletme bilgilerine erişim yetkiniz bulunmamaktadır");
            }

            var isletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (isletme == null)
            {
                return NotFound<Isletme>("İşletme bulunamadı");
            }

            return Success(isletme);
        }
        catch (Exception ex)
        {
            return ServerError<Isletme>("İşletme getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni işletme oluştur
    /// </summary>
    /// <param name="isletme">İşletme bilgileri</param>
    /// <returns>Oluşturulan işletme</returns>
    [HttpPost]
    [Authorize(Roles = "SistemAdmin")]
    public async Task<IActionResult> Create([FromBody] Isletme isletme)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<Isletme>(GetModelStateErrors());
        }

        try
        {
            // Email kontrolü
            var existingIsletme = await _unitOfWork.Isletmeler.FirstOrDefaultAsync(i => i.Email == isletme.Email);
            if (existingIsletme != null)
            {
                return Error<Isletme>("Bu email adresi zaten kullanılmaktadır");
            }

            isletme.KayitTarihi = DateTime.Now;
            isletme.Aktif = true;
            isletme.OnayDurumu = "Beklemede";

            _unitOfWork.Isletmeler.Add(isletme);
            await _unitOfWork.SaveChangesAsync();

            return Success(isletme, "İşletme başarıyla oluşturuldu");
        }
        catch (Exception ex)
        {
            return ServerError<Isletme>("İşletme oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// İşletme güncelle
    /// </summary>
    /// <param name="id">İşletme ID</param>
    /// <param name="isletme">Güncellenmiş işletme bilgileri</param>
    /// <returns>Güncellenmiş işletme</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Isletme isletme)
    {
        if (!ModelState.IsValid)
        {
            return ValidationError<Isletme>(GetModelStateErrors());
        }

        try
        {
            // Kullanıcının kendi işletmesini veya sistem admini olup olmadığını kontrol et
            var currentUserIsletmeId = GetCurrentUserIsletmeId();
            if (!IsSistemAdmin() && currentUserIsletmeId != id)
            {
                return Unauthorized<Isletme>("Bu işletme bilgilerini güncelleme yetkiniz bulunmamaktadır");
            }

            var existingIsletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (existingIsletme == null)
            {
                return NotFound<Isletme>("İşletme bulunamadı");
            }

            // Email kontrolü (kendi email'i hariç)
            if (existingIsletme.Email != isletme.Email)
            {
                var emailExists = await _unitOfWork.Isletmeler.AnyAsync(i => i.Email == isletme.Email && i.Id != id);
                if (emailExists)
                {
                    return Error<Isletme>("Bu email adresi zaten kullanılmaktadır");
                }
            }

            // Güncelleme
            existingIsletme.IsletmeAdi = isletme.IsletmeAdi;
            existingIsletme.Telefon = isletme.Telefon;
            existingIsletme.Email = isletme.Email;
            existingIsletme.Website = isletme.Website;
            existingIsletme.Adres = isletme.Adres;
            existingIsletme.Sehir = isletme.Sehir;
            existingIsletme.Ilce = isletme.Ilce;
            existingIsletme.PostaKodu = isletme.PostaKodu;
            existingIsletme.Enlem = isletme.Enlem;
            existingIsletme.Boylam = isletme.Boylam;
            existingIsletme.AcilisSaati = isletme.AcilisSaati;
            existingIsletme.KapanisSaati = isletme.KapanisSaati;
            existingIsletme.HaftaSonuAcilis = isletme.HaftaSonuAcilis;
            existingIsletme.HaftaSonuKapanis = isletme.HaftaSonuKapanis;
            existingIsletme.LogoUrl = isletme.LogoUrl;
            existingIsletme.Aciklama = isletme.Aciklama;
            existingIsletme.SosyalMedyaInstagram = isletme.SosyalMedyaInstagram;
            existingIsletme.SosyalMedyaFacebook = isletme.SosyalMedyaFacebook;
            existingIsletme.VergiNo = isletme.VergiNo;
            existingIsletme.SonGuncelleme = DateTime.Now;

            _unitOfWork.Isletmeler.Update(existingIsletme);
            await _unitOfWork.SaveChangesAsync();

            return Success(existingIsletme, "İşletme başarıyla güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<Isletme>("İşletme güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// İşletme sil (soft delete)
    /// </summary>
    /// <param name="id">İşletme ID</param>
    /// <returns>Silme durumu</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "SistemAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var isletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (isletme == null)
            {
                return NotFound<bool>("İşletme bulunamadı");
            }

            _unitOfWork.Isletmeler.SoftDelete(isletme);
            await _unitOfWork.SaveChangesAsync();

            return Success(true, "İşletme başarıyla silindi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("İşletme silinirken bir hata oluştu");
        }
    }

    /// <summary>
    /// İşletme durumunu değiştir
    /// </summary>
    /// <param name="id">İşletme ID</param>
    /// <param name="status">Yeni durum</param>
    /// <returns>Güncelleme durumu</returns>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "SistemAdmin")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] string status)
    {
        try
        {
            var isletme = await _unitOfWork.Isletmeler.GetByIdAsync(id);
            if (isletme == null)
            {
                return NotFound<bool>("İşletme bulunamadı");
            }

            var validStatuses = new[] { "Beklemede", "Onaylandi", "Reddedildi" };
            if (!validStatuses.Contains(status))
            {
                return Error<bool>("Geçersiz durum değeri");
            }

            isletme.OnayDurumu = status;
            isletme.SonGuncelleme = DateTime.Now;

            _unitOfWork.Isletmeler.Update(isletme);
            await _unitOfWork.SaveChangesAsync();

            return Success(true, $"İşletme durumu '{status}' olarak güncellendi");
        }
        catch (Exception ex)
        {
            return ServerError<bool>("İşletme durumu güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Şehre göre işletmeleri getir
    /// </summary>
    /// <param name="city">Şehir adı</param>
    /// <returns>İşletme listesi</returns>
    [HttpGet("by-city/{city}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCity(string city)
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler.FindAsync(i => 
                i.Sehir == city && i.Aktif && i.OnayDurumu == "Onaylandi");

            return Success(isletmeler);
        }
        catch (Exception ex)
        {
            return ServerError<IEnumerable<Isletme>>("İşletmeler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Aktif işletmeleri getir
    /// </summary>
    /// <returns>Aktif işletme listesi</returns>
    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<IActionResult> GetActive()
    {
        try
        {
            var isletmeler = await _unitOfWork.Isletmeler.FindAsync(i => 
                i.Aktif && i.OnayDurumu == "Onaylandi");

            return Success(isletmeler);
        }
        catch (Exception ex)
        {
            return ServerError<IEnumerable<Isletme>>("İşletmeler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// İşletme arama
    /// </summary>
    /// <param name="searchTerm">Arama terimi</param>
    /// <returns>Arama sonuçları</returns>
    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
        {
            return Error<IEnumerable<Isletme>>("Arama terimi gereklidir");
        }

        try
        {
            var isletmeler = await _unitOfWork.Isletmeler.FindAsync(i => 
                (i.IsletmeAdi.Contains(searchTerm) || 
                 i.Sehir.Contains(searchTerm) || 
                 i.Ilce.Contains(searchTerm)) &&
                i.Aktif && i.OnayDurumu == "Onaylandi");

            return Success(isletmeler);
        }
        catch (Exception ex)
        {
            return ServerError<IEnumerable<Isletme>>("Arama yapılırken bir hata oluştu");
        }
    }
}
