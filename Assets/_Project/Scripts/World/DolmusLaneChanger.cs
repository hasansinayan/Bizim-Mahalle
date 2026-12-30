using System;
using UnityEngine;
using Kornaaa.Core;

namespace Kornaaa.World
{
    /// <summary>
    /// İleri doğru hareket eden, oyuncu yaklaşırken sinyal yakıp (görsel uyarı)
    /// komşu şeride kayan hayali dolmuş davranışı.
    /// </summary>
    public sealed class DolmusLaneChanger : MonoBehaviour
    {
        [Header("Sinyal ve Gövde Referansları")]
        [SerializeField] private Transform bodyVisual;
        [SerializeField] private GameObject leftSignalVisual;
        [SerializeField] private GameObject rightSignalVisual;

        [Header("Hareket ve Uyarı Ayarları")]
        [SerializeField] private float forwardSpeed = 4.5f;
        [SerializeField] private float laneWidth = 2.5f;
        [SerializeField] private float signalLeadTimeSeconds = 1.55f;
        [SerializeField] private float switchLeadTimeSeconds = 0.85f;
        [SerializeField] private float laneChangeSpeed = 7.5f;
        [SerializeField] private float bodyRollAngle = 8f;

        public static event Action OnDolmusSignalWarning;

        private Transform _player;
        private GameManager _gameManager;
        private int _startLane;
        private int _targetLane;
        private bool _signalTriggered;
        private bool _switching;
        private float _blinkTimer;

        public void Initialize(Transform player, GameManager gameManager, int spawnedLane)
        {
            _player = player;
            _gameManager = gameManager;
            _startLane = spawnedLane;

            _targetLane = spawnedLane switch
            {
                -1 => 0,
                1 => 0,
                _ => UnityEngine.Random.value < 0.5f ? -1 : 1
            };

            ResetDolmus();
        }

        public void ResetDolmus()
        {
            _signalTriggered = false;
            _switching = false;
            _blinkTimer = 0f;

            if (leftSignalVisual != null) leftSignalVisual.SetActive(false);
            if (rightSignalVisual != null) rightSignalVisual.SetActive(false);
            if (bodyVisual != null) bodyVisual.localRotation = Quaternion.identity;
        }

        private void Update()
        {
            if (_player == null || _gameManager == null || _gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            float dt = Time.deltaTime;

            // Dolmuş oyuncudan yavaş şekilde ileri gider (sollama hissi)
            Vector3 localPos = transform.localPosition;
            localPos.z += forwardSpeed * dt;

            float closingSpeed = Mathf.Max(6f, _gameManager.CurrentSpeed - forwardSpeed);
            float dz = transform.position.z - _player.position.z;
            float timeToReach = dz / closingSpeed;

            if (dz > -2f)
            {
                if (!_signalTriggered && timeToReach <= signalLeadTimeSeconds)
                {
                    _signalTriggered = true;
                    OnDolmusSignalWarning?.Invoke();
                }

                if (_signalTriggered && timeToReach <= switchLeadTimeSeconds)
                {
                    _switching = true;
                }
            }

            if (_signalTriggered)
            {
                _blinkTimer += dt * 14f;
                bool blinkOn = Mathf.Sin(_blinkTimer) > 0f;
                bool movingRight = _targetLane > _startLane;

                if (rightSignalVisual != null) rightSignalVisual.SetActive(movingRight && blinkOn);
                if (leftSignalVisual != null) leftSignalVisual.SetActive(!movingRight && blinkOn);
            }

            float rollTarget = 0f;
            if (_switching)
            {
                float targetX = _targetLane * laneWidth;
                float prevX = localPos.x;
                localPos.x = Mathf.MoveTowards(localPos.x, targetX, laneChangeSpeed * dt);

                float deltaX = localPos.x - prevX;
                if (Mathf.Abs(deltaX) > 0.001f)
                {
                    rollTarget = -Mathf.Sign(deltaX) * bodyRollAngle;
                }
            }

            transform.localPosition = localPos;

            if (bodyVisual != null)
            {
                Quaternion desiredRot = Quaternion.Euler(0f, 0f, rollTarget);
                bodyVisual.localRotation = Quaternion.Slerp(bodyVisual.localRotation, desiredRot, 10f * dt);
            }
        }
    }
}
