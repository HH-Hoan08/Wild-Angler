using Projects.Player.Scripts;
using UnityEngine;
using Projects.Core.FSM;

namespace Projects.Player.States
{
    public class JumpState : BaseEntityState
    {
        private static readonly int JumpHash = Animator.StringToHash("Jump");

        public JumpState(PlayerController player, StateMachine machine)
            : base(player, machine) { }

        public override void Enter()
        {   
            Rb.useGravity = true; 
            if (Anim != null) Anim.CrossFadeInFixedTime(JumpHash, 0.1f);
            Rb.linearVelocity = new Vector3(Rb.linearVelocity.x, 0f, Rb.linearVelocity.z);
            Rb.AddForce(Vector3.up * Player.JumpForce, ForceMode.Impulse);
        }

        public override void Update()
        {
            
        }

        public override void FixedUpdate()
        {
            Player.ApplyHorizontalVelocity(Player.MoveSpeed);
        }
    }
}