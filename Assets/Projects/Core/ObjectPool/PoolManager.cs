using System.Collections.Generic;
using UnityEngine;

namespace Projects.Core.ObjectPool
{
    public class PoolManager
    {
        private readonly Dictionary<Component, IComponentPool> _pools = new Dictionary<Component, IComponentPool>();

        public ComponentPool<T> GetOrCreatePool<T>(T prefab, Transform parent = null) where T : Component
        {
            if (prefab == null) return null;

            if (_pools.TryGetValue(prefab, out IComponentPool existingPool))
            {
                return (ComponentPool<T>)existingPool;
            }

            var newPool = new ComponentPool<T>(prefab, parent);
            _pools.Add(prefab, newPool);
            return newPool;
        }

        //Gets an instance of the specified prefab from the pool, creating a new pool if necessary.
        public T Get<T>(T prefab, Transform parent = null) where T : Component
        {
            return GetOrCreatePool(prefab, parent)?.Get();
        }
        //Releases an instance of the specified prefab back to the pool.
        public void Release<T>(T prefab, T instance) where T : Component
        {
            if (prefab == null || instance == null) return;

            if (_pools.TryGetValue(prefab, out IComponentPool existingPool))
            {
                ((ComponentPool<T>)existingPool).Release(instance);
            }
        }

        public void Clear()
        {
            foreach (IComponentPool pool in _pools.Values)
            {
                pool.Clear();
            }
            _pools.Clear();
        }
    }
}
