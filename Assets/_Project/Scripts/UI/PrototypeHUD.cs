using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.UI
{
    /// <summary>
    /// Tam oyun içi HUD: skor, mesafe, simit, hız, FPS, 4 güçlendirici göstergesi,
    /// özel yetenek barı + butonu, aktif biyom başlığı, yerelleştirilmiş kıl payı bildirimi
    /// ve ilk 30 sn yazısız eğitim ikonları.
    /// </summary>
    public sealed class PrototypeHUD : MonoBehaviour
    {
        [Header("Sistem Referansları")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private CharacterAbilityController abilityController;
        [SerializeField] private NearMissDetector nearMissDetector;
        [SerializeField] private OnboardingController onboardingController;
        [SerializeField] private BiomeManager biomeManager;

        [Header("Üst HUD Metinleri")]
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text simitText;
        [SerializeField] private TMP_Text speedText;
        [SerializeField] private TMP_Text fpsText;
        [SerializeField] private TMP_Text biomeBannerText;

        [Header("Özel Yetenek Barı ve Butonu")]
        [SerializeField] private Image abilityBarFill;
        [SerializeField] private Button abilityButton;

        [Header("Güçlendirici Göstergeleri")]
        [SerializeField] private Image teaBarFill;
        [SerializeField] private Image magnetBarFill;
        [SerializeField] private Image carpetBarFill;
        [SerializeField] private GameObject nazarBadge;

        [Header("Kıl Payı (Near-Miss) Bildirimi")]
        [SerializeField] private TMP_Text nearMissText;
        [SerializeField] private float nearMissShowDuration = 1.1f;

        [Header("Yazısız Eğitim İkonları")]
        [SerializeField] private RectTransform swipeHorizontalIcon;
        [SerializeField] private RectTransform swipeUpIcon;
        [SerializeField] private RectTransform swipeDownIcon;

        [Header("Oyun Sonu Metni (İsteğe Bağlı)")]
        [SerializeField] private TMP_Text finalDistanceText;

        private int _lastMeters = -1;
        private int _lastScore = -1;
        private int _lastSimits = -1;
        private int _lastSpeedTenths = -1;

        private float _fpsAccumulator;
        private int _fpsFrameCount;
        private float _fpsTimer;
        private float _nearMissHideTimer;
        private float _biomeBannerHideTimer;
        private OnboardingPromptType _activePrompt = OnboardingPromptType.None;

        private void OnEnable()
        {
            if (gameManager != null) gameManager.OnGameStateChanged += HandleGameStateChanged;
            if (nearMissDetector != null) nearMissDetector.OnNearMissAwarded += HandleNearMissAwarded;
            if (onboardingController != null) onboardingController.OnPromptChanged += HandleOnboardingPromptChanged;
            if (biomeManager != null) biomeManager.OnBiomeChanged += HandleBiomeChanged;
            if (abilityButton != null) abilityButton.onClick.AddListener(OnAbilityButtonClicked);
        }

        private void OnDisable()
        {
            if (gameManager != null) gameManager.OnGameStateChanged -= HandleGameStateChanged;
            if (nearMissDetector != null) nearMissDetector.OnNearMissAwarded -= HandleNearMissAwarded;
            if (onboardingController != null) onboardingController.OnPromptChanged -= HandleOnboardingPromptChanged;
            if (biomeManager != null) biomeManager.OnBiomeChanged -= HandleBiomeChanged;
            if (abilityButton != null) abilityButton.onClick.RemoveListener(OnAbilityButtonClicked);
        }

        private void Start()
        {
            if (nearMissText != null) nearMissText.gameObject.SetActive(false);
            if (biomeBannerText != null) biomeBannerText.gameObject.SetActive(false);
            HandleOnboardingPromptChanged(OnboardingPromptType.None);
            UpdateRunMetrics(force: true);
            UpdatePowerUpAndAbilityHud();
        }

        private void Update()
        {
            UpdateFpsCounter();
            UpdatePopups();
            AnimateOnboardingIcon();

            if (gameManager != null && gameManager.CurrentState == GameState.Playing)
            {
                UpdateRunMetrics(force: false);
                UpdatePowerUpAndAbilityHud();
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.GameOver && finalDistanceText != null && gameManager != null)
            {
                finalDistanceText.SetText(
                    "Skor: {0}\nMesafe: {1} m | Simit: {2}",
                    gameManager.CurrentScore,
                    Mathf.FloorToInt(gameManager.TotalDistanceMeters),
                    gameManager.RunSimitCount);
            }
            else if (state == GameState.Playing)
            {
                UpdateRunMetrics(force: true);
                UpdatePowerUpAndAbilityHud();
            }
        }

        private void HandleBiomeChanged(BiomeProfile profile)
        {
            if (biomeBannerText == null || profile == null) return;
            string name = LocalizationManager.Instance != null
                ? LocalizationManager.Instance.Get(profile.nameKey)
                : profile.biomeId.ToString();

            biomeBannerText.gameObject.SetActive(true);
            biomeBannerText.text = name;
            _biomeBannerHideTimer = 2.4f;
        }

        private void HandleNearMissAwarded(int combo, int points)
        {
            if (nearMissText == null) return;
            string label = LocalizationManager.Instance != null
                ? LocalizationManager.Instance.Get("near_miss")
                : "KIL PAYI";

            nearMissText.gameObject.SetActive(true);
            nearMissText.text = $"{label} x{combo}! +{points}";
            _nearMissHideTimer = nearMissShowDuration;
        }

        private void HandleOnboardingPromptChanged(OnboardingPromptType prompt)
        {
            _activePrompt = prompt;
            if (swipeHorizontalIcon != null) swipeHorizontalIcon.gameObject.SetActive(prompt == OnboardingPromptType.SwipeHorizontal);
            if (swipeUpIcon != null) swipeUpIcon.gameObject.SetActive(prompt == OnboardingPromptType.SwipeUp);
            if (swipeDownIcon != null) swipeDownIcon.gameObject.SetActive(prompt == OnboardingPromptType.SwipeDown);
        }

        private void AnimateOnboardingIcon()
        {
            if (_activePrompt == OnboardingPromptType.None) return;

            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 8f) * 0.14f;
            Vector3 scale = new Vector3(pulse, pulse, 1f);

            if (_activePrompt == OnboardingPromptType.SwipeHorizontal && swipeHorizontalIcon != null)
                swipeHorizontalIcon.localScale = scale;
            else if (_activePrompt == OnboardingPromptType.SwipeUp && swipeUpIcon != null)
                swipeUpIcon.localScale = scale;
            else if (_activePrompt == OnboardingPromptType.SwipeDown && swipeDownIcon != null)
                swipeDownIcon.localScale = scale;
        }

        private void UpdatePopups()
        {
            float dt = Time.unscaledDeltaTime;

            if (_nearMissHideTimer > 0f)
            {
                _nearMissHideTimer -= dt;
                if (_nearMissHideTimer <= 0f && nearMissText != null)
                    nearMissText.gameObject.SetActive(false);
            }

            if (_biomeBannerHideTimer > 0f)
            {
                _biomeBannerHideTimer -= dt;
                if (_biomeBannerHideTimer <= 0f && biomeBannerText != null)
                    biomeBannerText.gameObject.SetActive(false);
            }
        }

        private void UpdateRunMetrics(bool force)
        {
            if (gameManager == null) return;

            int meters = Mathf.FloorToInt(gameManager.TotalDistanceMeters);
            if (force || meters != _lastMeters)
            {
                _lastMeters = meters;
                if (distanceText != null) distanceText.SetText("{0} m", meters);
            }

            int score = gameManager.CurrentScore;
            if (force || score != _lastScore)
            {
                _lastScore = score;
                if (scoreText != null) scoreText.SetText("{0}", score);
            }

            int simits = gameManager.RunSimitCount;
            if (force || simits != _lastSimits)
            {
                _lastSimits = simits;
                if (simitText != null) simitText.SetText("Simit: {0}", simits);
            }

            int speedTenths = Mathf.RoundToInt(gameManager.CurrentSpeed * 10f);
            if (force || speedTenths != _lastSpeedTenths)
            {
                _lastSpeedTenths = speedTenths;
                if (speedText != null) speedText.SetText("{0:1} m/s", gameManager.CurrentSpeed);
            }
        }

        private void UpdatePowerUpAndAbilityHud()
        {
            if (powerUpManager != null)
            {
                SetBarFill(teaBarFill, powerUpManager.TeaNormalized);
                SetBarFill(magnetBarFill, powerUpManager.MagnetNormalized);
                SetBarFill(carpetBarFill, powerUpManager.CarpetNormalized);
                if (nazarBadge != null) nazarBadge.SetActive(powerUpManager.HasNazarShield);
            }

            if (abilityBarFill != null && gameManager != null)
            {
                float fill = abilityController != null && abilityController.IsAbilityActive
                    ? abilityController.AbilityRemaining01
                    : gameManager.AbilityCharge01;
                abilityBarFill.fillAmount = fill;
            }

            if (abilityButton != null && gameManager != null)
            {
                bool ready = gameManager.AbilityCharge01 >= 0.999f &&
                             (abilityController == null || !abilityController.IsAbilityActive);
                abilityButton.interactable = ready;
            }
        }

        private static void SetBarFill(Image bar, float normalizedValue)
        {
            if (bar == null) return;
            bool visible = normalizedValue > 0.001f;
            if (bar.gameObject.activeSelf != visible) bar.gameObject.SetActive(visible);
            if (visible) bar.fillAmount = normalizedValue;
        }

        private void UpdateFpsCounter()
        {
            if (fpsText == null) return;

            _fpsAccumulator += Time.unscaledDeltaTime;
            _fpsFrameCount++;
            _fpsTimer += Time.unscaledDeltaTime;

            if (_fpsTimer >= 0.5f)
            {
                int fps = Mathf.RoundToInt(_fpsFrameCount / Mathf.Max(0.0001f, _fpsAccumulator));
                fpsText.SetText("{0} FPS", fps);
                _fpsAccumulator = 0f;
                _fpsFrameCount = 0;
                _fpsTimer = 0f;
            }
        }

        private void OnAbilityButtonClicked()
        {
            abilityController?.TryActivateAbility();
        }
    }
}
