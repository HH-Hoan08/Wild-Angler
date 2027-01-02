using System.Collections.Generic;
using UnityEngine;

namespace Projects.Core.ObjectPool
{
    public interface IComponentPool
    {
        void Clear();
    }

    public class ComponentPool<T> : IComponentPool where T : Component
    {
        private readonly Stack<T> _stack = new Stack<T>();
        private readonly T _prefab;
        private readonly Transform _parent;

        public ComponentPool(T prefab, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;
        }

        public T Get()
        {
            T item = null;
            while (_stack.Count > 0 && item == null)
            {
                item = _stack.Pop();
            }

            if (item == null)
            {
                item = Object.Instantiate(_prefab, _parent);
            }

            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            if (item == null || !item.gameObject.activeSelf) return;

            item.gameObject.SetActive(false);
            _stack.Push(item);
        }

        public void Clear()
        {
            while (_stack.Count > 0)
            {
                T item = _stack.Pop();
                if (item != null)
                    Object.Destroy(item.gameObject);
            }
        }
    }
}
