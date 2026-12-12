using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Configs.Gameplay.Stages
{
    public class StageProviderService : IDisposable
    {
        private readonly IReadOnlyList<StageConfig> _stages;
        private readonly StagesFactory _factory;
        private int _nextIndex;
        private IDisposable _completionSubscription;
        private readonly ReactiveEvent _changed = new();

        public IReadonlyEvent Changed => _changed;

        public StageProviderService(LevelConfig level, StagesFactory factory)
        {
            _stages = level.StageConfigs ?? throw new InvalidOperationException("The level has no stage list.");
            _factory = factory;
        }

        public IStage CurrentStage { get; private set; }
        public bool IsCompleted { get; private set; }
        public int WaveNumber { get; private set; }
        public bool HasNextStage() => _nextIndex < _stages.Count;

        public bool CanPlaceMine()
        {
            if (CurrentStage is not RestStage || IsCompleted)
                return false;

            for (int i = _nextIndex; i < _stages.Count; i++)
                if (_stages[i] is WaveConfig)
                    return true;

            return false;
        }

        public void SwitchToNext()
        {
            if (!HasNextStage())
                throw new InvalidOperationException("There are no more stages.");

            IStage next = _factory.Create(_stages[_nextIndex]);
            CleanupCurrent();
            CurrentStage = next;
            _nextIndex++;
            
            if (next is WaveStage)
                WaveNumber++;
            
            IsCompleted = false;
        }

        public void StartCurrent()
        {
            _completionSubscription = CurrentStage.Completed.Subscribe(OnCompleted);
            CurrentStage.Start();
            _changed.Invoke();
        }

        private void OnCompleted()
        {
            IsCompleted = true;
            _changed.Invoke();
        }

        public void UpdateCurrent(float deltaTime) => CurrentStage.Update(deltaTime);

        public void CleanupCurrent()
        {
            bool hadStage = CurrentStage != null;
            _completionSubscription?.Dispose();
            _completionSubscription = null;
            CurrentStage?.Cleanup();
            CurrentStage?.Dispose();
            CurrentStage = null;
            if (hadStage)
                _changed.Invoke();
        }

        public void Dispose() => CleanupCurrent();
    }
}
