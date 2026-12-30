using UnityEngine;

namespace Kornaaa.Gameplay
{
    /// <summary>
    /// Havuzlanan Simit ve güçlendirici nesnesi. Dönüş animasyonu ve mıknatıs çekimi destekler.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CollectibleItem : MonoBehaviour
    {
        [SerializeField] private CollectibleType itemType = CollectibleType.Simit;
        [SerializeField] private float rotateSpeed = 110f;
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobFrequency = 3.2f;

        public CollectibleType ItemType => itemType;
        public bool IsCollected { get; private set; }

        private Transform _magnetTarget;
        private float _magnetSpeed;
        private Vector3 _baseLocalPos;
        private bool _hasBaseLocalPos;
        private float _bobPhase;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        private void Update()
        {
            if (IsCollected)
            {
                return;
            }

            float dt = Time.deltaTime;
            transform.Rotate(0f, rotateSpeed * dt, 0f, Space.Self);

            if (_magnetTarget != null)
            {
                Vector3 targetPos = _magnetTarget.position + Vector3.up * 0.9f;
                transform.position = Vector3.MoveTowards(transform.position, targetPos, _magnetSpeed * dt);
                return;
            }

            if (_hasBaseLocalPos)
            {
                _bobPhase += dt * bobFrequency;
                Vector3 p = _baseLocalPos;
                p.y += Mathf.Sin(_bobPhase) * bobAmplitude;
                transform.localPosition = p;
            }
        }

        public void InitializeAtLocalPosition(Vector3 localPos)
        {
            IsCollected = false;
            _magnetTarget = null;
            _magnetSpeed = 0f;
            _baseLocalPos = localPos;
            _hasBaseLocalPos = true;
            _bobPhase = localPos.z * 0.35f;
            transform.localPosition = localPos;
            transform.localRotation = Quaternion.identity;
            gameObject.SetActive(true);
        }

        public void StartMagnetPull(Transform target, float pullSpeed)
        {
            if (IsCollected || itemType != CollectibleType.Simit)
            {
                return;
            }

            _hasBaseLocalPos = false;
            _magnetTarget = target;
            _magnetSpeed = pullSpeed;
        }

        public bool TryCollect()
        {
            if (IsCollected)
            {
                return false;
            }

            IsCollected = true;
            _magnetTarget = null;
            gameObject.SetActive(false);
            return true;
        }

        public void ResetForPool()
        {
            IsCollected = false;
            _magnetTarget = null;
            _magnetSpeed = 0f;
            _hasBaseLocalPos = false;
        }
    }
}
