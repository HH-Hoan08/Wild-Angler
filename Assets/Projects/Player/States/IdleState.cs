using Projects.Player.Scripts;
using System;
using UnityEngine;
using Projects.Core.FSM;
namespace Projects.Player.States
{
    public class IdleState : BaseEntityState
    {
        public IdleState(EntityController entity, StateMachine machine)
        : base(entity, machine) { }

        private static readonly int IdleHash = Animator.StringToHash("Idle");

        public override void Enter()
        {
            if (Anim != null) Anim.CrossFadeInFixedTime(IdleHash, 0.1f);
            Rb.linearVelocity = new Vector3(0f, Rb.linearVelocity.y, 0f);
        }

        public override void Update()
        {
            if (Entity.MoveInput.sqrMagnitude > 0.01f)
            {
                Machine.ChangeState(Entity.MoveState);
                return;
            }
        }
    }
}