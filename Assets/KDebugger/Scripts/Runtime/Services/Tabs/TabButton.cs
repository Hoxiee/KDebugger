using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Tabs
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class TabButton : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _button;
        
        public DebugTab AttachedTab { get; private set; }

        public void Setup(TabController tabController, DebugTab tab)
        {
            _titleText.SetText(tab.Title);
            _iconImage.sprite = tab.ButtonIcon;
            _button.onClick.AddListener(() =>
            {
                tabController.ShowTab(tab);
            });
            
            AttachedTab = tab;
        }
        
        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
        }
    }
}