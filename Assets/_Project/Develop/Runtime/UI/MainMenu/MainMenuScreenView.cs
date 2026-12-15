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
        [SerializeField] private Button _startGameButton;
        [SerializeField] private Button _resetButton;

        private void OnEnable()
        {
            _startGameButton.onClick.AddListener(OnStartGameButtonClicked);
            _resetButton.onClick.AddListener(OnResetButtonClicked);
        }

        private void OnDisable()
        {
            _startGameButton.onClick.RemoveListener(OnStartGameButtonClicked);
            _resetButton.onClick.RemoveListener(OnResetButtonClicked);
        }

        private void OnStartGameButtonClicked() => StartGameButtonClicked?.Invoke();
        private void OnResetButtonClicked() =>  ResetButtonClicked?.Invoke();
    }
}
