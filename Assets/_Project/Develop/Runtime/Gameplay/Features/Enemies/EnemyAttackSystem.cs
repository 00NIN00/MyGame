using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Enemies
{
    public class EnemyAttackSystem : IInitializableSystem, IUpdatableSystem
    {
        private Entity _enemy;

        public void OnInit(Entity entity)
        {
            _enemy = entity;
        }

        public void OnUpdate(float deltaTime)
        {
            Entity target = _enemy.CurrentTarget.Value;
            if (_enemy.CurrentHealth.Value <= 0f || _enemy.IsDead.Value ||
                target == null || target.CurrentHealth.Value <= 0f)
                return;

            if (Vector3.Distance(_enemy.Transform.position, target.Transform.position) > _enemy.ExplosionDistance.Value + 0.0001f)
                return;

            target.TakeDamageRequest.Invoke(_enemy.ExplosionDamage.Value);
            _enemy.TakeDamageRequest.Invoke(_enemy.CurrentHealth.Value);
        }
    }
}
