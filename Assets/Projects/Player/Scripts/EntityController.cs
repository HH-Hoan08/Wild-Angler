using UnityEngine;
using Projects.Player.States;
using Projects.Core.FSM;
namespace Projects.Player.Scripts
{
    public class EntityController : MonoBehaviour
    {
        #region Setup
        [Header("Movement Settings")]
        [SerializeField] private float _turnSpeed = 12f;
    
        [Header("Visual")]
        [SerializeField] private Animator _animator;
        #endregion
        public Rigidbody Rb { get; private set; }
        public Animator Anim => _animator;
        public float MoveSpeed { get; private set; }
        public float TurnSpeed => _turnSpeed;
        public Vector2 MoveInput { get; private set; }
        
        private StateMachine _stateMachine;
        public IdleState IdleState { get; private set; }
        public MoveState MoveState { get; private set; }
        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody>();
            _stateMachine = new StateMachine();
            IdleState = new IdleState(this, _stateMachine);
            MoveState = new MoveState(this, _stateMachine);
            _stateMachine.Initialize(IdleState);
        }

        public void SetMoveSpeed(float moveSpeed) => MoveSpeed = moveSpeed;
        public void SetMoveInput(Vector2 input) => MoveInput = input;


        private void Update()
        {
            _stateMachine.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.FixedUpdate();
        }
    }
}

