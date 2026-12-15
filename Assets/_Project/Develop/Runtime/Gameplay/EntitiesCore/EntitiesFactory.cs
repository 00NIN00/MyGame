using _Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using _Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage;
using _Project.Develop.Runtime.Gameplay.Features.Enemies;
using _Project.Develop.Runtime.Gameplay.Features.LifeCycle;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;
using System.Collections.Generic;
using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Configs.Gameplay.Entities;
using System;

namespace _Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesFactory
    {
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly MonoEntitiesFactory _monoEntitiesFactory;
        private readonly ExplosionService _explosion;

        public EntitiesFactory(EntitiesLiveContext entitiesLiveContext, MonoEntitiesFactory monoEntitiesFactory, ExplosionService explosion)
        {
            _entitiesLiveContext = entitiesLiveContext;
            _monoEntitiesFactory = monoEntitiesFactory;
            _explosion = explosion;
        }

        public Entity CreateTower(Vector3 position, float health)
        {
            Entity tower = CreateDamageableEntity(health);
            _monoEntitiesFactory.Create(tower, position, "Entities/Tower");
            _entitiesLiveContext.Add(tower);
            return tower;
        }

        public Entity CreateMine(Vector3 position, LevelConfig config)
        {
            Entity mine = new Entity();
            mine.AddMineTriggerRadius(new ReactiveVariable<float>(config.MineTriggerRadius))
                .AddAreaDamageRadius(new ReactiveVariable<float>(config.MineExplosionRadius))
                .AddAreaDamageAmount(new ReactiveVariable<float>(config.MineDamage))
                .AddIsTriggered(new ReactiveVariable<bool>())
                .AddAreaDamageTargets(new List<Entity>())
                .AddMustSelfRelease(new CompositeCondition().Add(new FuncCondition(() => mine.IsTriggered.Value)))
                .AddSystem(new MineTriggerSystem(_entitiesLiveContext))
                .AddSystem(new MineDamageSystem(_explosion))
                .AddSystem(new SelfReleaseSystem(_entitiesLiveContext));
            _monoEntitiesFactory.Create(mine, position, "Entities/Mine");
            _entitiesLiveContext.Add(mine);
            return mine;
        }

        public Entity CreateEnemy(Vector3 position, Entity tower, EnemyConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            Entity enemy = CreateDamageableEntity(config.MaxHealth);
            enemy
                .AddEnemyTag()
                .AddCurrentTarget(new ReactiveVariable<Entity>(tower))
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddExplosionDistance(new ReactiveVariable<float>(config.ExplosionDistance))
                .AddExplosionDamage(new ReactiveVariable<float>(config.ExplosionDamage))
                .AddMustSelfRelease(new CompositeCondition().Add(new FuncCondition(() => enemy.IsDead.Value)))
                .AddSystem(new EnemyMovementSystem())
                .AddSystem(new EnemyAttackSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLiveContext));

            _monoEntitiesFactory.Create(enemy, position, "Entities/Enemy");
            _entitiesLiveContext.Add(enemy);
            return enemy;
        }

        private static Entity CreateDamageableEntity(float health)
        {
            Entity entity = new Entity()
                .AddMaxHealth(new ReactiveVariable<float>(health))
                .AddCurrentHealth(new ReactiveVariable<float>(health))
                .AddIsDead()
                .AddTakeDamageRequest()
                .AddTakeDamageEvent();

            return entity
                .AddCanApplyDamage(new CompositeCondition().Add(new FuncCondition(() => entity.CurrentHealth.Value > 0f)))
                .AddMustDie(new CompositeCondition().Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0f)))
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem());
        }
    }
}
