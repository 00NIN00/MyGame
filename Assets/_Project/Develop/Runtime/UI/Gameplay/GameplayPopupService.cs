using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.Gameplay.States;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayPopupService : PopupService
    {
        private readonly GameplayUIRoot _uiRoot;
        private readonly GameplayPresentersFactory _gameplayPresentersFactory;
        
        public GameplayPopupService(
            ViewsFactory viewsFactory,
            ProjectPresentsFactory presentsFactory,
            GameplayUIRoot uiRoot,
            GameplayPresentersFactory gameplayPresentersFactory
            ) : base(viewsFactory, presentsFactory)
        {
            _uiRoot = uiRoot;
            _gameplayPresentersFactory = gameplayPresentersFactory;
        }

        protected override Transform PopupLayer => _uiRoot.PopupsLayer;

        public GameResultPopupPresenter OpenGameResultPopup(LevelEndState result)
        {
            GameResultPopupView view = ViewsFactory.Create<GameResultPopupView>(ViewIDs.GameResultPopup, PopupLayer);
            GameResultPopupPresenter popup = _gameplayPresentersFactory.CreateGameResultPopupPresenter(view, result);
            OnPopupCreated(popup, view, result.ReturnToMenu);
            return popup;
        }
    }
}
