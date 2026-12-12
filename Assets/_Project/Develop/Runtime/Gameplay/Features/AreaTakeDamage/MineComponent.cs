using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using System.Collections.Generic;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage
{
    public class MineTriggerRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AreaDamageRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AreaDamageAmount : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class IsTriggered : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class AreaDamageTargets : IEntityComponent
    {
        public List<Entity> Value;
    }

    public class EnemyTag : IEntityComponent
    {
    }
}
