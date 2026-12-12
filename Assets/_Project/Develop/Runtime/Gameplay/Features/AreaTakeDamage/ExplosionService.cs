using System.Collections.Generic;
using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage
{
    public class ExplosionService
    {
        public event Action<Vector3, float> Detonated;

        public static bool IsInRange(Entity enemy, Vector3 center, float radius)
        {
            if (enemy.CurrentHealth.Value <= 0f)
                return false;

            Vector3 offset = enemy.Transform.position - center;
            return offset.x * offset.x + offset.z * offset.z <= radius * radius;
        }

        public void Detonate(Vector3 center, float radius, float damage, IReadOnlyList<Entity> enemies)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Entity enemy = enemies[i];
                if (IsInRange(enemy, center, radius))
                    enemy.TakeDamageRequest.Invoke(damage);
            }

            Detonated?.Invoke(center, radius);
        }
    }
}
