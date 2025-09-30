using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Core.Interfaces;

/// <summary>
/// Randevu servisi interface
/// </summary>
public interface IRandevuService
{
    // Randevu CRUD işlemleri
    Task<ApiResponse<RandevuDto>> GetRandevuByIdAsync(int id);
    Task<ApiResponse<PagedResponse<RandevuDto>>> GetRandevularAsync(RandevuSearchDto searchDto);
    Task<ApiResponse<RandevuDto>> CreateRandevuAsync(RandevuCreateDto createDto);
    Task<ApiResponse<RandevuDto>> UpdateRandevuAsync(RandevuUpdateDto updateDto);
    Task<ApiResponse<bool>> DeleteRandevuAsync(int id);
    Task<ApiResponse<bool>> ChangeRandevuStatusAsync(RandevuDurumDto durumDto);

    // Randevu slot işlemleri
    Task<ApiResponse<List<RandevuSlotDto>>> GetRandevuSlotlarAsync(int isletmeId, int? kuaforId, DateTime tarih);
    Task<ApiResponse<RandevuSlotDto>> CreateRandevuSlotAsync(RandevuSlotCreateDto createDto);
    Task<ApiResponse<bool>> DeleteRandevuSlotAsync(int slotId);
    Task<ApiResponse<List<MusaitSlotDto>>> GetMusaitSlotlarAsync(MusaitSlotSearchDto searchDto);

    // Kuaför çalışma saatleri
    Task<ApiResponse<List<KuaforCalismaSaatiDto>>> GetKuaforCalismaSaatleriAsync(int kuaforId);
    Task<ApiResponse<KuaforCalismaSaatiDto>> CreateOrUpdateCalismaSaatiAsync(KuaforCalismaSaatiCreateDto createDto);
    Task<ApiResponse<bool>> DeleteCalismaSaatiAsync(int id);

    // Randevu takvimi
    Task<ApiResponse<List<RandevuTakvimDto>>> GetRandevuTakvimiAsync(int isletmeId, int? kuaforId, DateTime baslangic, DateTime bitis);
    Task<ApiResponse<RandevuTakvimDto>> GetGunlukRandevularAsync(int isletmeId, int? kuaforId, DateTime tarih);

    // İstatistikler
    Task<ApiResponse<RandevuIstatistikDto>> GetRandevuIstatistikleriAsync(int isletmeId, int? kuaforId = null, DateTime? baslangic = null, DateTime? bitis = null);
    Task<ApiResponse<List<RandevuDto>>> GetGunlukRandevularListAsync(int isletmeId, DateTime tarih);
    Task<ApiResponse<List<RandevuDto>>> GetKuaforRandevulariAsync(int kuaforId, DateTime tarih);

    // Müşteri randevuları
    Task<ApiResponse<List<RandevuDto>>> GetMusteriRandevulariAsync(int musteriId, bool sadeceBekleyenler = false);
    Task<ApiResponse<RandevuDto>> MusteriRandevuAlAsync(RandevuCreateDto createDto);
    Task<ApiResponse<bool>> MusteriRandevuIptalAsync(int randevuId, string iptalNedeni);

    // Otomatik işlemler
    Task<ApiResponse<bool>> OtomatikSlotOlusturAsync(int kuaforId, DateTime baslangicTarihi, DateTime bitisTarihi);
    Task<ApiResponse<bool>> GecmisRandevulariTemizleAsync(DateTime tarih);
    Task<ApiResponse<List<RandevuDto>>> HatirlatmaGonderilecekRandevularAsync(int saatOncesi = 24);

    // Doğrulama işlemleri
    Task<ApiResponse<bool>> RandevuMusaitMiAsync(int kuaforId, DateTime tarih, TimeSpan saat, int sure);
    Task<ApiResponse<bool>> KuaforCalisiyorMuAsync(int kuaforId, DateTime tarih, TimeSpan saat);
    Task<ApiResponse<List<string>>> RandevuCakismaKontrolAsync(int kuaforId, DateTime tarih, TimeSpan baslangic, TimeSpan bitis);

    // Toplu işlemler
    Task<ApiResponse<BulkOperationResult>> BulkRandevuStatusUpdateAsync(BulkOperationDto operationDto);
    Task<ApiResponse<BulkOperationResult>> BulkSlotCreateAsync(List<RandevuSlotCreateDto> slots);

    // Dashboard için ek method'lar
    Task<IEnumerable<RandevuListDto>?> GetRandevularByDateRangeAsync(int isletmeId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<RandevuListDto>?> GetGunlukRandevularForDashboardAsync(int isletmeId, int? kuaforId, DateTime tarih);
    Task<IEnumerable<RandevuListDto>?> GetSonRandevularAsync(int isletmeId, int limit = 10);
    Task<IEnumerable<RandevuListDto>?> GetGelirIstatistikleriAsync(int isletmeId, DateTime? baslangic = null, DateTime? bitis = null);
    Task<IEnumerable<HizmetIstatistikDto>?> GetPopulerHizmetlerAsync(int isletmeId, int limit = 10);
}
