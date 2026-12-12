using System;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesContext : IDisposable
    {
        private GameplayStateMachine _gameplayStateMachine;

        private bool _isRunning;
        
        public GameplayStatesContext(GameplayStateMachine gameplayStateMachine)
        {
            _gameplayStateMachine = gameplayStateMachine;
        }

        public IUpdatableState ActiveState => _isRunning ? _gameplayStateMachine.ActiveState : null;
        public IReadonlyEvent<IUpdatableState> StateChanged => _gameplayStateMachine.StateChanged;

        public void Run()
        {
            _isRunning = true;
            _gameplayStateMachine.Enter();
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;
            
            _gameplayStateMachine.Update(deltaTime);
        }

        public void Dispose()
        {
            _isRunning = false;
            _gameplayStateMachine?.Dispose();
        }
    }
}
