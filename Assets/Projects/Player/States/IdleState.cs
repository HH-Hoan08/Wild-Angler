using Projects.Player.Scripts;
using UnityEngine;
using Projects.Core.FSM;

namespace Projects.Player.States
{
    public class IdleState : BaseEntityState
    {
        private static readonly int IdleHash = Animator.StringToHash("Idle");

        public IdleState(PlayerController player, StateMachine machine)
            : base(player, machine) { }

        public override void Enter()
        {
            if (Anim != null) Anim.CrossFadeInFixedTime(IdleHash, 0.1f);
            Rb.linearVelocity = new Vector3(0f, Rb.linearVelocity.y, 0f);
        }

        public override void Update()
        {
            if (Player.MoveInput.sqrMagnitude > 0.01f)
            {
                Machine.ChangeState(Player.MoveState);
            }
        }
    }
}