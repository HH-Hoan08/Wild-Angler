using Projects.Core.FSM;
using Projects.Player.States;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Projects.Player
{
    [RequireComponent(typeof(PlayerInput), typeof(Rigidbody), typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        #region Variables: Inspector Settings
        [Header("Movement Settings / Cài đặt di chuyển")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _jumpForce = 5f;

        [Header("Look / Camera Settings / Cài đặt góc nhìn Camera")]
        [SerializeField] private Transform _cameraPlayer;
        [SerializeField] private float _sentiviteMouse = 0.2f;

        [Header("Ground Check Settings / Cài đặt kiểm tra mặt đất")]
        [SerializeField] private float _rayLength = 1.1f;
        [SerializeField] private LayerMask _walkableLayers;

        [Header("Visual")]
        [SerializeField] private Animator _animator;

        [Header("Debug UI / Giao diện gỡ lỗi")]
        [SerializeField] private TMP_Text _textLog;
        #endregion

        #region Variables: Internal References & States
        private Rigidbody _rb;
        private PlayerInput _playerInput;
        private PlayerBinder _binder;
        private CheckLayer _checkLayer;
        private StateMachine _stateMachine;

        private float _currentSpeed;
        private float _xRotation = 0f;

        public Rigidbody Rb => _rb;
        public Animator Anim => _animator;
        public float MoveSpeed => _moveSpeed;
        public Vector2 MoveInput { get; private set; }
        public bool IsSprinting { get; private set; }

        public IdleState IdleState { get; private set; }
        public MoveState MoveState { get; private set; }
        #endregion

        #region Unity Lifecycle Methods
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.constraints = RigidbodyConstraints.FreezeRotation;

            _playerInput = GetComponent<PlayerInput>();
            _binder = new PlayerBinder(_playerInput);

            if (_animator == null)
                _animator = GetComponentInChildren<Animator>();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            _checkLayer = new CheckLayer(_cameraPlayer, _rayLength, _walkableLayers);

            _stateMachine = new StateMachine();
            IdleState = new IdleState(this, _stateMachine);
            MoveState = new MoveState(this, _stateMachine);
            _stateMachine.Initialize(IdleState);
        }

        private void OnEnable() => _binder?.EnableAll();

        private void OnDisable() => _binder?.DisableAll();

        private void Update()
        {
            ReadInput();
            ControllerView();
            _checkLayer.CheckSurface();

            InputAction jumpAction = _binder.GetAction(NameInputAction.Jump);
            if (_checkLayer.IsGrounded && jumpAction != null && jumpAction.WasPressedThisFrame())
                PlayerJump();

            _stateMachine.Update();
            DebugLog();
        }

        private void FixedUpdate()
        {
            _stateMachine.FixedUpdate();
        }
        #endregion

        #region Movement & Action Logic
        private void ReadInput()
        {
            InputAction moveAction = _binder.GetAction(NameInputAction.Move);
            MoveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

            InputAction sprintAction = _binder.GetAction(NameInputAction.Sprint);
            IsSprinting = sprintAction != null && sprintAction.IsPressed();
        }

        private void PlayerJump()
        {
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }

        private void ControllerView()
        {
            InputAction lookAction = _binder.GetAction(NameInputAction.Look);
            if (lookAction == null || _cameraPlayer == null) return;

            Vector2 mouseDelta = lookAction.ReadValue<Vector2>() * _sentiviteMouse;

            _xRotation = Mathf.Clamp(_xRotation - mouseDelta.y, -90f, 90f);
            _cameraPlayer.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseDelta.x);
        }
        #endregion

        #region Debugging
        private void DebugLog()
        {
            if (_textLog == null) return;

            _currentSpeed = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z).magnitude;
            _textLog.text = $"State: {_stateMachine.CurrentState?.GetType().Name}\n" +
                            $"Sppeed: {_currentSpeed:F1}\n" +
                            $"Type Surface: {_checkLayer.Surface}\n" +
                            $"Is ground: {_checkLayer.IsGrounded}";
        }
        #endregion
    }
}
