using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStateMachine : StateMachine<IUpdatableState>
    {
        private readonly ReactiveEvent<IUpdatableState> _stateChanged = new();
        public IReadonlyEvent<IUpdatableState> StateChanged => _stateChanged;

        protected override void OnStateChanged(IUpdatableState state) => _stateChanged.Invoke(state);

        public GameplayStateMachine(List<IDisposable> disposables) : base(disposables)
        {
        }

        public GameplayStateMachine() : base(new List<IDisposable>())
        {
        }

        public IUpdatableState ActiveState => CurrentState;

        protected override void UpdateLogic(float deltaTime)
        {
            base.UpdateLogic(deltaTime);
            
            CurrentState?.Update(deltaTime);
        }
    }
}
