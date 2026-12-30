using System;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.World;

namespace Kornaaa.Player
{
    /// <summary>
    /// Aktif karakteri, kozmetik kostümünü ve özel yetenek etkilerini (Necmi süzülüş,
    /// Kadir engel devirme, Bebe süper zıplama, Abla mahalle popüleri) yönetir.
    /// </summary>
    public sealed class CharacterAbilityController : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SwipeInputReader inputReader;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private Transform playerVisualMount;
        [SerializeField] private Renderer fallbackPlayerRenderer;
        [SerializeField] private Transform chaserVisualMount;
        [SerializeField] private LayerMask collectibleLayers = ~0;

        [Header("Karakter Kadrosu")]
        [SerializeField] private CharacterProfile[] availableCharacters;

        [Header("Yetenek Parametreleri")]
        [SerializeField] private float necmiGlideHeight = 2.65f;
        [SerializeField] private int kadirSmashBonusSimits = 3;
        [SerializeField] private int kadirSmashBonusScore = 100;
        [SerializeField] private float bebeJumpMultiplier = 1.45f;
        [SerializeField] private float bebeLandPullRadius = 8.5f;
        [SerializeField] private float ablaSpeedMultiplier = 1.22f;
        [SerializeField] private float ablaMagnetRadius = 13.5f;

        public event Action<CharacterProfile> OnAbilityActivated;
        public event Action<CharacterProfile> OnCharacterLoaded;

        public CharacterProfile ActiveProfile { get; private set; }
        public CharacterProfile[] AvailableCharacters => availableCharacters;
        public bool IsAbilityActive => _abilityTimer > 0f;
        public float AbilityRemaining01 => _abilityDuration > 0f ? Mathf.Clamp01(_abilityTimer / _abilityDuration) : 0f;

        public bool IsWingGliding => IsAbilityActive && ActiveProfile != null &&
                                     ActiveProfile.abilityType == CharacterAbilityType.NecmiWingGlide;

        public bool IsHeavyDashing => IsAbilityActive && ActiveProfile != null &&
                                      ActiveProfile.abilityType == CharacterAbilityType.KadirHeavyDash;

        public bool IsSuperJumping => IsAbilityActive && ActiveProfile != null &&
                                      ActiveProfile.abilityType == CharacterAbilityType.BebeSuperJump;

        public bool IsPopularFlowing => IsAbilityActive && ActiveProfile != null &&
                                        ActiveProfile.abilityType == CharacterAbilityType.AblaPopularFlow;

        public float GlideTargetHeight => necmiGlideHeight;
        public float JumpForceMultiplier => IsSuperJumping ? bebeJumpMultiplier : 1f;
        public float SpeedMultiplier => IsPopularFlowing ? ablaSpeedMultiplier : 1f;
        public int NearMissBonusMultiplier => IsPopularFlowing ? 2 : 1;

        private float _abilityTimer;
        private float _abilityDuration;
        private GameObject _spawnedCharacterVisual;
        private GameObject _spawnedChaserVisual;
        private readonly Collider[] _simitPullBuffer = new Collider[24];

        private void OnEnable()
        {
            if (inputReader != null) inputReader.OnDoubleTap += TryActivateAbility;
            if (gameManager != null) gameManager.OnRunReset += ResetAbility;
        }

        private void OnDisable()
        {
            if (inputReader != null) inputReader.OnDoubleTap -= TryActivateAbility;
            if (gameManager != null) gameManager.OnRunReset -= ResetAbility;
        }

        private void Start()
        {
            if (ActiveProfile == null && availableCharacters != null && availableCharacters.Length > 0)
            {
                LoadCharacter(availableCharacters[0].characterId, string.Empty);
            }
        }

        private void Update()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            if (_abilityTimer <= 0f)
            {
                return;
            }

            _abilityTimer -= Time.deltaTime;

            if (IsPopularFlowing)
            {
                PullSimitsInRadius(ablaMagnetRadius, 36f);
            }

