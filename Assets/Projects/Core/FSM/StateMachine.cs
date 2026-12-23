using System;
using System.Collections.Generic;

namespace Projects.Core.FSM
{
    public class StateMachine
    {
        private readonly struct Transition
        {
            public readonly IState state;
            public readonly Func<bool> condition;
            public Transition(IState state, Func<bool> condition)
            {
                this.state = state;
                this.condition = condition;
            }
        }
        
        private readonly List<Transition> _anyTransition = new(); //Rule State
        private List<Transition> _currentTransition = new();

        //Dictionary lưu danh sách  
        private readonly Dictionary<IState, List<Transition>> _transition = new(); 
        public IState CurrentState { get; private set; } 
        
        #region Initialize
        public void Initialize(IState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            CurrentState = state;
            _transition.TryGetValue(CurrentState, out _currentTransition);
            CurrentState.Enter();
        }
        #endregion

        #region AddTransition
        public void AddTransition(IState from, IState to, Func<bool> condition)
        {
            if (from == null || to == null || condition == null) return;
            //kiểm tra có IState from nằm trong dictionary ko?
            if (!_transition.TryGetValue(from, out List<Transition> list))
            {   
                //trên false = không có key trong dict
                //then thêm key kèm list vào dict
                list = new();
                _transition[from] = list;
            }
            //có thì out vào list rồi thêm
            list.Add(new Transition(to, condition));
            if (ReferenceEquals(from, CurrentState))
            {
                _currentTransition = list;
            }
        }
        #endregion 

        #region AddAnyTransition
        public void AddAnyTransition(IState state, Func<bool> condition)
        {
            if (state == null || condition == null) return;
            _anyTransition.Add(new Transition(state, condition));
        }
        #endregion 

        #region ChangeState
        public void ChangeState(IState state, bool allowReenter = false)
        {
            if (state == null) return;
            if (!allowReenter && ReferenceEquals(state, CurrentState)) return;
            CurrentState?.Exit();
            CurrentState = state;
            _transition.TryGetValue(CurrentState, out _currentTransition);
            CurrentState.Enter();
        }
        #endregion

        #region EvaluateTransitions
        private IState EvaluateTransitions()
        {
            for (int i = 0; i < _anyTransition.Count; i++)
            {
                if (_anyTransition[i].condition()) return _anyTransition[i].state;
            }
            if (_currentTransition != null)
            {
                for (int i = 0; i < _currentTransition.Count; i++)
                {
                    if (_currentTransition[i].condition()) return _currentTransition[i].state;
                }
            }
            return null;
        }
        #endregion 

        #region Update Cycle Life
        public void Update()
        {
            IState ruleState = EvaluateTransitions();
            if (ruleState != null) ChangeState(ruleState);
            CurrentState?.Update();
        }

        public void FixedUpdate() { CurrentState?.FixedUpdate(); }
        #endregion  
    }
}
