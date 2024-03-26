using KDebugger.Core;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Tabs
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class TabButton : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Image _iconImage;
        
        [NotNull]
        [SerializeField] private Button _button;
        [SerializeField] private RectTransform _customContent;
        
        public DebugTab AttachedTab { get; private set; }
        
        protected override void Awaked()
        {
            if (!AttachedTab)
            {
                gameObject.SetActive(false);
            }
        }
        
        public void Setup(TabController tabController, DebugTab tab)
        {
            gameObject.SetActive(true);
            
            if (tab.CreateButton)
            {
                if (_titleText && tab.Title != null)
                {
                    _titleText.SetText(tab.Title);
                }
                
                if (_iconImage && tab.ButtonIcon)
                {
                    _iconImage.sprite = tab.ButtonIcon;
                }
            }
            
            _button.onClick.AddListener(() =>
            {
                tabController.Show(tab);
            });
            
            AttachedTab = tab;
        }
        
        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
        }
        
        public GameObject CreateContent(RectTransform content)
        {
            return Instantiate(content, _customContent).gameObject;
        }
    }
}