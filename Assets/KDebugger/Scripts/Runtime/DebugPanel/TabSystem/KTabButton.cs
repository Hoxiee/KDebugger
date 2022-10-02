using KDebugger.DebugPanel.TabSystem.Tab;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KTabButton : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _button;

        public KTab AttachedTab { get; private set; }

        public void Setup(KTab tab, string title, Sprite icon)
        {
            _titleText.SetText(title);
            _iconImage.sprite = icon;
            _button.onClick.AddListener(() => KDebug.DebugPanel.TabController.ShowTab(tab));

            AttachedTab = tab;
        }

        public void SetInteractable(bool interactable) => _button.interactable = interactable;
    }
}
