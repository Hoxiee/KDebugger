using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KTabButton : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _button;

        public KTab AttachedTab { get; private set; }

        private KTabController _tabController;
        
        public void Setup(KTabController tabController, string title, Sprite icon, KTab tab)
        {
            _tabController = tabController;
        
            _titleText.SetText(title);
            _iconImage.sprite = icon;
            _button.onClick.AddListener(() => _tabController.ShowTab(tab));

            AttachedTab = tab;
        }

        public void SetInteractable(bool interactable) => _button.interactable = interactable;
    }
}
