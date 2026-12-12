using System;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public interface IStage : IDisposable
    {
        IReadonlyEvent Completed { get; }
        void Start();
        void Update(float deltaTime);
        void Cleanup();
    }
}
