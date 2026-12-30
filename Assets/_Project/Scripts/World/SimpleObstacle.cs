using UnityEngine;
using Kornaaa.Core;

namespace Kornaaa.World
{
    public enum ObstacleKind
    {
        FullBlock = 0,       // Şerit değiştir (Koltuk/kamyonet/sedan bloğu)
        LowBarrier = 1,      // Zıpla (Yol çalışması bariyeri / alçak kasa)
        HighGate = 2,        // Eğil (Pazar tentesi / üst tabela)
        RampCar = 3,         // Üstüne çıkılabilen rampalı araç
        ParkedSedanDoor = 4, // Yaklaşınca kapısı açılan park hâlindeki sedan
        Dolmus = 5           // Sinyal verip aniden şerit değiştiren dolmuş
    }

    /// <summary>
    /// Tüm trafik ve sokak engellerinin ortak havuz, çarpışma türü ve geçici devre dışı bırakma bileşeni.
    /// </summary>
    public sealed class SimpleObstacle : MonoBehaviour
    {
        [SerializeField] private ObstacleKind kind = ObstacleKind.FullBlock;
        [SerializeField] private bool isLightObstacle;
        [SerializeField] private bool canRunOnRoof;

        public ObstacleKind Kind => kind;
        public bool IsLightObstacle => isLightObstacle;
        public bool CanRunOnRoof => canRunOnRoof;
        public bool IsTemporarilyDisabled { get; private set; }

        private Collider[] _colliders;
        private Renderer[] _renderers;
        private OpeningDoorBehavior _doorBehavior;
        private DolmusLaneChanger _dolmusBehavior;

        private void Awake()
        {
            _colliders = GetComponentsInChildren<Collider>(true);
            _renderers = GetComponentsInChildren<Renderer>(true);
            _doorBehavior = GetComponent<OpeningDoorBehavior>();
            _dolmusBehavior = GetComponent<DolmusLaneChanger>();
        }

        public void SetupDynamicBehavior(Transform player, GameManager gameManager, int spawnedLane)
        {
            if (_doorBehavior != null)
            {
                _doorBehavior.Initialize(player, gameManager, spawnedLane);
            }

            if (_dolmusBehavior != null)
            {
                _dolmusBehavior.Initialize(player, gameManager, spawnedLane);
            }
        }

        /// <summary>
        /// Nazar Boncuğu şok dalgası veya Aşama 3 Hırt Kadir yeteneğiyle engeli havuzu bozmadan gizler.
        /// </summary>
        public void SetTemporarilyDisabled()
        {
            if (IsTemporarilyDisabled)
            {
                return;
            }

            IsTemporarilyDisabled = true;
            SetActiveComponents(false);
        }

        public void ResetForPool()
        {
            IsTemporarilyDisabled = false;
            SetActiveComponents(true);

            if (_doorBehavior != null)
            {
                _doorBehavior.ResetDoor();
            }

            if (_dolmusBehavior != null)
            {
                _dolmusBehavior.ResetDolmus();
            }
        }

        private void SetActiveComponents(bool active)
        {
            if (_colliders != null)
            {
                for (int i = 0; i < _colliders.Length; i++)
                {
                    if (_colliders[i] != null)
                    {
                        _colliders[i].enabled = active;
                    }
                }
            }

            if (_renderers != null)
            {
                for (int i = 0; i < _renderers.Length; i++)
                {
                    if (_renderers[i] != null)
                    {
                        _renderers[i].enabled = active;
                    }
                }
            }
        }
    }
}
