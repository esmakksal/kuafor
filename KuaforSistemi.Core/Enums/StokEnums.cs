namespace KuaforSistemi.Core.Enums
{
    /// <summary>
    /// Stok hareket türleri
    /// </summary>
    public enum StokHareketTuru
    {
        Giris = 1,
        Cikis = 2,
        Transfer = 3,
        Sayim = 4,
        Fire = 5,
        Iade = 6,
        Satis = 7
    }

    /// <summary>
    /// Stok durumu
    /// </summary>
    public enum StokDurumu
    {
        Normal = 1,
        DusukStok = 2,
        Tukendi = 3,
        FazlaStok = 4
    }

    /// <summary>
    /// Stok onay durumu
    /// </summary>
    public enum StokOnayDurumu
    {
        Beklemede = 1,
        Onaylandi = 2,
        Reddedildi = 3
    }
}
