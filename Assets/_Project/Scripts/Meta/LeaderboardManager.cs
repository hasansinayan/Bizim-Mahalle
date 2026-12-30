using UnityEngine;

#if GOOGLE_PLAY_GAMES
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

namespace Kornaaa.Meta
{
    /// <summary>
    /// Google Play Games Services liderlik tablosu entegrasyonu.
    /// Çevrimdışıyken en iyi skoru SaveManager'da bekletir; internet gelince otomatik gönderir.
    /// </summary>
    public sealed class LeaderboardManager : MonoBehaviour
    {
        [Header("Google Play Games Ayarları")]
        [SerializeField] private SaveManager saveManager;
        [Tooltip("Google Play Console'dan alınan Leaderboard ID.")]
        [SerializeField] private string highScoreLeaderboardId = "CgkI_REPLACE_WITH_PLAY_CONSOLE_ID";

        public bool IsSignedIn { get; private set; }

        private void Start()
        {
            TrySignInAndFlushPending();
        }

        public void TrySignInAndFlushPending()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return;
            }

#if GOOGLE_PLAY_GAMES
            PlayGamesPlatform.Activate();
            PlayGamesPlatform.Instance.Authenticate(status =>
            {
                IsSignedIn = status == SignInStatus.Success;
                if (IsSignedIn)
                {
                    FlushPendingScore();
                }
            });
#else
            IsSignedIn = false;
#endif
        }

        public void SubmitScore(int score)
        {
            if (score <= 0) return;

            if (Application.internetReachability == NetworkReachability.NotReachable || !IsSignedIn)
            {
                if (saveManager != null && score > saveManager.Data.pendingLeaderboardScore)
                {
                    saveManager.Data.pendingLeaderboardScore = score;
                    saveManager.Save();
                }

                return;
            }

#if GOOGLE_PLAY_GAMES
            PlayGamesPlatform.Instance.ReportScore(score, highScoreLeaderboardId, success =>
            {
                if (success && saveManager != null && saveManager.Data.pendingLeaderboardScore <= score)
                {
                    saveManager.Data.pendingLeaderboardScore = 0;
                    saveManager.Save();
                }
            });
#endif
        }

        public void OpenLeaderboardUI()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                Debug.Log("[Bizim Mahalle] Çevrimdışı mod: Liderlik tablosu için internet bağlantısı gerekiyor.");
                return;
            }

#if GOOGLE_PLAY_GAMES
            if (!IsSignedIn)
            {
                PlayGamesPlatform.Instance.ManuallyAuthenticate(status =>
                {
                    IsSignedIn = status == SignInStatus.Success;
                    if (IsSignedIn)
                    {
                        FlushPendingScore();
                        PlayGamesPlatform.Instance.ShowLeaderboardUI(highScoreLeaderboardId);
                    }
                });
                return;
            }

            FlushPendingScore();
            PlayGamesPlatform.Instance.ShowLeaderboardUI(highScoreLeaderboardId);
#else
            Debug.Log($"[Bizim Mahalle] Editör/Stub Liderlik Tablosu — Yerel En İyi Skor: {saveManager?.Data.bestScore ?? 0}");
#endif
        }

        private void FlushPendingScore()
        {
            if (saveManager == null || saveManager.Data.pendingLeaderboardScore <= 0) return;
            SubmitScore(saveManager.Data.pendingLeaderboardScore);
        }
    }
}
