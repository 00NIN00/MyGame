using System.Collections;
using _Project.Develop.Runtime.Meta.Features;
using _Project.Develop.Runtime.Meta.Features.OutcomesGame;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;
using _Project.Develop.Runtime.Utilities.SceneManagement;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public abstract class LevelEndState : State, IUpdatableState
    {
        private readonly OutcomesCounterService _outcomes;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly SceneSwitcherService _scenes;
        private Coroutine _save;
        private bool _recorded;
        private bool _returning;

        protected LevelEndState(OutcomesCounterService outcomes, ICoroutinesPerformer coroutines, SceneSwitcherService scenes)
        {
            _outcomes = outcomes;
            _coroutines = coroutines;
            _scenes = scenes;
        }

        protected abstract OutcomesType RecordResult();

        public override void Enter()
        {
            if (_recorded)
                return;

            _recorded = true;
            OutcomesType outcome = RecordResult();
            _save = _outcomes.AddOutcome(outcome);
            base.Enter();
        }

        public void Update(float deltaTime)
        {
            if (Input.GetKeyDown(KeyCode.Q))
                ReturnToMenu();
        }

        public void ReturnToMenu()
        {
            if (_returning || !_recorded)
                return;

            _returning = true;
            _coroutines.StartPerform(ReturnAfterSave());
        }

        private IEnumerator ReturnAfterSave()
        {
            yield return _save;
            yield return _scenes.ProcessSwitchTo(Scenes.MainMenu);
        }
    }
}
