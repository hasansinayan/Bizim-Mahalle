using System.Collections.Generic;
using UnityEngine;

namespace Kornaaa.Core
{
    /// <summary>
    /// Koşu sırasında Instantiate/Destroy ve GC allocation önleyen genel bileşen havuzu.
    /// </summary>
    public sealed class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Stack<T> _available;

        public ObjectPool(T prefab, int initialCapacity, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;
            _available = new Stack<T>(initialCapacity);

            for (int i = 0; i < initialCapacity; i++)
            {
                T instance = CreateInstance();
                instance.gameObject.SetActive(false);
                _available.Push(instance);
            }
        }

        public T Get()
        {
            T instance = _available.Count > 0 ? _available.Pop() : CreateInstance();
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            if (instance == null)
            {
                return;
            }

            instance.gameObject.SetActive(false);
            if (_parent != null)
            {
                instance.transform.SetParent(_parent, false);
            }

            _available.Push(instance);
        }

        private T CreateInstance()
        {
            T instance = Object.Instantiate(_prefab, _parent);
            return instance;
        }
    }
}
