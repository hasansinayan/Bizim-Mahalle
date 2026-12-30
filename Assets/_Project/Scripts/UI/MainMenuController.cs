using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Kornaaa.Audio;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.Meta;
using Kornaaa.Monetization;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.UI
{
    /// <summary>
    /// Ana Menü, Mağaza, Günlük Görevler, Bölüm Koleksiyonu, Ayarlar, Duraklatma ve
    /// Oyun Sonu (Devam Et / 2x Simit ödüllü reklam) panellerinin tamamını tek yerden yönetir.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Sistem Referansları")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SaveManager saveManager;
        [SerializeField] private DailyMissionManager missionManager;
        [SerializeField] private ShopAndCollectionManager shopManager;
        [SerializeField] private LeaderboardManager leaderboardManager;
        [SerializeField] private AdsAndConsentManager adsManager;
        [SerializeField] private IAPManager iapManager;
        [SerializeField] private LocalizationManager localizationManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private TrackGenerator trackGenerator;
        [SerializeField] private Transform playerTransform;

        [Header("Paneller")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private GameObject missionsPanel;
        [SerializeField] private GameObject biomesPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;

        [Header("Üst Bilgi ve Oyun Sonu")]
        [SerializeField] private TMP_Text walletSimitText;
        [SerializeField] private TMP_Text bestScoreText;
        [SerializeField] private TMP_Text missionsSummaryText;
        [SerializeField] private Button reviveAdButton;
        [SerializeField] private Button doubleSimitAdButton;
        [SerializeField] private Button noAdsButton;

        private bool _usedReviveThisRun;
        private bool _usedDoubleSimitThisRun;
        private bool _countedRunAlready;
        private int _bankedRunSimits;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged += HandleGameStateChanged;
                gameManager.OnRunReset += HandleRunReset;
            }

            if (saveManager != null) saveManager.OnSaveDataChanged += RefreshWalletAndSummaries;
            if (missionManager != null) missionManager.OnMissionsUpdated += RefreshMissionsSummary;
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged -= HandleGameStateChanged;
                gameManager.OnRunReset -= HandleRunReset;
            }

            if (saveManager != null) saveManager.OnSaveDataChanged -= RefreshWalletAndSummaries;
            if (missionManager != null) missionManager.OnMissionsUpdated -= RefreshMissionsSummary;
        }

        private void Start()
        {
            ShowOnlyPanel(mainMenuPanel);
            RefreshWalletAndSummaries();
            RefreshMissionsSummary();
        }

        // --- Ana Menü Butonları ---
        public void OnClickPlay()
        {
            audioManager?.PlayUiClick();
            HideAllPanels();
            gameManager?.RestartRun();
        }

        public void OnClickOpenShop() { audioManager?.PlayUiClick(); ShowOnlyPanel(shopPanel); }
        public void OnClickOpenMissions() { audioManager?.PlayUiClick(); RefreshMissionsSummary(); ShowOnlyPanel(missionsPanel); }
        public void OnClickOpenBiomes() { audioManager?.PlayUiClick(); ShowOnlyPanel(biomesPanel); }
        public void OnClickOpenSettings() { audioManager?.PlayUiClick(); ShowOnlyPanel(settingsPanel); }
        public void OnClickLeaderboard() { audioManager?.PlayUiClick(); leaderboardManager?.OpenLeaderboardUI(); }
        public void OnClickBackToMenu()
        {
            audioManager?.PlayUiClick();
            gameManager?.ReturnToMenu();
            ShowOnlyPanel(mainMenuPanel);
            RefreshWalletAndSummaries();
        }

        // --- Duraklatma ---
        public void OnClickPause()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing) return;
            audioManager?.PlayUiClick();
            gameManager.SetPaused(true);
            ShowOnlyPanel(pausePanel);
        }

        public void OnClickResume()
        {
            audioManager?.PlayUiClick();
            HideAllPanels();
            gameManager?.SetPaused(false);
        }

        // --- Oyun Sonu Ödüllü Reklamlar ---
        public void OnClickReviveWithAd()
        {
            if (_usedReviveThisRun || adsManager == null || gameManager == null) return;
            audioManager?.PlayUiClick();

            adsManager.ShowRewardedAd(onRewardEarned: () =>
            {
                _usedReviveThisRun = true;
                HideAllPanels();
                if (trackGenerator != null && playerTransform != null)
                {
                    float z = playerTransform.position.z;
                    trackGenerator.DisableObstaclesInRange(z - 4f, z + 26f);
                }

                powerUpManager?.GrantTemporaryGrace(2.2f);
                gameManager.ReviveRun();
            });
        }

        public void OnClickDoubleSimitWithAd()
        {
            if (_usedDoubleSimitThisRun || adsManager == null || gameManager == null || saveManager == null) return;
            audioManager?.PlayUiClick();

            int bonusSimits = gameManager.RunSimitCount;
            if (bonusSimits <= 0) return;

            adsManager.ShowRewardedAd(onRewardEarned: () =>
            {
                _usedDoubleSimitThisRun = true;
                saveManager.AddBonusSimits(bonusSimits);
                if (doubleSimitAdButton != null) doubleSimitAdButton.interactable = false;
                RefreshWalletAndSummaries();
            });
        }

        // --- Karakter / Bölüm / Görev / Ayarlar Yardımcıları (Unity Button OnClick için) ---
        public void OnClickSelectOrBuyCharacter(int characterId) => shopManager?.TryUnlockOrSelectCharacter((CharacterId)characterId);
        public void OnClickSelectBiome(int biomeId) => shopManager?.TrySelectStartingBiome((BiomeId)biomeId);
        public void OnClickClaimMission(int index) { missionManager?.TryClaimMissionReward(index); RefreshMissionsSummary(); }
        public void OnClickBuyNoAds() => iapManager?.BuyNoAds();
        public void OnClickRestorePurchases() => iapManager?.RestorePurchases();
        public void OnClickPrivacyOptions() => adsManager?.OpenPrivacyOptionsForm();

        public void OnClickToggleLanguage()
        {
            audioManager?.PlayUiClick();
            localizationManager?.ToggleLanguage();
            if (saveManager != null && localizationManager != null)
            {
                saveManager.Data.languageCode = localizationManager.CurrentLanguage;
                saveManager.Save();
            }

            RefreshMissionsSummary();
        }

        public void OnClickToggleMusic()
        {
            if (saveManager == null || audioManager == null) return;
            saveManager.Data.musicMuted = !saveManager.Data.musicMuted;
            audioManager.ApplyMuteSettings(saveManager.Data.musicMuted, saveManager.Data.sfxMuted, saveManager.Data.voiceMuted);
            saveManager.Save();
        }

        public void OnClickToggleSfx()
        {
            if (saveManager == null || audioManager == null) return;
            saveManager.Data.sfxMuted = !saveManager.Data.sfxMuted;
            audioManager.ApplyMuteSettings(saveManager.Data.musicMuted, saveManager.Data.sfxMuted, saveManager.Data.voiceMuted);
            saveManager.Save();
        }

        public void OnClickToggleVoice()
        {
            if (saveManager == null || audioManager == null) return;
            saveManager.Data.voiceMuted = !saveManager.Data.voiceMuted;
            audioManager.ApplyMuteSettings(saveManager.Data.musicMuted, saveManager.Data.sfxMuted, saveManager.Data.voiceMuted);
            saveManager.Save();
        }

        private void HandleRunReset()
        {
            _usedReviveThisRun = false;
            _usedDoubleSimitThisRun = false;
            _countedRunAlready = false;
            _bankedRunSimits = 0;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Playing)
            {
                HideAllPanels();
                return;
            }

            if (state == GameState.Ready)
            {
                ShowOnlyPanel(mainMenuPanel);
                return;
            }

            if (state == GameState.GameOver)
            {
                if (saveManager != null && gameManager != null)
                {
                    int finalScore = gameManager.CurrentScore;
                    int deltaSimits = Mathf.Max(0, gameManager.RunSimitCount - _bankedRunSimits);
                    _bankedRunSimits = gameManager.RunSimitCount;

                    saveManager.RecordRunFinished(
                        finalScore,
                        Mathf.FloorToInt(gameManager.TotalDistanceMeters),
                        deltaSimits,
                        countAsNewRun: !_countedRunAlready);

                    _countedRunAlready = true;
                    leaderboardManager?.SubmitScore(finalScore);
                    adsManager?.TryShowSparseInterstitialOnRunEnd();
                }

                if (reviveAdButton != null)
                    reviveAdButton.interactable = !_usedReviveThisRun && adsManager != null && adsManager.CanShowRewardedAd();

                if (doubleSimitAdButton != null)
                    doubleSimitAdButton.interactable = !_usedDoubleSimitThisRun && gameManager != null && gameManager.RunSimitCount > 0;

                ShowOnlyPanel(gameOverPanel);
                RefreshWalletAndSummaries();
            }
        }

        private void RefreshWalletAndSummaries()
        {
            if (saveManager == null || saveManager.Data == null) return;

            if (walletSimitText != null)
                walletSimitText.SetText("Simit: {0}", saveManager.Data.totalSimits);

            if (bestScoreText != null)
                bestScoreText.SetText("Rekor: {0}", saveManager.Data.bestScore);

            if (noAdsButton != null)
                noAdsButton.gameObject.SetActive(!saveManager.Data.noAdsPurchased);
        }

        private void RefreshMissionsSummary()
        {
            if (missionsSummaryText == null || missionManager == null) return;

            var list = missionManager.TodayMissions;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(160);
            for (int i = 0; i < list.Count; i++)
            {
                DailyMissionEntry m = list[i];
                string status = m.claimed ? "[OK]" : (m.IsCompleted ? "[AL!]" : $"[{m.currentProgress}/{m.targetAmount}]");
                sb.AppendLine($"{i + 1}. {missionManager.GetLocalizedMissionTitle(m)} {status} (+{m.rewardSimits} Simit)");
            }

            missionsSummaryText.text = sb.ToString();
        }

        private void ShowOnlyPanel(GameObject target)
        {
            HideAllPanels();
            if (target != null) target.SetActive(true);
        }

        private void HideAllPanels()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (shopPanel != null) shopPanel.SetActive(false);
            if (missionsPanel != null) missionsPanel.SetActive(false);
            if (biomesPanel != null) biomesPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
        }
    }
}
