using System.Collections.Generic;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using UnityEngine;

namespace _Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(fileName = "ConfigLevel ", menuName = "Configs/Gameplay/Levels/NewConfigLevel", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private int _towerHealth = 100;
        [SerializeField, Min(1)] private int _winGold = 100;
        [SerializeField, Min(0.1f)] private float _shotRadius = 1.5f;
        [SerializeField, Min(1)] private float _shotDamage = 25f;
        [SerializeField, Min(1)] private int _mineCost = 25;
        [SerializeField, Min(0.1f)] private float _mineTriggerRadius = 1f;
        [SerializeField, Min(0.1f)] private float _mineExplosionRadius = 2f;
        [SerializeField, Min(1)] private float _mineDamage = 25f;
        [SerializeField] private List<StageConfig> _stageConfigs;
        
        public int TowerHealth => _towerHealth;
        public int WinGold => _winGold;
        public float ShotRadius => _shotRadius;
        public float ShotDamage => _shotDamage;
        public int MineCost => _mineCost;
        public float MineTriggerRadius => _mineTriggerRadius;
        public float MineExplosionRadius => _mineExplosionRadius;
        public float MineDamage => _mineDamage;
        public IReadOnlyList<StageConfig> StageConfigs => _stageConfigs;
    }
}
