using System.Collections.Generic;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;

namespace _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage
{
    public class MineTriggerSystem : IInitializableSystem, IUpdatableSystem
    {
        private readonly EntitiesLiveContext _entities;
        private Entity _mine;

        public MineTriggerSystem(EntitiesLiveContext entities)
        {
            _entities = entities;
        }

        public void OnInit(Entity entity)
        {
            _mine = entity;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_mine.IsTriggered.Value)
                return;

            _mine.AreaDamageTargets.Clear();
            bool triggered = false;
            foreach (Entity entity in _entities.Entities)
            {
                if (!entity.HasComponent<EnemyTag>())
                    continue;

                _mine.AreaDamageTargets.Add(entity);
                if (ExplosionService.IsInRange(entity, _mine.Transform.position, _mine.MineTriggerRadius.Value))
                    triggered = true;
            }

            if (!triggered)
                return;

            _mine.IsTriggered.Value = true;
        }
    }
}
