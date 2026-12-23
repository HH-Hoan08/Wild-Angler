using Projects.Player.Scripts;
using System;
using Projects.Core.FSM;
namespace Project.Player.States
{
    public class IdleState : BaseEntityState
    {
        public IdleState(EntityController entity, StateMachine machine)
        : base(entity, machine) { }
    }
}