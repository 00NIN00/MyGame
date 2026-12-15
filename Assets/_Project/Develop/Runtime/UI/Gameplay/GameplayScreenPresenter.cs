using System.Collections.Generic;
using System;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using _Project.Develop.Runtime.UI.Core;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _screen;
        private readonly GameplayPresentersFactory _factory;
        private readonly List<IPresenter> _childPresenters = new();
        private readonly GameplayStatesContext _context;
        private readonly GameplayPopupService _popups;
        private IDisposable _stateChanged;
        private LevelEndState _shownResult;

        public GameplayScreenPresenter(GameplayScreenView screen, GameplayPresentersFactory factory,
            GameplayStatesContext context, GameplayPopupService popups)
        {
            _screen = screen;
            _factory = factory;
            _context = context;
            _popups = popups;
        }

        public void Initialize()
        {
            _childPresenters.Add(_factory.CreateTowerHealthPresenter(_screen.HealthView));
            _childPresenters.Add(_factory.CreateGameplayStagePresenter(_screen.StageView));

            foreach (IPresenter presenter in _childPresenters)
                presenter.Initialize();

            _stateChanged = _context.StateChanged.Subscribe(OnStateChanged);
            OnStateChanged(_context.ActiveState);
        }

        private void OnStateChanged(IUpdatableState state)
        {
            if (state is LevelEndState result && result != _shownResult)
            {
                _shownResult = result;
                _popups.OpenGameResultPopup(result);
            }
        }

        public void Dispose()
        {
            _stateChanged?.Dispose();
            foreach (IPresenter presenter in _childPresenters)
                presenter.Dispose();
            _childPresenters.Clear();
        }
    }
}
