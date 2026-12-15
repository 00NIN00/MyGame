using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage;
using _Project.Develop.Runtime.Gameplay.Features.InputFeature;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.AssetsManagement;
using _Project.Develop.Runtime.Utilities.ConfigsManagement;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI;
using _Project.Develop.Runtime.UI.Gameplay;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Infrastructure
{
    public static class GameplayContextRegistration
    {
        private static GameplayInputArgs _inputArgs;

        public static void Process(DIContainer container, GameplayInputArgs inputArgs)
        {
            _inputArgs = inputArgs;
            container.RegisterAsSingle(CreateEntitiesLiveContext);
            container.RegisterAsSingle(CreateCollidersRegistryService);
            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();
            container.RegisterAsSingle(CreateEntitiesFactory);
            container.RegisterAsSingle(CreateLevelConfig);
            container.RegisterAsSingle(CreateInputService);
            container.RegisterAsSingle(CreateExplosionService);
            container.RegisterAsSingle(CreatePlayerAttackService);
            container.RegisterAsSingle(CreateMineService);
            container.RegisterAsSingle(CreatePlayerControlService);
            container.RegisterAsSingle(CreateLevelStartState);
            container.RegisterAsSingle(CreateStagesFactory);
            container.RegisterAsSingle(CreateStageProviderService);
            container.RegisterAsSingle(CreateGameplayStatesFactory);
            container.RegisterAsSingle(CreateGameplayStatesContext);
            container.RegisterAsSingle(CreateGameplayUIRoot).NonLazy();
            container.RegisterAsSingle(CreateGameplayPresentersFactory);
            container.RegisterAsSingle(CreateGameplayPopupService);
            container.RegisterAsSingle(CreateGameplayScreenPresenter).NonLazy();
        }

        private static GameplayUIRoot CreateGameplayUIRoot(DIContainer container)
        {
            GameplayUIRoot prefab = container.Resolve<ResourcesAssetsLouder>()
                .Load<GameplayUIRoot>("UI/Gameplay/GameplayUIRoot");
            return Object.Instantiate(prefab);
        }

        private static GameplayPresentersFactory CreateGameplayPresentersFactory(DIContainer container)
        {
            return new GameplayPresentersFactory(container);
        }

        private static GameplayPopupService CreateGameplayPopupService(DIContainer container)
        {
            return new GameplayPopupService(
                container.Resolve<ViewsFactory>(),
                container.Resolve<ProjectPresentsFactory>(),
                container.Resolve<GameplayUIRoot>(),
                container.Resolve<GameplayPresentersFactory>());
        }

        private static GameplayScreenPresenter CreateGameplayScreenPresenter(DIContainer container)
        {
            GameplayScreenView view = container.Resolve<ViewsFactory>().Create<GameplayScreenView>(
                ViewIDs.GameplayScreen, container.Resolve<GameplayUIRoot>().HUDLayer);
            return container.Resolve<GameplayPresentersFactory>().CreateGameplayScreenPresenter(view);
        }

        private static EntitiesLiveContext CreateEntitiesLiveContext(DIContainer container) => new EntitiesLiveContext();

        private static CollidersRegistryService CreateCollidersRegistryService(DIContainer container) => new CollidersRegistryService();

        private static MonoEntitiesFactory CreateMonoEntitiesFactory(DIContainer container)
        {
            return new MonoEntitiesFactory(
                container.Resolve<ResourcesAssetsLouder>(),
                container.Resolve<EntitiesLiveContext>(),
                container.Resolve<CollidersRegistryService>());
        }

        private static EntitiesFactory CreateEntitiesFactory(DIContainer container)
        {
            return new EntitiesFactory(
                container.Resolve<EntitiesLiveContext>(),
                container.Resolve<MonoEntitiesFactory>(),
                container.Resolve<ExplosionService>());
        }

        private static LevelConfig CreateLevelConfig(DIContainer container)
        {
            int levelNumber = _inputArgs.LevelNumber;
            return container.Resolve<ConfigsProviderService>().GetConfig<ConfigLevelsList>().GetBy(levelNumber);
        }

        private static IInputService CreateInputService(DIContainer container) => new DesktopInput(Camera.main);

        private static ExplosionService CreateExplosionService(DIContainer container) => new ExplosionService();

        private static PlayerAttackService CreatePlayerAttackService(DIContainer container)
        {
            return new PlayerAttackService(
                container.Resolve<LevelConfig>(),
                container.Resolve<ExplosionService>());
        }

        private static MinePlacementService CreateMineService(DIContainer container)
        {
            return new MinePlacementService(
                container.Resolve<LevelConfig>(),
                container.Resolve<WalletService>(),
                container.Resolve<EntitiesFactory>());
        }

        private static PlayerControlService CreatePlayerControlService(DIContainer container)
        {
            return new PlayerControlService(
                container.Resolve<IInputService>(),
                container.Resolve<PlayerAttackService>(),
                container.Resolve<MinePlacementService>(),
                container.Resolve<StageProviderService>(),
                container.Resolve<GameplayStatesContext>());
        }

        private static LevelStartState CreateLevelStartState(DIContainer container)
        {
            return new LevelStartState(container.Resolve<EntitiesFactory>(), container.Resolve<LevelConfig>());
        }

        private static StagesFactory CreateStagesFactory(DIContainer container)
        {
            return new StagesFactory(
                container.Resolve<EntitiesFactory>(),
                container.Resolve<LevelStartState>());
        }

        private static StageProviderService CreateStageProviderService(DIContainer container)
        {
            return new StageProviderService(container.Resolve<LevelConfig>(), container.Resolve<StagesFactory>());
        }

        private static GameplayStatesFactory CreateGameplayStatesFactory(DIContainer container)
        {
            return new GameplayStatesFactory(container);
        }

        private static GameplayStatesContext CreateGameplayStatesContext(DIContainer container)
        {
            GameplayStateMachine stateMachine = container.Resolve<GameplayStatesFactory>().CreateGameplayStateMachine();
            return new GameplayStatesContext(stateMachine);
        }
    }
}
