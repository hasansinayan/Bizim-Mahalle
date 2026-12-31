using System.Collections.Generic;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Gameplay;

namespace Kornaaa.World
{
    /// <summary>
    /// Nesne havuzu ile sonsuz yol, ilk 30 sn yazısız eğitim parkuru, dinamik trafik
    /// (rampalı araba, açılan kapılı sedan, şerit değiştiren dolmuş), simit dizilimleri
    /// ve 4 güçlendiriciyi (Çay, Nazar, Mıknatıs, Halı) üretir.
    /// </summary>
    public sealed class TrackGenerator : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform poolContainer;
        [SerializeField] private OnboardingController onboardingController;

        [Header("Yol ve Engel Prefabları")]
        [SerializeField] private TrackSegment segmentPrefab;
        [SerializeField] private SimpleObstacle fullBlockPrefab;
        [SerializeField] private SimpleObstacle lowBarrierPrefab;
        [SerializeField] private SimpleObstacle highGatePrefab;
        [SerializeField] private SimpleObstacle rampCarPrefab;
        [SerializeField] private SimpleObstacle parkedSedanDoorPrefab;
        [SerializeField] private SimpleObstacle dolmusPrefab;

        [Header("Simit ve Güçlendirici Prefabları")]
        [SerializeField] private CollectibleItem simitPrefab;
        [SerializeField] private CollectibleItem teaPrefab;
        [SerializeField] private CollectibleItem nazarPrefab;
        [SerializeField] private CollectibleItem magnetPrefab;
        [SerializeField] private CollectibleItem carpetPrefab;

        [Header("Yol ve Üretim Ayarları")]
        [SerializeField] private int activeSegmentCount = 6;
        [SerializeField] private int normalSafeStartSegments = 2;
        [SerializeField] private float despawnBehindDistance = 22f;
        [SerializeField] private float laneWidth = 2.5f;
        [SerializeField] private int segmentsBetweenPowerUps = 4;

        private ObjectPool<TrackSegment> _segmentPool;
        private ObjectPool<SimpleObstacle> _fullBlockPool;
        private ObjectPool<SimpleObstacle> _lowBarrierPool;
        private ObjectPool<SimpleObstacle> _highGatePool;
        private ObjectPool<SimpleObstacle> _rampCarPool;
        private ObjectPool<SimpleObstacle> _parkedDoorPool;
        private ObjectPool<SimpleObstacle> _dolmusPool;

        private ObjectPool<CollectibleItem> _simitPool;
        private ObjectPool<CollectibleItem> _teaPool;
        private ObjectPool<CollectibleItem> _nazarPool;
        private ObjectPool<CollectibleItem> _magnetPool;
        private ObjectPool<CollectibleItem> _carpetPool;

        private readonly Queue<TrackSegment> _activeSegments = new Queue<TrackSegment>(8);
        private readonly List<CollectibleItem> _looseSkyCollectibles = new List<CollectibleItem>(32);

        private float _nextSpawnZ;
        private int _spawnedSegmentIndex;
        private int _segmentsSinceLastPowerUp;
        private bool _runStartedWithOnboarding;

        private static readonly float[] RowLocalZOffsets = { 10f, 22f };