            if (_abilityTimer <= 0f)
            {
                _abilityTimer = 0f;
                // Yetenek bittiğinde kısa güvenli geçiş koruması
                powerUpManager?.GrantTemporaryGrace(0.9f);
            }
        }

        public CharacterProfile GetProfile(CharacterId id)
        {
            if (availableCharacters == null) return null;
            for (int i = 0; i < availableCharacters.Length; i++)
            {
                if (availableCharacters[i] != null && availableCharacters[i].characterId == id)
                {
                    return availableCharacters[i];
                }
            }

            return availableCharacters.Length > 0 ? availableCharacters[0] : null;
        }

        public void LoadCharacter(CharacterId id, string selectedCostumeId)
        {
            CharacterProfile profile = GetProfile(id);
            if (profile == null)
            {
                return;
            }

            ActiveProfile = profile;
            ApplyCharacterVisuals(profile, selectedCostumeId);
            OnCharacterLoaded?.Invoke(profile);
        }

        public void TryActivateAbility()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing || ActiveProfile == null)
            {
                return;
            }

            if (IsAbilityActive)
            {
                return;
            }

            if (!gameManager.TryConsumeFullAbilityCharge())
            {
                return;
            }

            _abilityDuration = Mathf.Max(1f, ActiveProfile.abilityDuration);
            _abilityTimer = _abilityDuration;
            OnAbilityActivated?.Invoke(ActiveProfile);
        }

        /// <summary>
        /// Hırt Kadir'in Mahalle Dalışı sırasında hafif/orta engeli devirip simit kazandırır.
        /// </summary>
        public bool TrySmashObstacle(SimpleObstacle obstacle)
        {
            if (!IsHeavyDashing || obstacle == null || !obstacle.IsLightObstacle)
            {
                return false;
            }

            obstacle.SetTemporarilyDisabled();
            gameManager?.AddSimit(kadirSmashBonusSimits);
            gameManager?.AddBonusScore(kadirSmashBonusScore);
            return true;
        }

        /// <summary>
        /// Mahallenin Bebesi Süper Zıplayış yeteneğindeyken yere indiğinde yakındaki simitleri çeker.
        /// </summary>
        public void NotifyPlayerLanded()
        {
            if (IsSuperJumping)
            {
                PullSimitsInRadius(bebeLandPullRadius, 34f);
            }
        }

        public void ResetAbility()
        {
            _abilityTimer = 0f;
            _abilityDuration = 0f;
        }

        private void PullSimitsInRadius(float radius, float pullSpeed)
        {
            Vector3 center = transform.position + Vector3.up * 0.9f;
            int count = Physics.OverlapSphereNonAlloc(
                center,
                radius,
                _simitPullBuffer,
                collectibleLayers,
                QueryTriggerInteraction.Collide);

            for (int i = 0; i < count; i++)
            {
                Collider col = _simitPullBuffer[i];
                if (col != null && col.TryGetComponent<CollectibleItem>(out CollectibleItem item) &&
                    item.ItemType == CollectibleType.Simit)
                {
                    item.StartMagnetPull(transform, pullSpeed);
                }
            }
        }

        private void ApplyCharacterVisuals(CharacterProfile profile, string costumeId)
        {
            Color chosenColor = profile.placeholderColor;
            GameObject modelPrefab = profile.characterModelPrefab;

            if (!string.IsNullOrEmpty(costumeId) && profile.costumes != null)
            {
                for (int i = 0; i < profile.costumes.Length; i++)
                {
                    CostumeDefinition c = profile.costumes[i];
                    if (c != null && c.costumeId == costumeId)
                    {
                        chosenColor = c.tintColor;
                        if (c.optionalModelOverride != null) modelPrefab = c.optionalModelOverride;
                        break;
                    }
                }
            }

            if (_spawnedCharacterVisual != null)
            {
                Destroy(_spawnedCharacterVisual);
                _spawnedCharacterVisual = null;
            }

            if (modelPrefab != null && playerVisualMount != null)
            {
                _spawnedCharacterVisual = Instantiate(modelPrefab, playerVisualMount);
                _spawnedCharacterVisual.transform.localPosition = Vector3.zero;
                _spawnedCharacterVisual.transform.localRotation = Quaternion.identity;
                if (fallbackPlayerRenderer != null) fallbackPlayerRenderer.enabled = false;
            }
            else if (fallbackPlayerRenderer != null)
            {
                fallbackPlayerRenderer.enabled = true;
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                fallbackPlayerRenderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", chosenColor);
                fallbackPlayerRenderer.SetPropertyBlock(block);
            }

            if (_spawnedChaserVisual != null)
            {
                Destroy(_spawnedChaserVisual);
                _spawnedChaserVisual = null;
            }

            if (profile.chaserModelPrefab != null && chaserVisualMount != null)
            {
                _spawnedChaserVisual = Instantiate(profile.chaserModelPrefab, chaserVisualMount);
                _spawnedChaserVisual.transform.localPosition = Vector3.zero;
                _spawnedChaserVisual.transform.localRotation = Quaternion.identity;
            }
        }
    }
}
