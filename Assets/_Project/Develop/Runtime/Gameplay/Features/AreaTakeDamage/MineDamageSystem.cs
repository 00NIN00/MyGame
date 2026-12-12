using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;

namespace _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage
{
    public class MineDamageSystem : IInitializableSystem, IUpdatableSystem
    {
        private readonly ExplosionService _explosion;
        private Entity _mine;
        private bool _applied;

        public MineDamageSystem(ExplosionService explosion) => _explosion = explosion;

        public void OnInit(Entity entity) => _mine = entity;

        public void OnUpdate(float deltaTime)
        {
            if (!_mine.IsTriggered.Value || _applied)
                return;

            _applied = true;
            _explosion.Detonate(_mine.Transform.position, _mine.AreaDamageRadius.Value,
                _mine.AreaDamageAmount.Value, _mine.AreaDamageTargets);
        }
    }
}
