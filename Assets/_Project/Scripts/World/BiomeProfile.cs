using UnityEngine;

namespace Kornaaa.World
{
    public enum BiomeId
    {
        MahalleArasi = 0,
        PazarYeri = 1,
        SahilYolu = 2,
        KopruTrafigi = 3,
        GeceSanayisi = 4
    }

    /// <summary>
    /// 5 hayali bölümün URP stilize atmosfer, ışık, sis, yol tonu ve kilit açma profili.
    /// </summary>
    [CreateAssetMenu(fileName = "BiomeProfile", menuName = "Bizim Mahalle/Biome Profile")]
    public sealed class BiomeProfile : ScriptableObject
    {
        public BiomeId biomeId;
        public string nameKey = "biome_mahalle";
        public float unlockDistanceMeters;
        public bool isNightBiome;

        [Header("URP Stilize Atmosfer Renkleri")]
        public Color roadColor = new Color(0.24f, 0.26f, 0.30f);
        public Color fogColor = new Color(0.84f, 0.90f, 0.96f);
        public float fogDensity = 0.008f;
        public Color sunLightColor = new Color(1f, 0.95f, 0.86f);
        public float sunLightIntensity = 1.25f;
        public Color ambientLightColor = new Color(0.55f, 0.60f, 0.68f);
        public Color cameraBackgroundColor = new Color(0.62f, 0.82f, 0.98f);
    }
}
