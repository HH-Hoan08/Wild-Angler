using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Projects.Core.EventBus;
namespace Projects.Core.GameEvents
{  
    public class GameplayEventTester : MonoBehaviour
    {
        [SerializeField] private float _maxHp = 100;
        private float _currentHp = 100;


        private void Awake()
        {
            _currentHp = _maxHp;
        }   

        private void Update()
        {   
            if(Keyboard.current == null) return;

            if(Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _currentHp = Math.Max(0f, _currentHp - 10) ;
                GenericEventBus<PlayerDamgeEvent>.Publish(new PlayerDamgeEvent(10, _currentHp, _maxHp));
            }
            if(Keyboard.current.fKey.wasPressedThisFrame)
            {
                _currentHp += 10;
                GenericEventBus<FishCaughtEvent>.Publish(new FishCaughtEvent("Cá chà bặc", 100));
            }
        }
    }
}
