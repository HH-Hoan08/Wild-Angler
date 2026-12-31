using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace Projects.Features.Player.Input
{
    public enum NameInputAction { Move, Jump, Sprint, Look , Fly}

    public class PlayerBinder
    {
        private readonly Dictionary<NameInputAction, InputAction> _actions = new();

        public PlayerBinder(PlayerInput input)
        {
            foreach (NameInputAction actionType in Enum.GetValues(typeof(NameInputAction)))
            {
                InputAction foundAction = input.actions.FindAction(actionType.ToString());
                if (foundAction != null)
                {
                    _actions[actionType] = foundAction;
                }
            }
        }

        public InputAction GetAction(NameInputAction actionType)
        {
            return _actions.TryGetValue(actionType, out var action) ? action : null;
        }

        public void EnableAll()
        {
            foreach (var action in _actions.Values)
                action.Enable();
        }

        public void DisableAll()
        {
            foreach (var action in _actions.Values)
                action.Disable();
        }
    }
}
