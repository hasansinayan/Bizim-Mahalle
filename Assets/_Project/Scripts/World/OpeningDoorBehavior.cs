using UnityEngine;
using Kornaaa.Core;

namespace Kornaaa.World
{
    /// <summary>
    /// Park hâlindeki hayali sedanda oyuncu yaklaşırken dörtlü flaşör + hafif aralanma
    /// uyarısı verip yan şeride doğru kapı açma mekaniği.
    /// </summary>
    public sealed class OpeningDoorBehavior : MonoBehaviour
    {
        [Header("Kapı Referansları")]
        [SerializeField] private Transform leftDoorPivot;
        [SerializeField] private Transform rightDoorPivot;
        [SerializeField] private GameObject hazardLightVisual;

        [Header("Zamanlama")]
        [SerializeField] private float warningLeadTimeSeconds = 1.25f;
        [SerializeField] private float openLeadTimeSeconds = 0.65f;
        [SerializeField] private float crackedAngle = 16f;
        [SerializeField] private float openAngle = 80f;
        [SerializeField] private float doorSwingSpeed = 380f;

        private Transform _player;
        private GameManager _gameManager;
        private Transform _activePivot;
        private float _openSign = 1f;
        private float _targetAngle;
        private float _currentAngle;
        private bool _warningStarted;
        private float _blinkTimer;

        public void Initialize(Transform player, GameManager gameManager, int spawnedLane)
        {
            _player = player;
            _gameManager = gameManager;
            ResetDoor();

            // Yolun dışına değil, her zaman komşu iç şeride doğru açıl
            bool openRightSide = spawnedLane switch
            {
                -1 => true,
                1 => false,
                _ => Random.value < 0.5f
            };

            if (openRightSide && rightDoorPivot != null)
            {
                _activePivot = rightDoorPivot;
                _openSign = -1f;
            }
            else if (leftDoorPivot != null)
            {
                _activePivot = leftDoorPivot;
                _openSign = 1f;
            }
            else
            {
                _activePivot = rightDoorPivot;
                _openSign = -1f;
            }
        }

        public void ResetDoor()
        {
            _warningStarted = false;
            _targetAngle = 0f;
            _currentAngle = 0f;
            _blinkTimer = 0f;

            if (leftDoorPivot != null) leftDoorPivot.localRotation = Quaternion.identity;
            if (rightDoorPivot != null) rightDoorPivot.localRotation = Quaternion.identity;
            if (hazardLightVisual != null) hazardLightVisual.SetActive(false);
        }

        private void Update()
        {
            if (_player == null || _gameManager == null || _gameManager.CurrentState != GameState.Playing || _activePivot == null)
            {
                return;
            }

            float dz = transform.position.z - _player.position.z;
            if (dz < -4f)
            {
                return;
            }

            float speed = Mathf.Max(10f, _gameManager.CurrentSpeed);
            float timeToReach = dz / speed;

            if (!_warningStarted && timeToReach <= warningLeadTimeSeconds)
            {
                _warningStarted = true;
                _targetAngle = crackedAngle;
            }

            if (_warningStarted && timeToReach <= openLeadTimeSeconds)
            {
                _targetAngle = openAngle;
            }

            if (_warningStarted && hazardLightVisual != null)
            {
                _blinkTimer += Time.deltaTime * 14f;
                hazardLightVisual.SetActive(Mathf.Sin(_blinkTimer) > 0f);
            }

            if (!Mathf.Approximately(_currentAngle, _targetAngle))
            {
                _currentAngle = Mathf.MoveTowards(_currentAngle, _targetAngle, doorSwingSpeed * Time.deltaTime);
                _activePivot.localRotation = Quaternion.Euler(0f, _currentAngle * _openSign, 0f);
            }
        }
    }
}
