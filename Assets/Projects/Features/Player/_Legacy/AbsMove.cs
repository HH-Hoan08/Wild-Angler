using UnityEngine;
using UnityEngine.InputSystem;

using Projects.Features.Player.Input;

namespace Projects.Features.Player.Legacy
{
    public abstract class AbsMove
    {
        protected readonly Rigidbody _rb;
        protected readonly Transform _transform;
        protected readonly InputAction _move;
        protected readonly InputAction _sprint;
        protected readonly float _moveSpeed;
        
        protected float _currentSpeed;
        protected Vector2 moveInput;
        protected Vector3 moveDirection;

        protected AbsMove(
            Rigidbody rb,
            Transform transform,
            PlayerBinder binder,
            float moveSpeed)
        {
            this._rb = rb;
            this._transform = transform;
            this._move = binder.GetAction(NameInputAction.Move);
            this._sprint = binder.GetAction(NameInputAction.Sprint);
            this._moveSpeed = moveSpeed;
        }
        
        public virtual void Move()
        {
            moveInput = this._move.ReadValue<Vector2>();
            moveDirection = (moveInput.y * this._transform.forward + moveInput.x * this._transform.right).normalized;
        }
    }
}
