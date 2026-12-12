using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.LevelSelection;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.OutcomesCounter;
using _Project.Develop.Runtime.UI.Wallet;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuScreenPresenter : IPresenter
    {
        private readonly MainMenuScreenView _screen;

        private readonly ProjectPresentsFactory _projectPresentsFactory;

        private readonly MainMenuPopupService _menuPopupService;
        
        private readonly List<IPresenter> _childPresenters = new();
        
        private readonly RandomLevelStartService _randomLevelStartService;
        
        public MainMenuScreenPresenter(
            MainMenuScreenView screen,
            ProjectPresentsFactory projectPresentsFactory,
            MainMenuPopupService menuPopupService,
            RandomLevelStartService randomLevelStartService)
        {
            _screen = screen;
            _projectPresentsFactory = projectPresentsFactory;
            _menuPopupService = menuPopupService;
            _randomLevelStartService = randomLevelStartService;
        }

        public void Initialize()
        {
            _screen.StartGameButtonClicked += OnStartGameButtonClicked;
            _screen.ResetButtonClicked += OnResetButtonClicked;
            
            CreateWallet();
            CreateOutcomesCounter();
            
            foreach (IPresenter childPresenter in _childPresenters)
                childPresenter.Initialize();
        }
        
        public void Dispose()
        {
            _screen.StartGameButtonClicked -= OnStartGameButtonClicked;
            _screen.ResetButtonClicked -= OnResetButtonClicked;
            
            foreach (IPresenter childPresenter in _childPresenters)
                childPresenter.Dispose();
            
            _childPresenters.Clear();
        }

        private void CreateWallet()
        {
            WalletPresenter walletPresenter = _projectPresentsFactory.CreateWalletPresenter(_screen.WalletView);
            
            _childPresenters.Add(walletPresenter);
        }
        
        private void CreateOutcomesCounter()
        {
            OutcomesCounterPresenter outcomesCounterPresenter =
                _projectPresentsFactory.CreateOutcomesCounterPresenter(_screen.OutcomesCounter);
            
            _childPresenters.Add(outcomesCounterPresenter);
        }
        
        private void OnStartGameButtonClicked()
        {
            _randomLevelStartService.SelectRandomLevel();
        }
        
        private void OnResetButtonClicked()
        {
            _menuPopupService.OpenResetPopup();
        }
    }
}
