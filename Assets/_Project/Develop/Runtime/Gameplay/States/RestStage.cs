using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class RestStage : IStage
    {
        private readonly ReactiveEvent _completed = new();
        private bool _running;

        public IReadonlyEvent Completed => _completed;

        public void Start() => _running = true;

        public void Continue()
        {
            if (!_running)
                return;

            _running = false;
            _completed.Invoke();
        }

        public void Update(float deltaTime) { }

        public void Cleanup() => _running = false;
        public void Dispose() => Cleanup();
    }
}
