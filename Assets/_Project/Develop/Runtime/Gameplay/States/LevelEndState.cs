using _Project.Develop.Runtime.Utilities.StateMachineCore;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class LevelEndState : State, IUpdatableState
    {
        public LevelEndState(bool won) => Won = won;

        public bool Won { get; }

        public void Update(float deltaTime) { }
    }
}
