namespace KuaforSistemi.Core.Enums
{
    /// <summary>
    /// Randevu durumu
    /// </summary>
    public enum RandevuDurum
    {
        Beklemede = 1,
        Onaylandi = 2,
        Basladi = 3,
        Tamamlandi = 4,
        Iptal = 5,
        Gelmedi = 6
    }

    /// <summary>
    /// Ödeme durumu
    /// </summary>
    public enum OdemeDurumu
    {
        Beklemede = 1,
        Odendi = 2,
        KismiOdendi = 3,
        Iade = 4
    }

    /// <summary>
    /// Ödeme yöntemi
    /// </summary>
    public enum OdemeYontemi
    {
        Nakit = 1,
        Kart = 2,
        Online = 3,
        Havale = 4
    }
}
