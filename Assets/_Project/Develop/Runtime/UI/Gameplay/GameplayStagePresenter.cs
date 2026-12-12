using System;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayStagePresenter : IPresenter
    {
        private readonly GameplayStageView _view;
        private readonly StageProviderService _stages;
        private readonly GameplayStatesContext _context;
        private readonly IReadOnlyReactiveValue<int> _gold;
        private readonly int _mineCost;
        private IDisposable _goldChanged;
        private IDisposable _stageChanged;
        private IDisposable _stateChanged;

        public GameplayStagePresenter(GameplayStageView view, StageProviderService stages, GameplayStatesContext context,
            IReadOnlyReactiveValue<int> gold, int mineCost)
        {
            _view = view;
            _stages = stages;
            _context = context;
            _gold = gold;
            _mineCost = mineCost;
        }

        public void Initialize()
        {
            _view.ContinueButtonClicked += OnContinueClicked;
            _stageChanged = _stages.Changed.Subscribe(UpdateView);
            _goldChanged = _gold.Subscribe((_, _) => UpdateView());
            _stateChanged = _context.StateChanged.Subscribe(_ => UpdateView());
            UpdateView();
        }

        private void UpdateView()
        {
            bool inProcess = _context.ActiveState is StageProcessState;
            _view.SetContinueVisible(inProcess && _stages.CurrentStage is RestStage && !_stages.IsCompleted);
            _view.SetText(_context.ActiveState switch
            {
                LevelEndState end => end.Won ? "Победа" : "Поражение",
                StageProcessState when _stages.CurrentStage is WaveStage => $"Волна {_stages.WaveNumber}",
                StageProcessState when _stages.CanPlaceMine() =>
                    $"Отдых   Золото: {_gold.Value}   Мина: {_mineCost} (ЛКМ)",
                StageProcessState when _stages.CurrentStage is RestStage => "Отдых",
                _ => ""
            });
        }

        private void OnContinueClicked()
        {
            if (_context.ActiveState is StageProcessState && _stages.CurrentStage is RestStage rest)
                rest.Continue();
        }

        public void Dispose()
        {
            _view.ContinueButtonClicked -= OnContinueClicked;
            _stageChanged?.Dispose();
            _goldChanged?.Dispose();
            _stateChanged?.Dispose();
        }
    }
}
