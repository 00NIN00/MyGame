using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Enemies
{
    public class EnemyMovementSystem : IInitializableSystem, IUpdatableSystem
    {
        private Entity _enemy;

        public void OnInit(Entity entity) => _enemy = entity;

        public void OnUpdate(float deltaTime)
        {
            Entity target = _enemy.CurrentTarget.Value;
            if (_enemy.CurrentHealth.Value <= 0f || _enemy.IsDead.Value ||
                target == null || target.CurrentHealth.Value <= 0f)
                return;

            Vector3 position = _enemy.Transform.position;
            Vector3 targetPosition = target.Transform.position;
            float distance = Mathf.Max(0f, Vector3.Distance(position, targetPosition) - _enemy.ExplosionDistance.Value);
            _enemy.Transform.position = Vector3.MoveTowards(position, targetPosition,
                Mathf.Min(_enemy.MoveSpeed.Value * deltaTime, distance));
        }
    }
}
