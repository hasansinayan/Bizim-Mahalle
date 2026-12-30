using System;
using UnityEngine;

namespace Kornaaa.Player
{
    public enum CharacterId
    {
        BocuNecmi = 0,
        MahalleDelikanlisi = 1, // Hırt Kadir
        MahalleBebesi = 2,
        MahalleAblasi = 3
    }

    public enum CharacterAbilityType
    {
        NecmiWingGlide = 0,  // Kanat açıp arabaların üstünden süzülür (4 sn)
        KadirHeavyDash = 1,  // Hafif/orta engelleri devirip bonus simit kazanır (4 sn)
        BebeSuperJump = 2,   // Süper zıplama + inişte simit toplama dalgası (4 sn)
        AblaPopularFlow = 3  // Hız akışı + geniş simit çekimi + 2x kıl payı (4 sn)
    }

    public enum ChaserType
    {
        TerlikliTeyze = 0,
        AlacakliBakkal = 1,
        CorbaliTeyze = 2
    }

    [Serializable]
    public sealed class CostumeDefinition
    {
        public string costumeId;
        public string displayNameKey;
        public int simitCost;
        [Tooltip("Boş bırakılırsa sadece oyun içi Simit ile açılır. Doluysa kozmetik IAP kimliğidir.")]
        public string iapProductId;
        public Color tintColor = Color.white;
        public GameObject optionalModelOverride;
    }

    /// <summary>
    /// Oynanabilir karakterin görsel, yetenek, kostüm, kovalayan ve aile seslendirme profili.
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterProfile", menuName = "Bizim Mahalle/Character Profile")]
    public sealed class CharacterProfile : ScriptableObject
    {
        [Header("Kimlik ve Yerelleştirme Anahtarları")]
        public CharacterId characterId;
        public string displayNameKey = "char_necmi_name";
        public string abilityNameKey = "ability_necmi_name";
        public string descriptionKey = "char_necmi_desc";

        [Header("Kilit ve Kovalayan")]
        public int unlockSimitCost;
        public CharacterAbilityType abilityType;
        public float abilityDuration = 4.0f;
        public ChaserType assignedChaser;

        [Header("Görsel ve Kozmetik Kostümler (Pay-to-Win Yok)")]
        public Color placeholderColor = new Color(0.2f, 0.55f, 1f);
        public GameObject characterModelPrefab;
        public GameObject chaserModelPrefab;
        public CostumeDefinition[] costumes = Array.Empty<CostumeDefinition>();

        [Header("Aile Seslendirme Yuvaları (Sıfırdan Kayıt)")]
        public AudioClip[] startVoiceClips;
        public AudioClip[] stumbleVoiceClips;
        public AudioClip[] abilityVoiceClips;
        public AudioClip[] nearMissVoiceClips;
        public AudioClip[] gameOverVoiceClips;

        [Header("Kovalayan Seslendirme Yuvaları")]
        public AudioClip[] chaserApproachClips;
        public AudioClip[] chaserCatchClips;
    }
}
