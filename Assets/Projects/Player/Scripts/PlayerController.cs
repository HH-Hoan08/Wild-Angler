using Projects.Player.Scripts;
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

        [Header("Scripts")]
        [SerializeField] private EntityController _entity;
        [Header("Debug UI / Giao diện gỡ lỗi")]
        [SerializeField] private TMP_Text _textLog;
        
        #endregion

        #region Variables: Internal References & States
        private Rigidbody _rb;
        private PlayerInput _playerInput;
        private PlayerBinder _binder;
        private AbsMove _movementGround;
        private CheckLayer _checkLayer;

        private float _currentSpeed;
        private float _xRotation = 0f;
        private AbsMove _currentMovement;
        #endregion

        #region Unity Lifecycle Methods
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.constraints = RigidbodyConstraints.FreezeRotation;

            _playerInput = GetComponent<PlayerInput>();
            _binder = new PlayerBinder(_playerInput);

            _entity = GetComponent<EntityController>();
            _entity?.SetMoveSpeed(_moveSpeed);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            _movementGround = new MoveInGround(_rb, transform, _binder, _moveSpeed);
            _checkLayer = new CheckLayer(_cameraPlayer, _rayLength, _walkableLayers);
        }

        private void OnEnable() => _binder?.EnableAll();

        private void OnDisable() => _binder?.DisableAll();

        private void Update()
        {
            ControllerView();
            _checkLayer.CheckSurface();

            InputAction jumpAction = _binder.GetAction(NameInputAction.Jump);
            if (_checkLayer.IsGrounded && jumpAction != null && jumpAction.WasPressedThisFrame())
                PlayerJump();

            DebugLog();
        }

        private void FixedUpdate()
        {
            SelectMovementState();
            _currentMovement?.Move();
        }
        #endregion

        #region Movement & Action Logic
        private void SelectMovementState()
        {
            // shortcut: chưa có MoveInWater, mọi bề mặt tạm dùng MoveInGround
            _currentMovement = _checkLayer.surface switch
            {
                CheckLayer.SurfaceType.Ground => _movementGround,
                _ => _movementGround
            };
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
            _textLog.text = $"Tốc độ: {_currentSpeed:F1}\n" +
                            $"Bề mặt: {_checkLayer.surface}\n" +
                            $"Chạm đất: {_checkLayer.IsGrounded}";
        }
        #endregion
    }
}
