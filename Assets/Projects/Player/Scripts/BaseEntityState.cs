using System;
using UnityEngine;
using Projects.Core.FSM;
namespace Projects.Player.Scripts
{
    public abstract class BaseEntityState : IState
    {
        protected readonly EntityController Entity;
        protected readonly StateMachine Machine;
        protected readonly Rigidbody Rb;
        protected readonly Animator Anim;

        protected BaseEntityState(EntityController entity, StateMachine machine)
        {
            Entity = entity;
            Machine = machine;
            Rb = entity.Rb;
            Anim = entity.Anim;
        }
        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void FixedUpdate() { }
        public virtual void Exit() { }
    }
}