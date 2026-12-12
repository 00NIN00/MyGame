using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.MovementFeature
{
    public class MoveSpeed : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}
