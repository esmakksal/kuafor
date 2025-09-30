using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KuaforSistemi.Core.DTOs;
using KuaforSistemi.Core.Interfaces;
using AutoMapper;
using KuaforSistemi.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuaforSistemi.API.Controllers;

/// <summary>
/// Hizmet yönetimi Controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HizmetlerController : BaseApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public HizmetlerController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    /// <summary>
    /// Hizmet listesi getir
    /// </summary>
    /// <param name="searchDto">Arama parametreleri</param>
    /// <returns>Sayfalı hizmet listesi</returns>
    [HttpPost("search")]
    [AllowAnonymous]
    public async Task<IActionResult> GetHizmetler([FromBody] HizmetSearchDto searchDto)
    {
        try
        {
            // Basit filtreleme için tüm aktif hizmetleri getir
            var allHizmetler = await _unitOfWork.Hizmetler.FindWithIncludesAsync(h => h.Aktif, h => h.Isletme);
            var query = allHizmetler.AsQueryable();

            // Filtreleme
            if (searchDto.IsletmeId.HasValue)
                query = query.Where(h => h.IsletmeId == searchDto.IsletmeId.Value);

            if (!string.IsNullOrEmpty(searchDto.Kategori))
                query = query.Where(h => h.Kategori == searchDto.Kategori);

            if (!string.IsNullOrEmpty(searchDto.Cinsiyet))
                query = query.Where(h => h.Cinsiyet == searchDto.Cinsiyet || h.Cinsiyet == "Unisex");

            if (searchDto.MinFiyat.HasValue)
                query = query.Where(h => h.Fiyat >= searchDto.MinFiyat.Value);

            if (searchDto.MaxFiyat.HasValue)
                query = query.Where(h => h.Fiyat <= searchDto.MaxFiyat.Value);

            if (searchDto.PopulerMi.HasValue)
                query = query.Where(h => h.PopulerMi == searchDto.PopulerMi.Value);

            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
            {
                query = query.Where(h => 
                    h.HizmetAdi.Contains(searchDto.SearchTerm) ||
                    h.Aciklama.Contains(searchDto.SearchTerm) ||
                    h.Kategori.Contains(searchDto.SearchTerm));
            }

            // Sıralama
            query = searchDto.SortBy?.ToLower() switch
            {
                "ad" => searchDto.SortDescending ? query.OrderByDescending(h => h.HizmetAdi) : query.OrderBy(h => h.HizmetAdi),
                "fiyat" => searchDto.SortDescending ? query.OrderByDescending(h => h.Fiyat) : query.OrderBy(h => h.Fiyat),
                "sure" => searchDto.SortDescending ? query.OrderByDescending(h => h.Sure) : query.OrderBy(h => h.Sure),
                "kategori" => searchDto.SortDescending ? query.OrderByDescending(h => h.Kategori) : query.OrderBy(h => h.Kategori),
                _ => query.OrderBy(h => h.SiraNo).ThenBy(h => h.HizmetAdi)
            };

            var totalCount = query.Count();
            var items = query
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToList();

            var dtoItems = _mapper.Map<List<HizmetDto>>(items);

            var result = new PagedResult<HizmetDto>
            {
                Items = dtoItems,
                TotalCount = totalCount
            };

            return Success(result);
        }
        catch (Exception ex)
        {
            return ServerError<PagedResult<HizmetDto>>("Hizmetler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Hizmet detayını getir
    /// </summary>
    /// <param name="id">Hizmet ID</param>
    /// <returns>Hizmet detayı</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var hizmet = await _unitOfWork.Hizmetler.GetByIdWithIncludesAsync(id, h => h.Isletme);

            if (hizmet == null)
                return NotFound<HizmetDto>("Hizmet bulunamadı");

            var dto = _mapper.Map<HizmetDto>(hizmet);
            return Success(dto);
        }
        catch (Exception ex)
        {
            return ServerError<HizmetDto>("Hizmet getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni hizmet oluştur
    /// </summary>
    /// <param name="createDto">Hizmet bilgileri</param>
    /// <returns>Oluşturulan hizmet</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> Create([FromBody] HizmetCreateDto createDto)
    {
        try
        {
            var hizmet = _mapper.Map<Hizmet>(createDto);
            hizmet.KayitTarihi = DateTime.Now;
            hizmet.SonGuncelleme = DateTime.Now;

            _unitOfWork.Hizmetler.Add(hizmet);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<HizmetDto>(hizmet);
            return Success(dto);
        }
        catch (Exception ex)
        {
            return ServerError<HizmetDto>("Hizmet oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// Hizmet güncelle
    /// </summary>
    /// <param name="id">Hizmet ID</param>
    /// <param name="updateDto">Güncellenecek bilgiler</param>
    /// <returns>Güncellenmiş hizmet</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> Update(int id, [FromBody] HizmetUpdateDto updateDto)
    {
        try
        {
            var hizmet = await _unitOfWork.Hizmetler.GetByIdAsync(id);
            if (hizmet == null)
                return NotFound<HizmetDto>("Hizmet bulunamadı");

            _mapper.Map(updateDto, hizmet);
            hizmet.SonGuncelleme = DateTime.Now;

            _unitOfWork.Hizmetler.Update(hizmet);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<HizmetDto>(hizmet);
            return Success(dto);
        }
        catch (Exception ex)
        {
            return ServerError<HizmetDto>("Hizmet güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Hizmet sil
    /// </summary>
    /// <param name="id">Hizmet ID</param>
    /// <returns>Silme sonucu</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,IsletmeAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var hizmet = await _unitOfWork.Hizmetler.GetByIdAsync(id);
            if (hizmet == null)
                return NotFound<bool>("Hizmet bulunamadı");

            // Soft delete
            hizmet.Aktif = false;
            hizmet.SonGuncelleme = DateTime.Now;

            _unitOfWork.Hizmetler.Update(hizmet);
            await _unitOfWork.SaveChangesAsync();

            return Success(true);
        }
        catch (Exception ex)
        {
            return ServerError<bool>("Hizmet silinirken bir hata oluştu");
        }
    }

    /// <summary>
    /// İşletme hizmetlerini getir
    /// </summary>
    /// <param name="isletmeId">İşletme ID</param>
    /// <returns>Hizmet listesi</returns>
    [HttpGet("isletme/{isletmeId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByIsletmeId(int isletmeId)
    {
        try
        {
            var hizmetler = await _unitOfWork.Hizmetler
                .FindWithIncludesAsync(h => h.IsletmeId == isletmeId && h.Aktif, h => h.Isletme);
            
            var sortedHizmetler = hizmetler
                .OrderBy(h => h.SiraNo)
                .ThenBy(h => h.HizmetAdi)
                .ToList();

            var dtoList = _mapper.Map<List<HizmetDto>>(sortedHizmetler);
            return Success(dtoList);
        }
        catch (Exception ex)
        {
            return ServerError<List<HizmetDto>>("İşletme hizmetleri getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Popüler hizmetleri getir
    /// </summary>
    /// <param name="count">Getirilen hizmet sayısı</param>
    /// <returns>Popüler hizmet listesi</returns>
    [HttpGet("populer")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPopular(int count = 10)
    {
        try
        {
            var hizmetler = await _unitOfWork.Hizmetler
                .FindWithIncludesAsync(h => h.Aktif && h.PopulerMi, h => h.Isletme);
            
            var sortedHizmetler = hizmetler
                .OrderBy(h => h.SiraNo)
                .Take(count)
                .ToList();

            var dtoList = _mapper.Map<List<HizmetDto>>(sortedHizmetler);
            return Success(dtoList);
        }
        catch (Exception ex)
        {
            return ServerError<List<HizmetDto>>("Popüler hizmetler getirilirken bir hata oluştu");
        }
    }
}