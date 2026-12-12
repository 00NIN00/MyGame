using System.Collections.Generic;
using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage
{
    public class PlayerAttackService
    {
        private readonly LevelConfig _level;
        private readonly ExplosionService _explosion;

        public PlayerAttackService(LevelConfig level, ExplosionService explosion)
        {
            _level = level;
            _explosion = explosion;
        }

        public void Shoot(Vector3 position, IReadOnlyList<Entity> enemies)
        {
            _explosion.Detonate(position, _level.ShotRadius, _level.ShotDamage, enemies);
        }
    }
}
