using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Kornaaa.Audio;
using Kornaaa.Core;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.Meta
{
    /// <summary>
    /// Çevrimdışı öncelikli (offline-first), SHA-256 bütünlük doğrulamalı ve atomik yazımlı kayıt yöneticisi.
    /// </summary>
    public sealed class SaveManager : MonoBehaviour
    {
        [Serializable]
        private struct SignedSaveEnvelope
        {
            public string payload;
            public string signature;
        }

        private const string FileName = "bizim_mahalle_save.json";
        private const string IntegritySalt = "BM_2026_LocalIntegrity_v1";

        [Header("Otomatik Senkronizasyon Referansları")]
        [SerializeField] private LocalizationManager localizationManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private CharacterAbilityController abilityController;
        [SerializeField] private BiomeManager biomeManager;

        public SaveData Data { get; private set; }
        public event Action OnSaveDataChanged;

        private string SaveFilePath => Path.Combine(Application.persistentDataPath, FileName);

        private void Awake()
        {
            Load();
        }

        private void Start()
        {
            ApplyLoadedPreferences();
        }

        public void Load()
        {
            if (!File.Exists(SaveFilePath))
            {
                Data = CreateDefaultSave();
                Save();
                return;
            }

            try
            {
                string raw = File.ReadAllText(SaveFilePath, Encoding.UTF8);
                SignedSaveEnvelope envelope = JsonUtility.FromJson<SignedSaveEnvelope>(raw);

                if (string.IsNullOrEmpty(envelope.payload) ||
                    !string.Equals(ComputeSignature(envelope.payload), envelope.signature, StringComparison.Ordinal))
                {
                    Debug.LogWarning("[Bizim Mahalle] Kayıt dosyası bütünlük doğrulaması başarısız; varsayılan kayıt oluşturuluyor.");
                    Data = CreateDefaultSave();
                    Save();
                    return;
                }

                Data = JsonUtility.FromJson<SaveData>(envelope.payload) ?? CreateDefaultSave();
                EnsureMinimumDefaults();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Bizim Mahalle] Kayıt okunamadı: {ex.Message}");
                Data = CreateDefaultSave();
            }
        }

        public void Save()
        {
            if (Data == null)
            {
                Data = CreateDefaultSave();
            }

            try
            {
                string payload = JsonUtility.ToJson(Data, false);
                SignedSaveEnvelope envelope = new SignedSaveEnvelope
                {
                    payload = payload,
                    signature = ComputeSignature(payload)
                };

                string json = JsonUtility.ToJson(envelope, true);
                string tempPath = SaveFilePath + ".tmp";
                File.WriteAllText(tempPath, json, Encoding.UTF8);

                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                }

                File.Move(tempPath, SaveFilePath);
                OnSaveDataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Bizim Mahalle] Kayıt yazılamadı: {ex.Message}");
            }
        }

        public void RecordRunFinished(int score, int distanceMeters, int earnedSimits, bool countAsNewRun = true)
        {
            if (countAsNewRun)
            {
                Data.totalRuns++;
            }

            Data.totalSimits += Mathf.Max(0, earnedSimits);

            if (distanceMeters > Data.bestDistanceMeters)
            {
                Data.bestDistanceMeters = distanceMeters;
            }

            if (score > Data.bestScore)
            {
                Data.bestScore = score;
                Data.pendingLeaderboardScore = Mathf.Max(Data.pendingLeaderboardScore, score);
            }

            Save();
        }

        public void AddBonusSimits(int amount)
        {
            if (amount <= 0) return;
            Data.totalSimits += amount;
            Save();
        }

        public bool TrySpendSimits(int amount)
        {
            if (amount < 0 || Data.totalSimits < amount) return false;
            Data.totalSimits -= amount;
            Save();
            return true;
        }

        public void UnlockBiome(BiomeId biomeId)
        {
            int id = (int)biomeId;
            if (!Data.unlockedBiomeIds.Contains(id))
            {
                Data.unlockedBiomeIds.Add(id);
                Save();
            }
        }

        public string GetSelectedCostume(CharacterId characterId)
        {
            int id = (int)characterId;
            for (int i = 0; i < Data.selectedCostumes.Count; i++)
            {
                if (Data.selectedCostumes[i].characterId == id)
                {
                    return Data.selectedCostumes[i].costumeId;
                }
            }

            return string.Empty;
        }

        public void SetSelectedCostume(CharacterId characterId, string costumeId)
        {
            int id = (int)characterId;
            for (int i = 0; i < Data.selectedCostumes.Count; i++)
            {
                if (Data.selectedCostumes[i].characterId == id)
                {
                    Data.selectedCostumes[i].costumeId = costumeId;
                    Save();
                    return;
                }
            }

            Data.selectedCostumes.Add(new CharacterCostumeSelection
            {
                characterId = id,
                costumeId = costumeId
            });
            Save();
        }

        private void ApplyLoadedPreferences()
        {
            if (localizationManager != null)
            {
                localizationManager.SetLanguage(Data.languageCode);
            }

            if (audioManager != null)
            {
                audioManager.ApplyMuteSettings(Data.musicMuted, Data.sfxMuted, Data.voiceMuted);
            }

            if (abilityController != null)
            {
                CharacterId cid = (CharacterId)Data.selectedCharacterId;
                abilityController.LoadCharacter(cid, GetSelectedCostume(cid));
            }

            if (biomeManager != null)
            {
                biomeManager.SetStartingBiome((BiomeId)Data.selectedStartBiomeId);
                biomeManager.OnBiomeChanged += HandleBiomeDiscovered;
            }
        }

        private void OnDestroy()
        {
            if (biomeManager != null)
            {
                biomeManager.OnBiomeChanged -= HandleBiomeDiscovered;
            }
        }

        private void HandleBiomeDiscovered(BiomeProfile profile)
        {
            if (profile != null)
            {
                UnlockBiome(profile.biomeId);
            }
        }

        private SaveData CreateDefaultSave()
        {
            return new SaveData
            {
                languageCode = Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en"
            };
        }

        private void EnsureMinimumDefaults()
        {
            if (!Data.unlockedCharacterIds.Contains((int)CharacterId.BocuNecmi))
                Data.unlockedCharacterIds.Add((int)CharacterId.BocuNecmi);

            if (!Data.unlockedBiomeIds.Contains((int)BiomeId.MahalleArasi))
                Data.unlockedBiomeIds.Add((int)BiomeId.MahalleArasi);
        }

        private static string ComputeSignature(string payload)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(payload + "|" + IntegritySalt);
            byte[] hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
