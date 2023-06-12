using KDebugger.Plugins.TriInspector;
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
        
        [Required]
        [SerializeField] private Button _button;
        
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
    }
}