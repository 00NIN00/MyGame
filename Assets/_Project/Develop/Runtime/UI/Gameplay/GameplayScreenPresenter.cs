using System.Collections.Generic;
using _Project.Develop.Runtime.UI.Core;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _screen;
        private readonly GameplayPresentersFactory _factory;
        private readonly List<IPresenter> _childPresenters = new();

        public GameplayScreenPresenter(GameplayScreenView screen, GameplayPresentersFactory factory)
        {
            _screen = screen;
            _factory = factory;
        }

        public void Initialize()
        {
            _childPresenters.Add(_factory.CreateTowerHealthPresenter(_screen.HealthView));
            _childPresenters.Add(_factory.CreateGameplayStagePresenter(_screen.StageView));

            foreach (IPresenter presenter in _childPresenters)
                presenter.Initialize();
        }

        public void Dispose()
        {
            foreach (IPresenter presenter in _childPresenters)
                presenter.Dispose();
            _childPresenters.Clear();
        }
    }
}