        private void Awake()
        {
            Transform parent = poolContainer != null ? poolContainer : transform;

            _segmentPool = new ObjectPool<TrackSegment>(segmentPrefab, activeSegmentCount + 2, parent);
            _fullBlockPool = new ObjectPool<SimpleObstacle>(fullBlockPrefab, 16, parent);
            _lowBarrierPool = new ObjectPool<SimpleObstacle>(lowBarrierPrefab, 14, parent);
            _highGatePool = new ObjectPool<SimpleObstacle>(highGatePrefab, 14, parent);

            if (rampCarPrefab != null) _rampCarPool = new ObjectPool<SimpleObstacle>(rampCarPrefab, 8, parent);
            if (parkedSedanDoorPrefab != null) _parkedDoorPool = new ObjectPool<SimpleObstacle>(parkedSedanDoorPrefab, 8, parent);
            if (dolmusPrefab != null) _dolmusPool = new ObjectPool<SimpleObstacle>(dolmusPrefab, 8, parent);

            if (simitPrefab != null) _simitPool = new ObjectPool<CollectibleItem>(simitPrefab, 70, parent);
            if (teaPrefab != null) _teaPool = new ObjectPool<CollectibleItem>(teaPrefab, 4, parent);
            if (nazarPrefab != null) _nazarPool = new ObjectPool<CollectibleItem>(nazarPrefab, 4, parent);
            if (magnetPrefab != null) _magnetPool = new ObjectPool<CollectibleItem>(magnetPrefab, 4, parent);
            if (carpetPrefab != null) _carpetPool = new ObjectPool<CollectibleItem>(carpetPrefab, 4, parent);
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset += ResetTrack;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset -= ResetTrack;
            }
        }

        private void Start()
        {
            ResetTrack();
        }

        private void Update()
        {
            if (playerTransform == null || _activeSegments.Count == 0)
            {
                return;
            }

            float playerZ = playerTransform.position.z;

            while (_activeSegments.Count > 0 && _activeSegments.Peek().EndZ < playerZ - despawnBehindDistance)
            {
                RecycleOldestSegment();
                SpawnNextSegment();
            }

            RecycleOldSkyCollectibles(playerZ);
        }

        public void ResetTrack()
        {
            if (onboardingController != null)
            {
                onboardingController.EvaluateOnboardingState();
                _runStartedWithOnboarding = onboardingController.IsOnboardingActive;
            }
            else
            {
                _runStartedWithOnboarding = false;
            }

            while (_activeSegments.Count > 0)
            {
                RecycleOldestSegment();
            }

            for (int i = 0; i < _looseSkyCollectibles.Count; i++)
            {
                ReleaseCollectible(_looseSkyCollectibles[i]);
            }

            _looseSkyCollectibles.Clear();

            _nextSpawnZ = -10f;
            _spawnedSegmentIndex = 0;
            _segmentsSinceLastPowerUp = 0;

            for (int i = 0; i < activeSegmentCount; i++)
            {
                SpawnNextSegment();
            }

            Physics.SyncTransforms();
        }

        public void ShiftOrigin(Vector3 delta)
        {
            foreach (TrackSegment segment in _activeSegments)
            {
                segment.transform.position += delta;
            }

            for (int i = 0; i < _looseSkyCollectibles.Count; i++)
            {
                if (_looseSkyCollectibles[i] != null)
                {
                    _looseSkyCollectibles[i].transform.position += delta;
                }
            }

            _nextSpawnZ += delta.z;
        }

        /// <summary>
        /// Nazar Boncuğu kırıldığında belirtilen Z aralığındaki tüm engelleri güvenli şekilde etkisizleştirir.
        /// </summary>
        public void DisableObstaclesInRange(float minZ, float maxZ)
        {
            foreach (TrackSegment segment in _activeSegments)
            {
                var obstacles = segment.Obstacles;
                for (int i = 0; i < obstacles.Count; i++)
                {
                    SimpleObstacle obs = obstacles[i];
                    if (obs == null || obs.IsTemporarilyDisabled)
                    {
                        continue;
                    }

                    float z = obs.transform.position.z;
                    if (z >= minZ && z <= maxZ)
                    {
                        obs.SetTemporarilyDisabled();
                    }
                }
            }
        }

        /// <summary>
        /// Halı (uçuş) güçlendiricisi sırasında havada simit hattı doğurur.
        /// </summary>
        public void SpawnSkySimitLine(int lane, float startWorldZ, float worldY, int count)
        {
            if (_simitPool == null)
            {
                return;
            }

            float x = lane * laneWidth;
            for (int i = 0; i < count; i++)
            {
                CollectibleItem simit = _simitPool.Get();
                simit.transform.SetParent(transform, false);
                simit.InitializeAtLocalPosition(new Vector3(x, worldY, startWorldZ + i * 2.4f));
                _looseSkyCollectibles.Add(simit);
            }
        }

        public void ReleaseObstacle(SimpleObstacle obstacle)
        {
            if (obstacle == null)
            {
                return;
            }

            obstacle.ResetForPool();

            switch (obstacle.Kind)
            {
                case ObstacleKind.FullBlock:
                    _fullBlockPool.Release(obstacle);
                    break;
                case ObstacleKind.LowBarrier:
                    _lowBarrierPool.Release(obstacle);
                    break;
                case ObstacleKind.HighGate:
                    _highGatePool.Release(obstacle);
                    break;
                case ObstacleKind.RampCar:
                    if (_rampCarPool != null) _rampCarPool.Release(obstacle);
                    else _fullBlockPool.Release(obstacle);
                    break;
                case ObstacleKind.ParkedSedanDoor:
                    if (_parkedDoorPool != null) _parkedDoorPool.Release(obstacle);
                    else _fullBlockPool.Release(obstacle);
                    break;
                case ObstacleKind.Dolmus:
                    if (_dolmusPool != null) _dolmusPool.Release(obstacle);
                    else _fullBlockPool.Release(obstacle);
                    break;
            }
        }

        public void ReleaseCollectible(CollectibleItem item)
        {
            if (item == null)
            {
                return;
            }

            item.ResetForPool();

            switch (item.ItemType)
            {
                case CollectibleType.Simit:
                    _simitPool?.Release(item);
                    break;
                case CollectibleType.Tea:
                    _teaPool?.Release(item);
                    break;
                case CollectibleType.Nazar:
                    _nazarPool?.Release(item);
                    break;
                case CollectibleType.Magnet:
                    _magnetPool?.Release(item);
                    break;
                case CollectibleType.Carpet:
                    _carpetPool?.Release(item);
                    break;
            }
        }

        private void SpawnNextSegment()
        {
            TrackSegment segment = _segmentPool.Get();
            segment.transform.SetParent(transform, false);
            segment.transform.position = new Vector3(0f, 0f, _nextSpawnZ);
            segment.transform.rotation = Quaternion.identity;

            if (_runStartedWithOnboarding && _spawnedSegmentIndex < 5)
            {
                PopulateOnboardingSegment(segment, _spawnedSegmentIndex);
            }
            else if (_spawnedSegmentIndex >= normalSafeStartSegments)
            {
                PopulateProceduralSegment(segment);
            }
            else if (_spawnedSegmentIndex == 0)
            {
                SpawnSimitLine(segment, 0, 14f, 1.0f, 5, 2.2f);
            }

            _activeSegments.Enqueue(segment);
            _nextSpawnZ += segment.Length;
            _spawnedSegmentIndex++;
        }

        private void PopulateOnboardingSegment(TrackSegment segment, int index)
        {
            switch (index)
            {
                case 0:
                    // Başlangıç koşusu: sadece düz simit hattı
                    SpawnSimitLine(segment, 0, 14f, 1.0f, 5, 2.2f);
                    break;

                case 1:
                    // Adım 1 (Sağa/Sola kaydır): Ortada tek engel (devrilmiş koltuk temsili)
                    SpawnObstacleInSegment(segment, ObstacleKind.FullBlock, 0, 28f);
                    SpawnSimitLine(segment, 1, 18f, 1.0f, 4, 2.2f);
                    break;

                case 2:
                    // Adım 2 (Zıpla): 3 şeridi kaplayan alçak bariyer + zıplama simit yayı
                    SpawnObstacleInSegment(segment, ObstacleKind.LowBarrier, -1, 28f);
                    SpawnObstacleInSegment(segment, ObstacleKind.LowBarrier, 0, 28f);
                    SpawnObstacleInSegment(segment, ObstacleKind.LowBarrier, 1, 28f);
                    SpawnJumpSimitArc(segment, 0, 28f);
                    break;

                case 3:
                    // Adım 3 (Eğil): 3 şeridi kaplayan üst tente/tabela + alçak simitler
                    SpawnObstacleInSegment(segment, ObstacleKind.HighGate, -1, 28f);
                    SpawnObstacleInSegment(segment, ObstacleKind.HighGate, 0, 28f);
                    SpawnObstacleInSegment(segment, ObstacleKind.HighGate, 1, 28f);
                    SpawnSimitLine(segment, 0, 24f, 0.55f, 4, 2.2f);
                    break;

                case 4:
                    // Adım 4 (Güçlendirici tanıtımı + normal akışa giriş)
                    SpawnPowerUp(segment, CollectibleType.Nazar, 0, 12f, 1.15f);
                    SpawnSimitLine(segment, 0, 16f, 1.0f, 5, 2.2f);
                    break;
            }
        }

        private void PopulateProceduralSegment(TrackSegment segment)
        {
            float distance = gameManager != null ? gameManager.TotalDistanceMeters : 0f;
            RunBalanceConfig cfg = gameManager != null ? gameManager.BalanceConfig : null;

            float difficulty = cfg != null ? cfg.EvaluateDifficulty01(distance) : Mathf.Clamp01(distance / 1800f);
            float spawnChance = cfg != null ? cfg.EvaluateObstacleChance(distance) : Mathf.Lerp(0.45f, 0.78f, difficulty);
            float dolmusChance = (cfg != null ? cfg.maxDolmusChance : 0.28f) * difficulty;
            float doorChance = (cfg != null ? cfg.maxOpeningDoorChance : 0.24f) * difficulty;
            float rampChance = cfg != null ? cfg.rampCarChance : 0.22f;

            int primarySafeLane = Random.Range(-1, 2);

            for (int r = 0; r < RowLocalZOffsets.Length; r++)
            {
                float rowZ = RowLocalZOffsets[r];
                int safeLane = r == 0 ? primarySafeLane : Random.Range(-1, 2);
                bool dolmusSpawnedInRow = false;

                for (int lane = -1; lane <= 1; lane++)
                {
                    if (lane == safeLane)
                    {
                        float roll = Random.value;
                        if (roll < 0.22f)
                        {
                            ObstacleKind passable = Random.value < 0.5f ? ObstacleKind.LowBarrier : ObstacleKind.HighGate;
                            SpawnObstacleInSegment(segment, passable, lane, rowZ);
                            if (passable == ObstacleKind.LowBarrier)
                            {
                                SpawnJumpSimitArc(segment, lane, rowZ);
                            }
                        }
                        else if (r == 0 && _rampCarPool != null && roll < 0.22f + rampChance)
                        {
                            // Rampalı araba üstünden geçilebilir güvenli hat + tavan simitleri
                            SpawnObstacleInSegment(segment, ObstacleKind.RampCar, lane, rowZ + 2f);
                            SpawnSimitLine(segment, lane, rowZ + 1f, 2.55f, 4, 2.0f);
                        }
                        else if (r == 0)
                        {
                            SpawnSimitLine(segment, lane, rowZ - 4f, 1.0f, 5, 2.1f);
                        }

                        continue;
                    }

                    if (Random.value > spawnChance)
                    {
                        continue;
                    }

                    ObstacleKind chosen = PickTrafficObstacleKind(dolmusChance, doorChance, rampChance, dolmusSpawnedInRow);
                    if (chosen == ObstacleKind.Dolmus)
                    {
                        dolmusSpawnedInRow = true;
                    }

                    SpawnObstacleInSegment(segment, chosen, lane, rowZ);
                }
            }

            _segmentsSinceLastPowerUp++;
            if (_segmentsSinceLastPowerUp >= segmentsBetweenPowerUps)
            {
                _segmentsSinceLastPowerUp = 0;
                CollectibleType powerUp = PickRandomPowerUp();
                SpawnPowerUp(segment, powerUp, primarySafeLane, 16f, 1.25f);
            }
        }

        private ObstacleKind PickTrafficObstacleKind(float dolmusChance, float doorChance, float rampChance, bool dolmusAlreadyInRow)
        {
            float roll = Random.value;

            if (!dolmusAlreadyInRow && _dolmusPool != null && roll < dolmusChance)
            {
                return ObstacleKind.Dolmus;
            }

            roll -= dolmusChance;
            if (_parkedDoorPool != null && roll >= 0f && roll < doorChance)
            {
                return ObstacleKind.ParkedSedanDoor;
            }

            roll -= doorChance;
            if (_rampCarPool != null && roll >= 0f && roll < rampChance * 0.65f)
            {
                return ObstacleKind.RampCar;
            }

            float basicRoll = Random.value;
            if (basicRoll < 0.45f) return ObstacleKind.FullBlock;
            if (basicRoll < 0.75f) return ObstacleKind.LowBarrier;
            return ObstacleKind.HighGate;
        }

        private CollectibleType PickRandomPowerUp()
        {
            int idx = Random.Range(0, 4);
            return idx switch
            {
                0 => CollectibleType.Tea,
                1 => CollectibleType.Nazar,
                2 => CollectibleType.Magnet,
                _ => CollectibleType.Carpet
            };
        }

        private void SpawnObstacleInSegment(TrackSegment segment, ObstacleKind kind, int lane, float localZ)
        {
            SimpleObstacle obstacle = kind switch
            {
                ObstacleKind.FullBlock => _fullBlockPool.Get(),
                ObstacleKind.LowBarrier => _lowBarrierPool.Get(),
                ObstacleKind.HighGate => _highGatePool.Get(),
                ObstacleKind.RampCar => _rampCarPool != null ? _rampCarPool.Get() : _fullBlockPool.Get(),
                ObstacleKind.ParkedSedanDoor => _parkedDoorPool != null ? _parkedDoorPool.Get() : _fullBlockPool.Get(),
                ObstacleKind.Dolmus => _dolmusPool != null ? _dolmusPool.Get() : _fullBlockPool.Get(),
                _ => _fullBlockPool.Get()
            };

            obstacle.ResetForPool();
            obstacle.transform.SetParent(segment.transform, false);
            obstacle.transform.localPosition = new Vector3(lane * laneWidth, 0f, localZ);
            obstacle.transform.localRotation = Quaternion.identity;
            obstacle.SetupDynamicBehavior(playerTransform, gameManager, lane);
            segment.RegisterObstacle(obstacle);
        }

        private void SpawnSimitLine(TrackSegment segment, int lane, float startLocalZ, float localY, int count, float spacing)
        {
            if (_simitPool == null)
            {
                return;
            }

            float x = lane * laneWidth;
            for (int i = 0; i < count; i++)
            {
                CollectibleItem simit = _simitPool.Get();
                simit.transform.SetParent(segment.transform, false);
                simit.InitializeAtLocalPosition(new Vector3(x, localY, startLocalZ + i * spacing));
                segment.RegisterCollectible(simit);
            }
        }

        private void SpawnJumpSimitArc(TrackSegment segment, int lane, float centerLocalZ)
        {
            if (_simitPool == null)
            {
                return;
            }

            float x = lane * laneWidth;
            for (int i = -2; i <= 2; i++)
            {
                float norm = i / 2f; // -1 .. +1
                float arcY = 1.05f + (1f - norm * norm) * 1.45f;
                CollectibleItem simit = _simitPool.Get();
                simit.transform.SetParent(segment.transform, false);
                simit.InitializeAtLocalPosition(new Vector3(x, arcY, centerLocalZ + i * 1.9f));
                segment.RegisterCollectible(simit);
            }
        }

        private void SpawnPowerUp(TrackSegment segment, CollectibleType type, int lane, float localZ, float localY)
        {
            ObjectPool<CollectibleItem> pool = type switch
            {
                CollectibleType.Tea => _teaPool,
                CollectibleType.Nazar => _nazarPool,
                CollectibleType.Magnet => _magnetPool,
                CollectibleType.Carpet => _carpetPool,
                _ => null
            };

            if (pool == null)
            {
                return;
            }

            CollectibleItem item = pool.Get();
            item.transform.SetParent(segment.transform, false);
            item.InitializeAtLocalPosition(new Vector3(lane * laneWidth, localY, localZ));
            segment.RegisterCollectible(item);
        }

        private void RecycleOldestSegment()
        {
            TrackSegment oldest = _activeSegments.Dequeue();
            oldest.ReleaseAllAttachments(this);
            _segmentPool.Release(oldest);
        }

        private void RecycleOldSkyCollectibles(float playerZ)
        {
            for (int i = _looseSkyCollectibles.Count - 1; i >= 0; i--)
            {
                CollectibleItem item = _looseSkyCollectibles[i];
                if (item == null || item.IsCollected || item.transform.position.z < playerZ - 12f)
                {
                    if (item != null)
                    {
                        ReleaseCollectible(item);
                    }

                    _looseSkyCollectibles.RemoveAt(i);
                }
            }
        }
    }
}
