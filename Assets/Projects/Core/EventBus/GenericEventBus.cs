using System;
namespace Projects.Core.EventBus
{
    public interface IEvent{} //Interface IEvent

    public static class GenericEventBus<T> where T : struct, IEvent
    {
        private static event Action<T> OnEvent;
               
        public static void Subscribe(Action<T> listener)
        {
            if(listener == null) return;
            OnEvent += listener;
        }

        public static void Unsubscribe(Action<T> listener)
        {
            if(listener == null) return;
            OnEvent -= listener;
        }

        public static void Publish(T eventData)
        {
            OnEvent?.Invoke(eventData);
        }

        public static void Clear()
        {
            OnEvent = null;
        }           
    }
} 