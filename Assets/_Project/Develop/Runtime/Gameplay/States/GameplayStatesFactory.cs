using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Conditions;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public static class GameplayStatesFactory
    {
        public static GameplayStateMachine CreateGameplayStateMachine(
            LevelStartState start, StageProviderService stages)
        {
            StageProcessState process = new StageProcessState(stages);
            LevelEndState win = new LevelEndState(won: true);
            LevelEndState defeat = new LevelEndState(won: false);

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
