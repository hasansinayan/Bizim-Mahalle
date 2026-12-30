namespace Kornaaa.Gameplay
{
    /// <summary>
    /// Toplanabilir para birimi (Simit) ve 4 temel güçlendirici.
    /// </summary>
    public enum CollectibleType
    {
        Simit = 0,
        Tea = 1,     // Çay: Hız + koruma + skor çarpanı
        Nazar = 2,   // Nazar Boncuğu: 1 çarpışma kalkanı
        Magnet = 3,  // Mıknatıs: 3 şeritten simit çekimi
        Carpet = 4   // Halı: Trafik üstü uçuş
    }
}
