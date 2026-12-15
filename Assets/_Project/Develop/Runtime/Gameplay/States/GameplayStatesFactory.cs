using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Meta.Features.OutcomesGame;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;
using _Project.Develop.Runtime.Utilities.SceneManagement;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesFactory
    {
        private readonly DIContainer _container;

        public GameplayStatesFactory(DIContainer container)
        {
            _container = container;
        }

        private WinState CreateWinState()
        {
            return new WinState(
                _container.Resolve<OutcomesCounterService>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<WalletService>(),
                _container.Resolve<LevelConfig>().WinGold);
        }

        private DefeatState CreateDefeatState()
        {
            return new DefeatState(
                _container.Resolve<OutcomesCounterService>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<SceneSwitcherService>());
        }

        public GameplayStateMachine CreateGameplayStateMachine()
        {
            LevelStartState start = _container.Resolve<LevelStartState>();
            StageProviderService stages = _container.Resolve<StageProviderService>();
            StageProcessState process = new StageProcessState(stages);
            WinState win = CreateWinState();
            DefeatState defeat = CreateDefeatState();

            GameplayStateMachine machine = new GameplayStateMachine();
            machine.AddState(start);
            machine.AddState(process);
            machine.AddState(win);
            machine.AddState(defeat);

            machine.AddTransition(start, process, new FuncCondition(() => start.Tower != null));
            machine.AddTransition(process, defeat, new FuncCondition(() => start.Tower.CurrentHealth.Value <= 0f));
            machine.AddTransition(process, win, new FuncCondition(() => stages.IsCompleted && !stages.HasNextStage()));
            return machine;
        }
    }
}
