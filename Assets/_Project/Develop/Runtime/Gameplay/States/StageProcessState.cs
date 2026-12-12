using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Utilities.StateMachineCore;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly StageProviderService _stages;

        public StageProcessState(StageProviderService stages) => _stages = stages;

        public override void Enter()
        {
            base.Enter();
            _stages.SwitchToNext();
            _stages.StartCurrent();
        }

        public void Update(float deltaTime)
        {
            if (_stages.IsCompleted && _stages.HasNextStage())
            {
                _stages.SwitchToNext();
                _stages.StartCurrent();
            }
            _stages.UpdateCurrent(deltaTime);
        }

        public override void Exit()
        {
            _stages.CleanupCurrent();
            base.Exit();
        }
    }
}
