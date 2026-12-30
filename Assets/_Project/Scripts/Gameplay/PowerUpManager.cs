using System;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.World;

namespace Kornaaa.Gameplay
{
    /// <summary>
    /// 4 güçlendiricinin (Çay, Nazar Boncuğu, Mıknatıs, Halı) süre, etki ve koruma akışını yönetir.
    /// </summary>
    public sealed class PowerUpManager : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private TrackGenerator trackGenerator;
        [SerializeField] private LayerMask collectibleLayers = ~0;

        [Header("Görsel Geri Bildirim (İsteğe Bağlı Greybox Küp/Halka)")]
        [SerializeField] private GameObject nazarShieldVisual;
        [SerializeField] private GameObject carpetVisual;
        [SerializeField] private GameObject teaAuraVisual;

        public event Action<CollectibleType> OnPowerUpActivated;
        public event Action OnNazarShieldBroken;

        public bool HasNazarShield { get; private set; }
        public bool IsTeaActive => _teaTimer > 0f;
        public bool IsMagnetActive => _magnetTimer > 0f;
        public bool IsCarpetActive => _carpetTimer > 0f;
        public bool IsInvulnerable => IsTeaActive || IsCarpetActive || _graceTimer > 0f;

        public float TeaNormalized => _teaMaxDuration > 0f ? Mathf.Clamp01(_teaTimer / _teaMaxDuration) : 0f;
        public float MagnetNormalized => _magnetMaxDuration > 0f ? Mathf.Clamp01(_magnetTimer / _magnetMaxDuration) : 0f;
        public float CarpetNormalized => _carpetMaxDuration > 0f ? Mathf.Clamp01(_carpetTimer / _carpetMaxDuration) : 0f;

        public float FlightTargetHeight => Config.carpetFlightHeight;

        public float ActiveSpeedMultiplier
        {
            get
            {
                float mult = 1f;
                if (IsTeaActive) mult = Mathf.Max(mult, Config.teaSpeedMultiplier);
                if (IsCarpetActive) mult = Mathf.Max(mult, Config.carpetSpeedMultiplier);
                return mult;
            }
        }

        public int ActiveScoreMultiplier => IsTeaActive ? Config.teaScoreMultiplier : 1;

        private RunBalanceConfig Config => gameManager != null && gameManager.BalanceConfig != null
            ? gameManager.BalanceConfig
            : _fallbackConfig;

        private RunBalanceConfig _fallbackConfig;
        private float _teaTimer;
        private float _teaMaxDuration;
        private float _magnetTimer;
        private float _magnetMaxDuration;
        private float _carpetTimer;
        private float _carpetMaxDuration;
        private float _graceTimer;
        private float _skySimitSpawnTimer;

        private readonly Collider[] _magnetBuffer = new Collider[24];

