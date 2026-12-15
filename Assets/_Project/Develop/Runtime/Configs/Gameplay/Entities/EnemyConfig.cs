using UnityEngine;

namespace _Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "Configs/Gameplay/Entities/NewEnemyConfig")]
    public class EnemyConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private float _maxHealth = 25f;
        [SerializeField, Min(0)] private float _moveSpeed = 2f;
        [SerializeField, Min(0)] private float _explosionDistance = 1.5f;
        [SerializeField, Min(0)] private float _explosionDamage = 25f;

        public float MaxHealth => _maxHealth;
        public float MoveSpeed => _moveSpeed;
        public float ExplosionDistance => _explosionDistance;
        public float ExplosionDamage => _explosionDamage;
    }
}
