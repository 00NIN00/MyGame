using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.Gameplay.Features.InputFeature;
using _Project.Develop.Runtime.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Utilities.SceneManagement;
using System;
using System.Collections;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayBootstrap : SceneBootstrap
    {
        private DIContainer _container;
        private EntitiesLiveContext _entitiesLiveContext;
        private GameplayStatesContext _gameplayStatesContext;
        private PlayerControlService _playerControl;

        public override void ProcessRegistration(DIContainer container, IInputSceneArgs sceneArgs = null)
        {
            if (sceneArgs is not GameplayInputArgs inputArgs)
                throw new ArgumentException($"Expected {nameof(GameplayInputArgs)}", nameof(sceneArgs));

            _container = container;
            GameplayContextRegistration.Process(container, inputArgs);
        }

        public override IEnumerator Initialize()
        {
            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _gameplayStatesContext = _container.Resolve<GameplayStatesContext>();
            _playerControl = _container.Resolve<PlayerControlService>();
            yield break;
        }

        public override void Run()
        {
            _gameplayStatesContext.Run();
        }

        private void Update()
        {
            if (_gameplayStatesContext?.ActiveState is not LevelEndState)
            {
                _entitiesLiveContext?.Update(Time.deltaTime);
                _gameplayStatesContext?.Update(Time.deltaTime);
            }
        }

        // Let EventSystem process the current pointer position before checking for field clicks.
        private void LateUpdate() => _playerControl?.Update();
    }
}
