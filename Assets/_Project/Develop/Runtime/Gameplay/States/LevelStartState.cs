using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class LevelStartState : State, IUpdatableState
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly LevelConfig _level;

        public LevelStartState(EntitiesFactory entitiesFactory, LevelConfig level)
        {
            _entitiesFactory = entitiesFactory;
            _level = level;
        }

        public Entity Tower { get; private set; }

        public override void Enter()
        {
            Tower = _entitiesFactory.CreateTower(Vector3.zero, _level.TowerHealth);
            base.Enter();
        }

        public void Update(float deltaTime) { }
    }
}
