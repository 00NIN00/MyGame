using _Project.Develop.Runtime.Configs.Gameplay.Entities;
using UnityEngine;

namespace _Project.Develop.Runtime.Configs.Gameplay.Stages
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Stages/Wave")]
    public class WaveConfig : StageConfig
    {
        [SerializeField] private EnemyConfig _enemyConfig;
        [SerializeField, Min(1)] private int _enemyCount = 2;
        [SerializeField, Min(0.1f)] private float _spawnRadius = 5f;
        [SerializeField, Min(0f)] private float _spawnInterval = 1f;

        public EnemyConfig EnemyConfig => _enemyConfig;
        public int EnemyCount => _enemyCount;
        public float SpawnRadius => _spawnRadius;
        public float SpawnInterval => _spawnInterval;
    }
}
