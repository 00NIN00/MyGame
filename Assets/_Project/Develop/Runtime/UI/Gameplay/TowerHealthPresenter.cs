using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.States;
using _Project.Develop.Runtime.UI.CommonViews;
using _Project.Develop.Runtime.UI.Core;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class TowerHealthPresenter : IPresenter
    {
        private readonly TextView _view;
        private readonly LevelStartState _start;
        private IDisposable _towerCreated;
        private IDisposable _healthChanged;
        private IDisposable _maxHealthChanged;

        public TowerHealthPresenter(TextView view, LevelStartState start)
        {
            _view = view;
            _start = start;
        }

        public void Initialize()
        {
            _towerCreated = _start.Entered.Subscribe(OnTowerCreated);
            OnTowerCreated();
        }

        private void OnTowerCreated()
        {
            _healthChanged?.Dispose();
            _maxHealthChanged?.Dispose();
            Entity tower = _start.Tower;
            if (tower == null)
            {
                _view.SetText("");
                return;
            }

            SetHealth();
            _healthChanged = tower.CurrentHealth.Subscribe((_, _) => SetHealth());
            _maxHealthChanged = tower.MaxHealth.Subscribe((_, _) => SetHealth());
        }

        private void SetHealth()
        {
            Entity tower = _start.Tower;
            _view.SetText($"Башня: {tower.CurrentHealth.Value:0.##} / {tower.MaxHealth.Value:0.##} HP");
        }

        public void Dispose()
        {
            _towerCreated?.Dispose();
            _healthChanged?.Dispose();
            _maxHealthChanged?.Dispose();
        }
    }
}
