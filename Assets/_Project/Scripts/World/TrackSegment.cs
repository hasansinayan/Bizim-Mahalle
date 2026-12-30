using System.Collections.Generic;
using UnityEngine;
using Kornaaa.Gameplay;

namespace Kornaaa.World
{
    /// <summary>
    /// Havuzlanan tek bir yol parçası. Üzerinde doğurulan engelleri ve toplanabilirleri
    /// (Simit / Güçlendiriciler) tutar ve geri bırakıldığında hepsini temizler.
    /// </summary>
    public sealed class TrackSegment : MonoBehaviour
    {
        [SerializeField] private float length = 30f;

        private readonly List<SimpleObstacle> _attachedObstacles = new List<SimpleObstacle>(8);
        private readonly List<CollectibleItem> _attachedCollectibles = new List<CollectibleItem>(16);

        public float Length => length;
        public float EndZ => transform.position.z + length;
        public IReadOnlyList<SimpleObstacle> Obstacles => _attachedObstacles;

        public void RegisterObstacle(SimpleObstacle obstacle)
        {
            if (obstacle != null)
            {
                _attachedObstacles.Add(obstacle);
            }
        }

        public void RegisterCollectible(CollectibleItem collectible)
        {
            if (collectible != null)
            {
                _attachedCollectibles.Add(collectible);
            }
        }

        public void ReleaseAllAttachments(TrackGenerator owner)
        {
            for (int i = 0; i < _attachedObstacles.Count; i++)
            {
                owner.ReleaseObstacle(_attachedObstacles[i]);
            }

            _attachedObstacles.Clear();

            for (int i = 0; i < _attachedCollectibles.Count; i++)
            {
                owner.ReleaseCollectible(_attachedCollectibles[i]);
            }

            _attachedCollectibles.Clear();
        }
    }
}
