using UnityEngine;
using Projects.Core.FSM;

namespace Projects.Features.Player.States
{
    public abstract class BaseEntityState : IState
    {
        protected readonly PlayerController Player;
        protected readonly StateMachine Machine;
        protected readonly Rigidbody Rb;
        protected readonly Animator Anim;

        protected BaseEntityState(PlayerController player, StateMachine machine)
        {
            Player = player;
            Machine = machine;
            Rb = player.Rb;
            Anim = player.Anim;
        }

        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void FixedUpdate() { }
        public virtual void Exit() { }
    }
}