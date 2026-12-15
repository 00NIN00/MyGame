using _Project.Develop.Runtime.UI.Core;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public class GameResultPopupView : PopupViewBase
    {
        [SerializeField] private TMP_Text _title;

        public void SetTitle(string title) => _title.text = title;
    }
}
