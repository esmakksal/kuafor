using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs
{
    /// <summary>
    /// Dashboard genel istatistik DTO
    /// </summary>
    public class DashboardStatsDto
    {
        public UrunIstatistikDto? UrunIstatistikleri { get; set; }
        public StokIstatistikDto? StokIstatistikleri { get; set; }
        public RandevuIstatistikDto? RandevuIstatistikleri { get; set; }
        public IsletmeIstatistikDto? IsletmeIstatistikleri { get; set; }
    }

    /// <summary>
    /// Dashboard özet istatistik DTO
    /// </summary>
    public class DashboardSummaryStatsDto
    {
        public int ToplamUrun { get; set; }
        public int ToplamStok { get; set; }
        public int BugunkuRandevu { get; set; }
        public int AktifIsletme { get; set; }
        public decimal BuAyGelir { get; set; }
        public int YeniMusteri { get; set; }
        public int DusukStokUyari { get; set; }
        public int BekleyenRandevu { get; set; }
    }
}
