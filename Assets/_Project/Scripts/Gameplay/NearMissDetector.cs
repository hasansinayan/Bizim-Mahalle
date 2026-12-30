using System;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.Gameplay
{
    /// <summary>
    /// Engele kıl payı mesafeden kurtulunduğunda (şerit değişimi, son an zıplama/eğilme)
    /// sıfır GC allocation ile kombo bonusu ve yetenek barı kazandırır.
    /// </summary>
    public sealed class NearMissDetector : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private CharacterAbilityController abilityController;
        [SerializeField] private LayerMask obstacleLayers = ~0;

        [Header("Algılama Penceresi")]
        [SerializeField] private Vector3 detectionHalfExtents = new Vector3(1.0f, 1.15f, 1.1f);
        [SerializeField] private float recentDodgeWindow = 0.45f;
        [SerializeField] private float confirmDelaySeconds = 0.12f;

        public event Action<int, int> OnNearMissAwarded; // (comboCount, awardedPoints)

        private struct PendingAward
        {
            public bool Active;
            public float ConfirmTime;
        }

        private readonly Collider[] _overlapBuffer = new Collider[8];
        private readonly int[] _recentObstacleIds = new int[16];
        private readonly PendingAward[] _pendingAwards = new PendingAward[4];

        private int _recentWriteIndex;
        private int _comboCount;
        private float _comboExpireTime;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset += ResetDetector;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset -= ResetDetector;
            }
        }

        private void Update()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            ProcessPendingAwards();

            if (powerUpManager != null && powerUpManager.IsCarpetActive)
            {
                return;
            }

            if (playerController == null)
            {
                return;
            }

            if (Time.time - playerController.LastDodgeActionTime > recentDodgeWindow)
            {
                return;
            }

            Vector3 boxCenter = playerController.transform.position + Vector3.up * 0.95f;
            int hitCount = Physics.OverlapBoxNonAlloc(
                boxCenter,
                detectionHalfExtents,
                _overlapBuffer,
                Quaternion.identity,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _overlapBuffer[i];
                if (col == null || col.transform.IsChildOf(playerController.transform))
                {
                    continue;
                }

                SimpleObstacle obstacle = col.GetComponentInParent<SimpleObstacle>();
                if (obstacle == null || obstacle.IsTemporarilyDisabled)
                {
                    continue;
                }

                int id = obstacle.GetInstanceID();
                if (WasRecentlyCounted(id))
                {
                    continue;
                }

                MarkObstacleCounted(id);
                QueuePendingAward();
            }
        }

        public void ResetDetector()
        {
            _comboCount = 0;
            _comboExpireTime = 0f;
            _recentWriteIndex = 0;

            for (int i = 0; i < _recentObstacleIds.Length; i++)
            {
                _recentObstacleIds[i] = 0;
            }

            for (int i = 0; i < _pendingAwards.Length; i++)
            {
                _pendingAwards[i].Active = false;
            }
        }

        private bool WasRecentlyCounted(int id)
        {
            for (int i = 0; i < _recentObstacleIds.Length; i++)
            {
                if (_recentObstacleIds[i] == id)
                {
                    return true;
                }
            }

            return false;
        }

        private void MarkObstacleCounted(int id)
        {
            _recentObstacleIds[_recentWriteIndex] = id;
            _recentWriteIndex = (_recentWriteIndex + 1) % _recentObstacleIds.Length;
        }

        private void QueuePendingAward()
        {
            for (int i = 0; i < _pendingAwards.Length; i++)
            {
                if (!_pendingAwards[i].Active)
                {
                    _pendingAwards[i].Active = true;
                    _pendingAwards[i].ConfirmTime = Time.time + confirmDelaySeconds;
                    return;
                }
            }
        }

        private void ProcessPendingAwards()
        {
            float now = Time.time;
            for (int i = 0; i < _pendingAwards.Length; i++)
            {
                if (!_pendingAwards[i].Active || now < _pendingAwards[i].ConfirmTime)
                {
                    continue;
                }

                _pendingAwards[i].Active = false;
                AwardNearMiss();
            }
        }

        private void AwardNearMiss()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            RunBalanceConfig cfg = gameManager.BalanceConfig;
            float comboWindow = cfg != null ? cfg.nearMissComboWindow : 3.5f;
            int maxCombo = cfg != null ? cfg.maxNearMissCombo : 5;
            int baseScore = cfg != null ? cfg.nearMissBaseScore : 75;
            float abilityGain = cfg != null ? cfg.abilityChargePerNearMiss : 0.14f;

            if (Time.time <= _comboExpireTime)
            {
                _comboCount = Mathf.Min(maxCombo, _comboCount + 1);
            }
            else
            {
                _comboCount = 1;
            }

            _comboExpireTime = Time.time + comboWindow;
            int abilityMult = abilityController != null ? abilityController.NearMissBonusMultiplier : 1;
            int points = baseScore * _comboCount * abilityMult;

            gameManager.AddBonusScore(points);
            gameManager.AddAbilityCharge(abilityGain);
            OnNearMissAwarded?.Invoke(_comboCount, points);
        }
    }
}
