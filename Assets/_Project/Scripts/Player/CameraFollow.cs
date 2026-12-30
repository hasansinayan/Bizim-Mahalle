using UnityEngine;

namespace Kornaaa.Player
{
    /// <summary>
    /// Dikey ekran oranlarına (9:16 – 9:21) otomatik FOV uyarlaması yapan 3. şahıs takip kamerası.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [Header("Takip Ayarları")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5.4f, -7.8f);
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.5f, 6f);
        [SerializeField] [Range(0f, 1f)] private float horizontalFollowFactor = 0.55f;
        [SerializeField] private float horizontalSmoothSpeed = 10f;
        [SerializeField] private float verticalSmoothSpeed = 8f;

        [Header("Dikey Ekran FOV Uyarlaması")]
        [SerializeField] private float referenceAspect = 9f / 16f; // 0.5625
        [SerializeField] private float baseVerticalFov = 58f;
        [SerializeField] private float maxVerticalFov = 72f;

        private Camera _camera;
        private float _smoothedX;
        private float _smoothedY;
        private int _lastScreenWidth;
        private int _lastScreenHeight;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            UpdatePortraitFov();
        }

        private void Start()
        {
            if (target != null)
            {
                _smoothedX = target.position.x * horizontalFollowFactor;
                _smoothedY = target.position.y;
            }
        }

        private void LateUpdate()
        {
            if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
            {
                UpdatePortraitFov();
            }

            if (target == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            float desiredX = target.position.x * horizontalFollowFactor;
            float desiredY = target.position.y * 0.45f;

            _smoothedX = Mathf.Lerp(_smoothedX, desiredX, horizontalSmoothSpeed * dt);
            _smoothedY = Mathf.Lerp(_smoothedY, desiredY, verticalSmoothSpeed * dt);

            Vector3 desiredPos = new Vector3(
                _smoothedX + offset.x,
                _smoothedY + offset.y,
                target.position.z + offset.z);

            transform.position = desiredPos;

            Vector3 lookTarget = new Vector3(
                _smoothedX + lookAtOffset.x,
                _smoothedY + lookAtOffset.y,
                target.position.z + lookAtOffset.z);

            transform.LookAt(lookTarget);
        }

        public void ShiftPosition(Vector3 delta)
        {
            transform.position += delta;
        }

        private void UpdatePortraitFov()
        {
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;

            if (_camera == null || Screen.height <= 0)
            {
                return;
            }

            float currentAspect = (float)Screen.width / Screen.height;
            if (currentAspect < referenceAspect)
            {
                // 9:20 / 9:21 gibi ince uzun ekranlarda 3 şeridin tamamını göstermek için dikey FOV'u aç
                float scale = referenceAspect / currentAspect;
                _camera.fieldOfView = Mathf.Clamp(baseVerticalFov * scale, baseVerticalFov, maxVerticalFov);
            }
            else
            {
                _camera.fieldOfView = baseVerticalFov;
            }
        }
    }
}
