using Projects.Player.Scripts;
using UnityEngine;
using Projects.Core.FSM;

namespace Projects.Player.States
{
    public class MoveState : BaseEntityState
    {
        private static readonly int MoveHash = Animator.StringToHash("Move");
        private Vector3 _moveDirection;

        public MoveState(PlayerController player, StateMachine machine)
            : base(player, machine) { }

        public override void Enter()
        {
            if (Anim != null)
                Anim.CrossFadeInFixedTime(MoveHash, 0.1f);
        }

        public override void Update()
        {
            Vector2 input = Player.MoveInput;
            if (input.sqrMagnitude <= 0.01f)
            {
                Machine.ChangeState(Player.IdleState);
                return;
            }

            _moveDirection = (Player.transform.right * input.x + Player.transform.forward * input.y).normalized;
        }

        public override void FixedUpdate()
        {
            float speed = Player.IsSprinting ? Player.MoveSpeed * 1.8f : Player.MoveSpeed;
            Rb.linearVelocity = new Vector3(
                _moveDirection.x * speed,
                Rb.linearVelocity.y,
                _moveDirection.z * speed);
        }
    }
}