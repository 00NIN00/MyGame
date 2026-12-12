using System;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class StagesFactory
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly LevelStartState _start;

        public StagesFactory(EntitiesFactory entitiesFactory, LevelStartState start)
        {
            _entitiesFactory = entitiesFactory;
            _start = start;
        }

        public IStage Create(StageConfig config)
        {
            return config switch
            {
                WaveConfig wave => new WaveStage(wave, _entitiesFactory, _start.Tower),
                RestConfig => new RestStage(),
                _ => throw new ArgumentException("Stage is empty or has an unsupported type.", nameof(config))
            };
        }
    }
}
