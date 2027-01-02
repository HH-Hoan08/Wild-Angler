using System.Collections.Generic;
using UnityEngine;

namespace Projects.Core.ObjectPool
{
    public interface IComponentPool
    {
        void Clear();
    }

    /// <summary>
    /// Hook tùy chọn: component nào cần tự reset trạng thái khi lấy ra / cất vào thì implement.
    /// </summary>
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
    }

    public class ComponentPool<T> : IComponentPool where T : Component
    {
        private readonly Stack<T> _stack = new();
        private readonly T _prefab;
        private readonly Transform _parent;

        public ComponentPool(T prefab, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;
        }

        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                T item = Object.Instantiate(_prefab, _parent);
                item.gameObject.SetActive(false);
                _stack.Push(item);
            }
        }

        public T Get()
        {
            T item = null;

            // Bỏ qua object đã bị Destroy() từ bên ngoài (chống MissingReferenceException).
            while (_stack.Count > 0 && item == null)
                item = _stack.Pop();

            if (item == null)
                item = Object.Instantiate(_prefab, _parent);

            item.gameObject.SetActive(true);

            // Tránh GetComponent lặp lại nếu T đã implement trực tiếp IPoolable.
            if (item is IPoolable poolable)
                poolable.OnSpawn();

            return item;
        }

        public void Release(T item)
        {
            // Chống null và double-release (trả 2 lần cùng 1 object vào Stack).
            if (item == null || !item.gameObject.activeSelf) return;

            if (item is IPoolable poolable)
                poolable.OnDespawn();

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
