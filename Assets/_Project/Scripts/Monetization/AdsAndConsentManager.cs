using System;
using UnityEngine;
using Kornaaa.Meta;

#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

namespace Kornaaa.Monetization
{
    /// <summary>
    /// Adil gelir modeli:
    /// - Google UMP (GDPR/EEA) rıza yönetimi ve Ayarlar gizlilik seçeneği
    /// - Ödüllü Reklam: Koşu başına max 1 Devam Et + 1 kez 2x Simit
    /// - Seyrek Geçiş Reklamı: İlk 2 koşuda YOK; sonrasında min 3 koşu + 180 sn bekleme
    /// - Çevrimdışıyken sıfır hata ve sıfır takılma.
    /// </summary>
    public sealed class AdsAndConsentManager : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private SaveManager saveManager;

        [Header("AdMob Birim Kimlikleri (Varsayılan: Google Resmi Test ID'leri)")]
        [SerializeField] private string androidInterstitialId = "ca-app-pub-3940256099942544/1033173712";
        [SerializeField] private string androidRewardedId = "ca-app-pub-3940256099942544/5224354917";

        [Header("Seyrek Geçiş Reklamı Kuralları")]
        [SerializeField] private int minCompletedRunsBeforeFirstInterstitial = 2;
        [SerializeField] private int minRunsBetweenInterstitials = 3;
        [SerializeField] private float minSecondsBetweenInterstitials = 180f;

        [Header("Editör Testi")]
        [SerializeField] private bool simulateAdsInEditor = true;

        public bool IsPrivacyOptionsRequired { get; private set; }

        private int _runsSinceLastInterstitial;
        private float _lastInterstitialRealtime = -999f;
        private bool _adsInitialized;

#if GOOGLE_MOBILE_ADS
        private InterstitialAd _interstitialAd;
        private RewardedAd _rewardedAd;
#endif

        private void Start()
        {
            RequestConsentAndInitializeAds();
        }

        public void RequestConsentAndInitializeAds()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return;
            }

#if GOOGLE_MOBILE_ADS
            ConsentRequestParameters request = new ConsentRequestParameters
            {
                TagForUnderAgeOfConsent = false
            };

            ConsentInformation.Update(request, error =>
            {
                if (error != null)
                {
                    Debug.LogWarning($"[UMP] Rıza güncelleme uyarısı: {error.Message}");
                    return;
                }

                ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                {
                    if (formError != null)
                    {
                        Debug.LogWarning($"[UMP] Rıza formu uyarısı: {formError.Message}");
                    }

                    IsPrivacyOptionsRequired =
                        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

                    if (ConsentInformation.CanRequestAds())
                    {
                        InitializeMobileAds();
                    }
                });
            });
#else
            IsPrivacyOptionsRequired = true;
            _adsInitialized = true;
#endif
        }

        public void OpenPrivacyOptionsForm()
        {
#if GOOGLE_MOBILE_ADS
            ConsentForm.ShowPrivacyOptionsForm(error =>
            {
                if (error != null)
                {
                    Debug.LogWarning($"[UMP] Gizlilik formu açılamadı: {error.Message}");
                }
            });
#else
            Debug.Log("[Bizim Mahalle] Editör Modu: GDPR / Gizlilik tercihleri formu (Google UMP) cihazda açılır.");
#endif
        }

        public bool CanShowRewardedAd()
        {
#if GOOGLE_MOBILE_ADS
            return _rewardedAd != null && _rewardedAd.CanShowAd();
#else
            return simulateAdsInEditor;
#endif
        }

        public void ShowRewardedAd(Action onRewardEarned, Action onFailedOrClosed = null)
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
#if UNITY_EDITOR
                if (simulateAdsInEditor)
                {
                    Debug.Log("[Bizim Mahalle] Editör Ödüllü Reklam Simülasyonu → Ödül verildi.");
                    onRewardEarned?.Invoke();
                    return;
                }
#endif
                onFailedOrClosed?.Invoke();
                return;
            }

#if GOOGLE_MOBILE_ADS
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                bool earned = false;
                _rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    LoadRewardedAd();
                    if (!earned) onFailedOrClosed?.Invoke();
                };

                _rewardedAd.Show(_ =>
                {
                    earned = true;
                    onRewardEarned?.Invoke();
                });
                return;
            }

            LoadRewardedAd();
            onFailedOrClosed?.Invoke();
#else
            if (simulateAdsInEditor)
            {
                Debug.Log("[Bizim Mahalle] Editör Ödüllü Reklam Simülasyonu → Ödül verildi.");
                onRewardEarned?.Invoke();
            }
            else
            {
                onFailedOrClosed?.Invoke();
            }
#endif
        }

        /// <summary>
        /// Koşu sonunda çağrılır. Tüm sıklık ve No-Ads kurallarını sağlarsa seyrek geçiş reklamı gösterir.
        /// </summary>
        public void TryShowSparseInterstitialOnRunEnd()
        {
            if (saveManager != null && saveManager.Data.noAdsPurchased)
            {
                return;
            }

            int totalRuns = saveManager != null ? saveManager.Data.totalRuns : 0;
            if (totalRuns <= minCompletedRunsBeforeFirstInterstitial)
            {
                return;
            }

            _runsSinceLastInterstitial++;
            if (_runsSinceLastInterstitial < minRunsBetweenInterstitials)
            {
                return;
            }

            if (Time.realtimeSinceStartup - _lastInterstitialRealtime < minSecondsBetweenInterstitials)
            {
                return;
            }

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return;
            }

#if GOOGLE_MOBILE_ADS
            if (_interstitialAd != null && _interstitialAd.CanShowAd())
            {
                _runsSinceLastInterstitial = 0;
                _lastInterstitialRealtime = Time.realtimeSinceStartup;
                _interstitialAd.OnAdFullScreenContentClosed += LoadInterstitialAd;
                _interstitialAd.Show();
            }
            else
            {
                LoadInterstitialAd();
            }
#else
            if (simulateAdsInEditor)
            {
                _runsSinceLastInterstitial = 0;
                _lastInterstitialRealtime = Time.realtimeSinceStartup;
                Debug.Log("[Bizim Mahalle] Editör Seyrek Geçiş Reklamı Simülasyonu gösterildi.");
            }
#endif
        }

#if GOOGLE_MOBILE_ADS
        private void InitializeMobileAds()
        {
            if (_adsInitialized) return;
            _adsInitialized = true;

            MobileAds.Initialize(_ =>
            {
                LoadInterstitialAd();
                LoadRewardedAd();
            });
        }

        private void LoadInterstitialAd()
        {
            if (saveManager != null && saveManager.Data.noAdsPurchased) return;
            _interstitialAd?.Destroy();
            _interstitialAd = null;

            InterstitialAd.Load(androidInterstitialId, new AdRequest(), (ad, error) =>
            {
                if (error == null) _interstitialAd = ad;
            });
        }

        private void LoadRewardedAd()
        {
            _rewardedAd?.Destroy();
            _rewardedAd = null;

            RewardedAd.Load(androidRewardedId, new AdRequest(), (ad, error) =>
            {
                if (error == null) _rewardedAd = ad;
            });
        }
#endif
    }
}
