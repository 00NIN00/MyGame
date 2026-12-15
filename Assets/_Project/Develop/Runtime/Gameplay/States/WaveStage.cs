using System.Collections.Generic;
using UnityEngine;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class WaveStage : IStage
    {
        private readonly WaveConfig _wave;
        private readonly EntitiesFactory _factory;
        private readonly Entity _tower;
        private readonly List<Entity> _enemies = new();
        private readonly ReactiveEvent _completed = new();
        private int _spawned;
        private float _timeToSpawn;
        private float _startAngle;
        private bool _running;

        public WaveStage(WaveConfig wave, EntitiesFactory factory, Entity tower)
        {
            _wave = wave;
            _factory = factory;
            _tower = tower;
        }

        public IReadonlyEvent Completed => _completed;
        public IReadOnlyList<Entity> Enemies => _enemies;

        public void Start()
        {
            _startAngle = Random.Range(0f, 2f * Mathf.PI);
            _running = true;
        }

        public void Update(float deltaTime)
        {
            if (!_running)
                return;

            _enemies.RemoveAll(enemy => enemy.IsDead.Value);
            _timeToSpawn -= deltaTime;
            while (_spawned < _wave.EnemyCount && _timeToSpawn <= 0f)
            {
                float angle = _startAngle + 2f * Mathf.PI * _spawned / _wave.EnemyCount;
                Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 position = _tower.Transform.position + direction * _wave.SpawnRadius;
                _enemies.Add(_factory.CreateEnemy(position, _tower, _wave.EnemyConfig));
                _spawned++;
                _timeToSpawn += _wave.SpawnInterval;
            }

            if (_spawned == _wave.EnemyCount && _enemies.Count == 0)
            {
                _running = false;
                _completed.Invoke();
                return;
            }

        }

        public void Cleanup() => _running = false;
        public void Dispose() => Cleanup();
    }
}
