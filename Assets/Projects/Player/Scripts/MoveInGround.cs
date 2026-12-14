using UnityEngine;
using UnityEngine.InputSystem;

namespace Projects.Player
{
    public class MoveInGround : AbsMove
    {
        public MoveInGround(
            Rigidbody rb,
            Transform transform,
            InputAction move,
            InputAction sprint,
            float moveSpeed) : base(rb, transform, move, sprint, moveSpeed) { }

        public override void Move()
        {
            base.Move();

            bool isSprinting = _sprint != null && _sprint.IsPressed() && moveInput.sqrMagnitude > 0f;
            _currentSpeed = isSprinting ? _moveSpeed * 1.8f : _moveSpeed;

            _rb.linearVelocity = new Vector3(
                moveDirection.x * _currentSpeed,
                _rb.linearVelocity.y,
                moveDirection.z * _currentSpeed);
        }
    }
}
