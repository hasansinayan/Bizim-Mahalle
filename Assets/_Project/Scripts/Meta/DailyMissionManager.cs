using System;
using System.Collections.Generic;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.Player;

namespace Kornaaa.Meta
{
    /// <summary>
    /// Her takvim günü için %100 çevrimdışı çalışan 3 günlük görev üretir,
    /// koşu sırasında ilerlemeyi kaydeder ve Simit ödülünü dağıtır.
    /// </summary>
    public sealed class DailyMissionManager : MonoBehaviour
    {
        [SerializeField] private SaveManager saveManager;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private NearMissDetector nearMissDetector;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private CharacterAbilityController abilityController;

        public event Action OnMissionsUpdated;

        public IReadOnlyList<DailyMissionEntry> TodayMissions =>
            saveManager != null && saveManager.Data != null ? saveManager.Data.dailyMissions : Array.Empty<DailyMissionEntry>();

        private int _lastRunSimitCount;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged += HandleGameStateChanged;
                gameManager.OnSimitCountChanged += HandleSimitChanged;
                gameManager.OnRunReset += HandleRunReset;
            }

            if (nearMissDetector != null) nearMissDetector.OnNearMissAwarded += HandleNearMiss;
            if (powerUpManager != null) powerUpManager.OnPowerUpActivated += HandlePowerUp;
            if (abilityController != null) abilityController.OnAbilityActivated += HandleAbility;
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged -= HandleGameStateChanged;
                gameManager.OnSimitCountChanged -= HandleSimitChanged;
                gameManager.OnRunReset -= HandleRunReset;
            }

            if (nearMissDetector != null) nearMissDetector.OnNearMissAwarded -= HandleNearMiss;
            if (powerUpManager != null) powerUpManager.OnPowerUpActivated -= HandlePowerUp;
            if (abilityController != null) abilityController.OnAbilityActivated -= HandleAbility;
        }

        private void Start()
        {
            EnsureTodayMissionsGenerated();
        }

        public void EnsureTodayMissionsGenerated()
        {
            if (saveManager == null || saveManager.Data == null) return;

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (saveManager.Data.dailyMissionDate == today && saveManager.Data.dailyMissions.Count == 3)
            {
                OnMissionsUpdated?.Invoke();
                return;
            }

            saveManager.Data.dailyMissionDate = today;
            saveManager.Data.dailyMissions.Clear();

            int seed = today.GetHashCode();
            System.Random rng = new System.Random(seed);

            // 1. Görev: Simit toplama
            int simitTarget = rng.Next(0, 2) == 0 ? 120 : 200;
            saveManager.Data.dailyMissions.Add(new DailyMissionEntry
            {
                type = DailyMissionType.CollectSimits,
                targetAmount = simitTarget,
                rewardSimits = simitTarget == 120 ? 150 : 250
            });

            // 2. Görev: Kıl Payı veya Güçlendirici
            if (rng.Next(0, 2) == 0)
            {
                saveManager.Data.dailyMissions.Add(new DailyMissionEntry
                {
                    type = DailyMissionType.NearMissCount,
                    targetAmount = 6,
                    rewardSimits = 200
                });
            }
            else
            {
                saveManager.Data.dailyMissions.Add(new DailyMissionEntry
                {
                    type = DailyMissionType.CollectPowerUps,
                    targetAmount = 5,
                    rewardSimits = 180
                });
            }

            // 3. Görev: Mesafe veya Özel Yetenek
            if (rng.Next(0, 2) == 0)
            {
                saveManager.Data.dailyMissions.Add(new DailyMissionEntry
                {
                    type = DailyMissionType.ReachDistanceSingleRun,
                    targetAmount = 750,
                    rewardSimits = 250
                });
            }
            else
            {
                saveManager.Data.dailyMissions.Add(new DailyMissionEntry
                {
                    type = DailyMissionType.UseSpecialAbility,
                    targetAmount = 3,
                    rewardSimits = 220
                });
            }

            saveManager.Save();
            OnMissionsUpdated?.Invoke();
        }

        public bool TryClaimMissionReward(int missionIndex)
        {
            if (saveManager == null || saveManager.Data == null) return false;
            var list = saveManager.Data.dailyMissions;
            if (missionIndex < 0 || missionIndex >= list.Count) return false;

            DailyMissionEntry entry = list[missionIndex];
            if (!entry.IsCompleted || entry.claimed) return false;

            entry.claimed = true;
            saveManager.Data.totalSimits += entry.rewardSimits;
            saveManager.Save();
            OnMissionsUpdated?.Invoke();
            return true;
        }

        public string GetLocalizedMissionTitle(DailyMissionEntry entry)
        {
            if (entry == null || LocalizationManager.Instance == null) return string.Empty;

            return entry.type switch
            {
                DailyMissionType.CollectSimits => LocalizationManager.Instance.Format("mission_simit", entry.targetAmount),
                DailyMissionType.NearMissCount => LocalizationManager.Instance.Format("mission_nearmiss", entry.targetAmount),
                DailyMissionType.ReachDistanceSingleRun => LocalizationManager.Instance.Format("mission_distance", entry.targetAmount),
                DailyMissionType.UseSpecialAbility => LocalizationManager.Instance.Format("mission_ability", entry.targetAmount),
                DailyMissionType.CollectPowerUps => LocalizationManager.Instance.Format("mission_powerup", entry.targetAmount),
                _ => string.Empty
            };
        }

        private void HandleRunReset() => _lastRunSimitCount = 0;

        private void HandleSimitChanged(int currentRunSimits)
        {
            int delta = currentRunSimits - _lastRunSimitCount;
            _lastRunSimitCount = currentRunSimits;
            if (delta > 0) AddProgress(DailyMissionType.CollectSimits, delta);
        }

        private void HandleNearMiss(int combo, int points) => AddProgress(DailyMissionType.NearMissCount, 1);
        private void HandlePowerUp(CollectibleType type) => AddProgress(DailyMissionType.CollectPowerUps, 1);
        private void HandleAbility(CharacterProfile profile) => AddProgress(DailyMissionType.UseSpecialAbility, 1);

        private void HandleGameStateChanged(GameState state)
        {
            if (state != GameState.GameOver || gameManager == null) return;
            SetMaxProgress(DailyMissionType.ReachDistanceSingleRun, Mathf.FloorToInt(gameManager.TotalDistanceMeters));
            saveManager?.Save();
            OnMissionsUpdated?.Invoke();
        }

        private void AddProgress(DailyMissionType type, int amount)
        {
            if (saveManager == null || saveManager.Data == null) return;
            var list = saveManager.Data.dailyMissions;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].type == type && !list[i].claimed)
                {
                    list[i].currentProgress = Mathf.Min(list[i].targetAmount, list[i].currentProgress + amount);
                }
            }
        }

        private void SetMaxProgress(DailyMissionType type, int value)
        {
            if (saveManager == null || saveManager.Data == null) return;
            var list = saveManager.Data.dailyMissions;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].type == type && !list[i].claimed)
                {
                    list[i].currentProgress = Mathf.Min(list[i].targetAmount, Mathf.Max(list[i].currentProgress, value));
                }
            }
        }
    }
}
