using UnityEngine;
using Kornaaa.Core;

namespace Kornaaa.Player
{
    /// <summary>
    /// Kovalayan (Aşama 3'te Terlikli Teyze / Alacaklı Bakkal) mesafe ve tökezleme kontrolcüsü.
    /// Yandan sürtmede yaklaşır; toparlanma süresi içinde ikinci tökezleme olursa oyuncuyu yakalar.
    /// </summary>
    public sealed class ChaserController : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform playerTransform;

        [Header("Mesafe Ayarları")]
        [SerializeField] private float hiddenBehindZ = -10f;
        [SerializeField] private float closeBehindZ = -2.2f;
        [SerializeField] private float catchBehindZ = -0.8f;
        [SerializeField] private float followLerpSpeed = 6.5f;

        public bool IsCloseThreat => _stumbleAlertTimer > 0f;

        private float _stumbleAlertTimer;
        private float _cameoTimer;
        private float _currentBehindZ;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset += ResetChaser;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset -= ResetChaser;
            }
        }

        private void Start()
        {
            ResetChaser();
        }

        private void Update()
        {
            if (playerTransform == null || gameManager == null)
            {
                return;
            }

            float dt = Time.deltaTime;

            if (gameManager.CurrentState == GameState.Playing)
            {
                if (_stumbleAlertTimer > 0f)
                {
                    _stumbleAlertTimer = Mathf.Max(0f, _stumbleAlertTimer - dt);
                }

                if (_cameoTimer > 0f)
                {
                    _cameoTimer = Mathf.Max(0f, _cameoTimer - dt);
                }
            }

            float targetBehindZ = hiddenBehindZ;
            if (gameManager.CurrentState == GameState.GameOver)
            {
                targetBehindZ = catchBehindZ;
            }
            else if (_stumbleAlertTimer > 0f || _cameoTimer > 0f)
            {
                targetBehindZ = closeBehindZ;
            }

            _currentBehindZ = Mathf.Lerp(_currentBehindZ, targetBehindZ, followLerpSpeed * dt);

            Vector3 p = playerTransform.position;
            float nextX = Mathf.Lerp(transform.position.x, p.x, 8f * dt);
            transform.position = new Vector3(nextX, 0f, p.z + _currentBehindZ);
        }

        /// <summary>
        /// Yandan sürtme/tökezleme olduğunda çağrılır. Zaten yakınsa kovalayan yakalar (true döner).
        /// </summary>
        public bool RegisterStumble()
        {
            if (_stumbleAlertTimer > 0f)
            {
                _stumbleAlertTimer = 0f;
                return true; // Yakalandı!
            }

            float recovery = gameManager != null && gameManager.BalanceConfig != null
                ? gameManager.BalanceConfig.stumbleRecoverySeconds
                : 5.0f;

            _stumbleAlertTimer = recovery;
            return false;
        }

        public void PlayBriefCameo(float durationSeconds)
        {
            _cameoTimer = Mathf.Max(_cameoTimer, durationSeconds);
        }

        public void ShiftPosition(Vector3 delta)
        {
            transform.position += delta;
        }

        public void ResetChaser()
        {
            _stumbleAlertTimer = 0f;
            _cameoTimer = 0f;
            _currentBehindZ = hiddenBehindZ;

            if (playerTransform != null)
            {
                Vector3 p = playerTransform.position;
                transform.position = new Vector3(p.x, 0f, p.z + hiddenBehindZ);
            }
        }
    }
}
