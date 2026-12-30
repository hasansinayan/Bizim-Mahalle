using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.Audio
{
    /// <summary>
    /// Müzik, özgün SFX ve sıfırdan kaydedilen aile karakter/kovalayan seslendirmelerini
    /// çakışmadan (cooldown kontrollü) oynatan ses yöneticisi.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        [Header("Ses Kanalları")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource voiceSource;

        [Header("Sistem Bağlantıları")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private CharacterAbilityController abilityController;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private NearMissDetector nearMissDetector;

        [Header("Müzik ve Ortak SFX Yuvaları (CC0 / Özgün)")]
        [SerializeField] private AudioClip gameplayBgm;
        [SerializeField] private AudioClip sfxSimitPickup;
        [SerializeField] private AudioClip sfxPowerUpPickup;
        [SerializeField] private AudioClip sfxNazarBreak;
        [SerializeField] private AudioClip sfxNearMiss;
        [SerializeField] private AudioClip sfxDolmusHorn;
        [SerializeField] private AudioClip sfxCrash;
        [SerializeField] private AudioClip sfxUiClick;

        [Header("Replik Çakışma Koruması")]
        [SerializeField] private float voiceCooldownSeconds = 1.6f;

        public bool IsMusicMuted { get; private set; }
        public bool IsSfxMuted { get; private set; }
        public bool IsVoiceMuted { get; private set; }

        private float _lastVoiceTime = -10f;
        private GameState _previousState = GameState.Ready;

        private void Awake()
        {
            if (sfxSimitPickup == null) sfxSimitPickup = ProceduralAudioFactory.CreateSimitPickup();
            if (sfxPowerUpPickup == null) sfxPowerUpPickup = ProceduralAudioFactory.CreatePowerUpPickup();
            if (sfxNazarBreak == null) sfxNazarBreak = ProceduralAudioFactory.CreateNazarBreak();
            if (sfxNearMiss == null) sfxNearMiss = ProceduralAudioFactory.CreateNearMiss();
            if (sfxDolmusHorn == null) sfxDolmusHorn = ProceduralAudioFactory.CreateDolmusHorn();
            if (sfxCrash == null) sfxCrash = ProceduralAudioFactory.CreateCrash();
            if (sfxUiClick == null) sfxUiClick = ProceduralAudioFactory.CreateUiClick();
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged += HandleGameStateChanged;
                gameManager.OnSimitCountChanged += HandleSimitChanged;
            }

            if (playerController != null) playerController.OnSideBump += HandleSideBump;
            if (abilityController != null) abilityController.OnAbilityActivated += HandleAbilityActivated;
            if (powerUpManager != null)
            {
                powerUpManager.OnPowerUpActivated += HandlePowerUpActivated;
                powerUpManager.OnNazarShieldBroken += HandleNazarBroken;
            }

            if (nearMissDetector != null) nearMissDetector.OnNearMissAwarded += HandleNearMiss;
            DolmusLaneChanger.OnDolmusSignalWarning += HandleDolmusHorn;
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged -= HandleGameStateChanged;
                gameManager.OnSimitCountChanged -= HandleSimitChanged;
            }

            if (playerController != null) playerController.OnSideBump -= HandleSideBump;
            if (abilityController != null) abilityController.OnAbilityActivated -= HandleAbilityActivated;
            if (powerUpManager != null)
            {
                powerUpManager.OnPowerUpActivated -= HandlePowerUpActivated;
                powerUpManager.OnNazarShieldBroken -= HandleNazarBroken;
            }

            if (nearMissDetector != null) nearMissDetector.OnNearMissAwarded -= HandleNearMiss;
            DolmusLaneChanger.OnDolmusSignalWarning -= HandleDolmusHorn;
        }

        private void Start()
        {
            if (bgmSource != null && gameplayBgm != null && !bgmSource.isPlaying)
            {
                bgmSource.clip = gameplayBgm;
                bgmSource.loop = true;
                bgmSource.Play();
            }
        }

        public void ApplyMuteSettings(bool musicMuted, bool sfxMuted, bool voiceMuted)
        {
            IsMusicMuted = musicMuted;
            IsSfxMuted = sfxMuted;
            IsVoiceMuted = voiceMuted;

            if (bgmSource != null) bgmSource.mute = musicMuted;
            if (sfxSource != null) sfxSource.mute = sfxMuted;
            if (voiceSource != null) voiceSource.mute = voiceMuted;
        }

        public void PlayUiClick() => PlaySfx(sfxUiClick, 0.8f);

        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (IsSfxMuted || sfxSource == null || clip == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayVoiceClip(AudioClip[] pool, bool forceInterrupt = false)
        {
            if (IsVoiceMuted || voiceSource == null || pool == null || pool.Length == 0)
            {
                return;
            }

            if (!forceInterrupt && Time.unscaledTime - _lastVoiceTime < voiceCooldownSeconds)
            {
                return;
            }

            AudioClip clip = pool[Random.Range(0, pool.Length)];
            if (clip == null) return;

            voiceSource.Stop();
            voiceSource.clip = clip;
            voiceSource.Play();
            _lastVoiceTime = Time.unscaledTime;
        }

        private void HandleGameStateChanged(GameState state)
        {
            CharacterProfile profile = abilityController != null ? abilityController.ActiveProfile : null;

            if (state == GameState.Playing && _previousState != GameState.Playing && profile != null)
            {
                PlayVoiceClip(profile.startVoiceClips, forceInterrupt: true);
            }
            else if (state == GameState.GameOver)
            {
                PlaySfx(sfxCrash, 1f);
                if (profile != null)
                {
                    // %50 karakterin yakalanma repliği, %50 kovalayanın yakalama repliği
                    bool playChaser = profile.chaserCatchClips != null && profile.chaserCatchClips.Length > 0 && Random.value < 0.5f;
                    PlayVoiceClip(playChaser ? profile.chaserCatchClips : profile.gameOverVoiceClips, forceInterrupt: true);
                }
            }

            _previousState = state;
        }

        private void HandleSimitChanged(int count)
        {
            if (count > 0) PlaySfx(sfxSimitPickup, 0.65f);
        }

        private void HandleSideBump()
        {
            CharacterProfile profile = abilityController != null ? abilityController.ActiveProfile : null;
            if (profile == null) return;

            bool playChaser = profile.chaserApproachClips != null && profile.chaserApproachClips.Length > 0 && Random.value < 0.45f;
            PlayVoiceClip(playChaser ? profile.chaserApproachClips : profile.stumbleVoiceClips);
        }

        private void HandleAbilityActivated(CharacterProfile profile)
        {
            PlaySfx(sfxPowerUpPickup, 0.9f);
            if (profile != null) PlayVoiceClip(profile.abilityVoiceClips, forceInterrupt: true);
        }

        private void HandlePowerUpActivated(CollectibleType type) => PlaySfx(sfxPowerUpPickup, 0.85f);
        private void HandleNazarBroken() => PlaySfx(sfxNazarBreak, 1f);
        private void HandleDolmusHorn() => PlaySfx(sfxDolmusHorn, 0.75f);

        private void HandleNearMiss(int combo, int points)
        {
            PlaySfx(sfxNearMiss, 0.8f);
            CharacterProfile profile = abilityController != null ? abilityController.ActiveProfile : null;
            if (profile != null && combo >= 2)
            {
                PlayVoiceClip(profile.nearMissVoiceClips);
            }
        }
    }
}
