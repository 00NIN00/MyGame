using System;
using _Project.Develop.Runtime.UI.CommonViews;
using _Project.Develop.Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuScreenView : MonoBehaviour, IView
    {
        public event Action StartGameButtonClicked;
        public event Action ResetButtonClicked;
        
        [field:SerializeField] public IconTextListView WalletView { get; private set; }
        [field:SerializeField] public TextAndTextListView OutcomesCounter { get; private set; }
        [SerializeField] private Button _openLevelsMenuButton;
        [SerializeField] private Button _resetButton;

        private void OnEnable()
        {
            _openLevelsMenuButton.onClick.AddListener(OnStartGameMenuButtonClicked);
            _resetButton.onClick.AddListener(OnResetButtonClicked);
        }

        private void OnDisable()
        {
            _openLevelsMenuButton.onClick.RemoveListener(OnStartGameMenuButtonClicked);
            _resetButton.onClick.RemoveListener(OnResetButtonClicked);
        }

        private void OnStartGameMenuButtonClicked() => StartGameButtonClicked?.Invoke();
        private void OnResetButtonClicked() =>  ResetButtonClicked?.Invoke();
    }
}