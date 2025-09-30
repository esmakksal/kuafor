using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Core.Interfaces
{
    public interface IStokService
    {
        Task<IEnumerable<StokListDto>> GetAllStoklarAsync();
        Task<StokDetayDto?> GetStokByIdAsync(int id);
        Task<bool> StokGirisiAsync(StokGirisDto dto);
        Task<bool> StokCikisiAsync(StokCikisDto dto);
        Task<bool> StokTransferiAsync(StokTransferDto dto);
        Task<bool> StokSayimiAsync(StokSayimDto dto);
        Task<IEnumerable<StokUyariDto>> GetDusukStokUyarilariAsync();
        Task<IEnumerable<StokHareketDto>> GetStokHareketleriAsync(int? urunId = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null);
        Task<StokIstatistikDto> GetStokIstatistikleriAsync(int? isletmeId = null);
        Task<(IEnumerable<StokListDto> Items, int TotalCount)> GetPagedStoklarAsync(
            int page, int pageSize, string? searchTerm = null, int? kategoriId = null, 
            string? stokDurumu = null);

        // Dashboard için ek method'lar
        Task<IEnumerable<StokUyariDto>?> GetStokUyarilariAsync(int isletmeId);
        Task<IEnumerable<StokUyariDto>?> GetKritikStokUyarilariAsync(int isletmeId, int limit = 10);
    }
}
