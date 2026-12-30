using System;
using System.Collections.Generic;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.Meta
{
    public enum DailyMissionType
    {
        CollectSimits = 0,
        NearMissCount = 1,
        ReachDistanceSingleRun = 2,
        UseSpecialAbility = 3,
        CollectPowerUps = 4
    }

    [Serializable]
    public sealed class DailyMissionEntry
    {
        public DailyMissionType type;
        public int targetAmount;
        public int currentProgress;
        public int rewardSimits;
        public bool claimed;

        public bool IsCompleted => currentProgress >= targetAmount;
    }

    [Serializable]
    public sealed class CharacterCostumeSelection
    {
        public int characterId;
        public string costumeId;
    }

    /// <summary>
    /// %100 çevrimdışı yerel oyuncu kaydı. JSON olarak saklanır ve bütünlük özeti (SHA-256) ile doğrulanır.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public int version = 1;
        public int totalSimits;
        public int bestScore;
        public int bestDistanceMeters;
        public int totalRuns;

        public int selectedCharacterId = (int)CharacterId.BocuNecmi;
        public List<int> unlockedCharacterIds = new List<int> { (int)CharacterId.BocuNecmi };
        public List<string> unlockedCostumeIds = new List<string>();
        public List<CharacterCostumeSelection> selectedCostumes = new List<CharacterCostumeSelection>();

        public int selectedStartBiomeId = (int)BiomeId.MahalleArasi;
        public List<int> unlockedBiomeIds = new List<int> { (int)BiomeId.MahalleArasi };

        public string dailyMissionDate = string.Empty;
        public List<DailyMissionEntry> dailyMissions = new List<DailyMissionEntry>();

        public bool noAdsPurchased;
        public string languageCode = "tr";
        public bool musicMuted;
        public bool sfxMuted;
        public bool voiceMuted;

        // Çevrimdışıyken kırılan rekor, internet gelince Google Play Games'e gönderilir
        public int pendingLeaderboardScore;
    }
}
