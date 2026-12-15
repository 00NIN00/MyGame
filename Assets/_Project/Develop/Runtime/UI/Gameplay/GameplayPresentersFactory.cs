using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.UI.CommonViews;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly DIContainer _container;

        public GameplayPresentersFactory(DIContainer container) => _container = container;

        public GameplayScreenPresenter CreateGameplayScreenPresenter(GameplayScreenView view)
        {
            return new GameplayScreenPresenter(view, this,
                _container.Resolve<GameplayStatesContext>(), _container.Resolve<GameplayPopupService>());
        }

        public GameResultPopupPresenter CreateGameResultPopupPresenter(GameResultPopupView view, LevelEndState result)
        {
            return new GameResultPopupPresenter(_container.Resolve<ICoroutinesPerformer>(), view, result);
        }

        public TowerHealthPresenter CreateTowerHealthPresenter(TextView view)
        {
            return new TowerHealthPresenter(view, _container.Resolve<LevelStartState>());
        }

        public GameplayStagePresenter CreateGameplayStagePresenter(GameplayStageView view)
        {
            return new GameplayStagePresenter(view,
                _container.Resolve<StageProviderService>(),
                _container.Resolve<GameplayStatesContext>(),
                _container.Resolve<WalletService>().GetCurrency(CurrencyType.Gold),
                _container.Resolve<LevelConfig>().MineCost);
        }
    }
}
