using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameResultPopupPresenter : PopupPresenterBase
    {
        private readonly GameResultPopupView _view;
        private readonly LevelEndState _result;

        public GameResultPopupPresenter(ICoroutinesPerformer coroutines, GameResultPopupView view, LevelEndState result)
            : base(coroutines)
        {
            _view = view;
            _result = result;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();
            _view.SetTitle(_result is WinState win
                ? $"Победа!\n+{win.GoldReward} золота"
                : "Поражение");
        }
    }
}
