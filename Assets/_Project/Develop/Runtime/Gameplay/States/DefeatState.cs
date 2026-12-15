using _Project.Develop.Runtime.Meta.Features;
using _Project.Develop.Runtime.Meta.Features.OutcomesGame;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;
using _Project.Develop.Runtime.Utilities.SceneManagement;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class DefeatState : LevelEndState
    {
        public DefeatState(OutcomesCounterService outcomes, ICoroutinesPerformer coroutines, SceneSwitcherService scenes)
            : base(outcomes, coroutines, scenes) { }

        protected override OutcomesType RecordResult() => OutcomesType.Defeat;
    }
}
