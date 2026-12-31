using System.Collections.Generic;
using UnityEngine;

namespace Projects.Core.ObjectPool
{
    public class PoolManager
    {
        private readonly Dictionary<Component, object> _pools = new Dictionary<Component, object>();

        public ComponentPool<T> GetOrCreatePool<T>(T prefab, Transform parent = null) where T : Component
        {
            if (prefab == null) return null;

            if (_pools.TryGetValue(prefab, out object existingPool))
            {
                return (ComponentPool<T>)existingPool;
            }

            var newPool = new ComponentPool<T>(prefab, parent);
            _pools.Add(prefab, newPool);
            return newPool;
        }

        public T Get<T>(T prefab, Transform parent = null) where T : Component
        {
            return GetOrCreatePool(prefab, parent)?.Get();
        }

        public void Release<T>(T prefab, T instance) where T : Component
        {
            if (prefab == null || instance == null) return;

            if (_pools.TryGetValue(prefab, out object existingPool))
            {
                ((ComponentPool<T>)existingPool).Release(instance);
            }
        }

        public void Clear()
        {
            _pools.Clear();
        }
    }
}