        private void Awake()
        {
            _fallbackConfig = ScriptableObject.CreateInstance<RunBalanceConfig>();
            RefreshVisuals();
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset += ResetAllPowerUps;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset -= ResetAllPowerUps;
            }
        }

        private void OnDestroy()
        {
            if (_fallbackConfig != null)
            {
                Destroy(_fallbackConfig);
            }
        }

        private void Update()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            float dt = Time.deltaTime;
            bool visualsDirty = false;

            if (_graceTimer > 0f)
            {
                _graceTimer = Mathf.Max(0f, _graceTimer - dt);
            }

            if (_teaTimer > 0f)
            {
                _teaTimer -= dt;
                if (_teaTimer <= 0f)
                {
                    _teaTimer = 0f;
                    _graceTimer = Mathf.Max(_graceTimer, Config.teaEndGraceSeconds);
                    visualsDirty = true;
                }
            }

            if (_magnetTimer > 0f)
            {
                _magnetTimer = Mathf.Max(0f, _magnetTimer - dt);
                PullNearbySimits();
            }

            if (_carpetTimer > 0f)
            {
                _carpetTimer -= dt;
                UpdateCarpetSkySimits(dt);

                if (_carpetTimer <= 0f)
                {
                    _carpetTimer = 0f;
                    _graceTimer = Mathf.Max(_graceTimer, Config.carpetLandingGraceSeconds);
                    visualsDirty = true;
                }
            }

            if (visualsDirty)
            {
                RefreshVisuals();
            }
        }

        public void ActivatePowerUp(CollectibleType type)
        {
            switch (type)
            {
                case CollectibleType.Tea:
                    _teaMaxDuration = Config.teaDuration;
                    _teaTimer = _teaMaxDuration;
                    break;

                case CollectibleType.Nazar:
                    HasNazarShield = true;
                    break;

                case CollectibleType.Magnet:
                    _magnetMaxDuration = Config.magnetDuration;
                    _magnetTimer = _magnetMaxDuration;
                    break;

                case CollectibleType.Carpet:
                    _carpetMaxDuration = Config.carpetDuration;
                    _carpetTimer = _carpetMaxDuration;
                    _skySimitSpawnTimer = 0.05f;
                    break;

                default:
                    return;
            }

            RefreshVisuals();
            OnPowerUpActivated?.Invoke(type);
        }

        /// <summary>
        /// Çarpışma anında çağrılır. Nazar Boncuğu veya geçici koruma varsa çarpışmayı emer.
        /// </summary>
        public bool TryAbsorbCrash()
        {
            if (IsInvulnerable)
            {
                return true;
            }

            if (!HasNazarShield)
            {
                return false;
            }

            HasNazarShield = false;
            _graceTimer = Mathf.Max(_graceTimer, Config.nazarBreakGraceSeconds);

            if (trackGenerator != null && playerTransform != null)
            {
                float z = playerTransform.position.z;
                trackGenerator.DisableObstaclesInRange(z - 2f, z + Config.nazarShockwaveRadius);
            }

            RefreshVisuals();
            OnNazarShieldBroken?.Invoke();
            return true;
        }

        public void GrantTemporaryGrace(float seconds)
        {
            _graceTimer = Mathf.Max(_graceTimer, seconds);
        }

        public void ResetAllPowerUps()
        {
            HasNazarShield = false;
            _teaTimer = 0f;
            _magnetTimer = 0f;
            _carpetTimer = 0f;
            _graceTimer = 0f;
            _skySimitSpawnTimer = 0f;
            RefreshVisuals();
        }

        private void PullNearbySimits()
        {
            if (playerTransform == null)
            {
                return;
            }

            Vector3 center = playerTransform.position + Vector3.up * 0.9f;
            int hitCount = Physics.OverlapSphereNonAlloc(
                center,
                Config.magnetRadius,
                _magnetBuffer,
                collectibleLayers,
                QueryTriggerInteraction.Collide);

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _magnetBuffer[i];
                if (col == null)
                {
                    continue;
                }

                if (col.TryGetComponent<CollectibleItem>(out CollectibleItem item) &&
                    item.ItemType == CollectibleType.Simit)
                {
                    item.StartMagnetPull(playerTransform, Config.magnetPullSpeed);
                }
            }
        }

        private void UpdateCarpetSkySimits(float dt)
        {
            if (trackGenerator == null || playerTransform == null)
            {
                return;
            }

            _skySimitSpawnTimer -= dt;
            if (_skySimitSpawnTimer > 0f)
            {
                return;
            }

            _skySimitSpawnTimer = 0.75f;
            int lane = UnityEngine.Random.Range(-1, 2);
            float startZ = playerTransform.position.z + 24f;
            trackGenerator.SpawnSkySimitLine(lane, startZ, Config.carpetFlightHeight + 0.8f, 5);
        }

        private void RefreshVisuals()
        {
            if (nazarShieldVisual != null)
            {
                nazarShieldVisual.SetActive(HasNazarShield);
            }

            if (carpetVisual != null)
            {
                carpetVisual.SetActive(IsCarpetActive);
            }

            if (teaAuraVisual != null)
            {
                teaAuraVisual.SetActive(IsTeaActive);
            }
        }
    }
}
