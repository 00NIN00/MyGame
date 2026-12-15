using System;
using TMPro;
using _Project.Develop.Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayStageView : MonoBehaviour, IView
    {
        public event Action ContinueButtonClicked;

        [SerializeField] private Button _continueButton;
        [SerializeField] private TMP_Text _stageText;

        public void SetContinueVisible(bool visible) => _continueButton.gameObject.SetActive(visible);

        public void SetText(string text) => _stageText.text = text;

        private void OnEnable() => _continueButton.onClick.AddListener(OnContinueClicked);
        private void OnDisable() => _continueButton.onClick.RemoveListener(OnContinueClicked);
        private void OnContinueClicked() => ContinueButtonClicked?.Invoke();
    }
}
