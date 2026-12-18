using System;
using Projects.Core;
namespace Projects.Core.EventBus
{
    #region Event for player
    //Event for player damage
    public readonly struct PlayerDamgeEvent : IEvent
    {
        public readonly float damage;
        public readonly float currentHealth;
        public readonly float healthPoint;

        //Constructor
        public PlayerDamgeEvent(float damage, float currentHealth, float healthPoint)
        {
            this.damage = damage;
            this.currentHealth = currentHealth;
            this.healthPoint = healthPoint;
        }
    }
    #endregion

    public readonly struct FishCaughtEvent : IEvent
    {
        public readonly string fishName;
        public readonly int score;

        public FishCaughtEvent(string fishName, int score)
        {
            this.fishName = fishName;
            this.score = score;
        }
    }
}