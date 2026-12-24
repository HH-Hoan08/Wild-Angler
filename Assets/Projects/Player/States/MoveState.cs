using Projects.Player.Scripts;
using System;
using UnityEngine;
using Projects.Core.FSM;
namespace Projects.Player.States
{
    public class MoveState : BaseEntityState
    {
        private static readonly int MoveHash = Animator.StringToHash("Move");
        private Vector3 _moveDirection;
        
        public MoveState(EntityController entity, StateMachine machine)
            : base(entity, machine) { }

        public override void Enter()
        {
            if (Anim != null)
                Anim.CrossFadeInFixedTime(MoveHash, 0.1f);
        }

        public override void Update()
        {
            Vector2 input = Entity.MoveInput;
            if (input.sqrMagnitude <= 0.01f)
            {
                Machine.ChangeState(Entity.IdleState);
                return;
            }

            _moveDirection = new Vector3(input.x, 0f, input.y).normalized;
        }

        public override void FixedUpdate()
        {
            // Logic vật lý luôn đặt trong FixedUpdate().
            Vector3 targetVelocity = _moveDirection * Entity.MoveSpeed;
            targetVelocity.y = Rb.linearVelocity.y;
            Rb.linearVelocity = targetVelocity;

            if (_moveDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(_moveDirection, Vector3.up);
                Rb.MoveRotation(Quaternion.Slerp(Rb.rotation, targetRotation, Entity.TurnSpeed * Time.fixedDeltaTime));
            }
        }
    }
}