using UnityEngine;
using Projects.Core.FSM;
using Projects.Core.EventBus;
using Projects.Core.Events;
using System;

namespace Projects.Features.Player.States
{
    public class MoveState : BaseEntityState
    {
        private static readonly int MoveHash = Animator.StringToHash("Move");
        public MoveState(PlayerController player, StateMachine machine)
            : base(player, machine) { }

        public override void Enter()
        {   
            if (Anim != null)
                Anim.CrossFadeInFixedTime(MoveHash, 0.1f);
        }

        public override void Update()
        {
        }

        public override void FixedUpdate()
        {   
            float speed = Player.IsSprinting ? Player.MoveSpeed * 1.8f : Player.MoveSpeed;
            Player.ApplyHorizontalVelocity(speed);
            Player.CurrentStamina = Math.Max(0f, Player.CurrentStamina - 0.1f);
            GenericEventBus<PlayerStaminaEvent>.Publish(new PlayerStaminaEvent(Player.CurrentStamina , Player.StaminaMax));
        }
    }
}