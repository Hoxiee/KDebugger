using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Layout;
using KDebugger.Services.VisualParameters.Parameters;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
    public sealed class VisualParameterDebugCmd : DebugCmd
    {
        [SerializeField] private Button _button;
        
        [Space]
        [SerializeField] private Button _extraButton;
        [SerializeField] private Image _extraButtonIcon;
        
        [Space]
        [SerializeField] private DebugCmdContext _context;

        private VisualParameter _parameter;
        
        protected override void Started()
        {
            _button.onClick.AddListener(Button_OnClick);
            
            // _context.RebuildLayout();
        }
        
        public void Setup(string cmdName, PropertyProvider property)
        {
            if (!KBootSettings.VisualParameters.HasParameter(property.PropertyType))
            {
                Destroy(gameObject);
                
                return;
            }

            _parameter = _context.Create(KBootSettings.VisualParameters.GetParameter(property.PropertyType));
            
            Title = cmdName;
            
            _parameter.Setup(property);
        }

        public void ChangeIcon(Sprite icon)
        {
            _extraButtonIcon.sprite = icon;
        }

        public void ChangeToVertical()
        {
            var contextLayout = _context.GetComponent<AdvancedLayoutGroup>();
            contextLayout.childControlHeight = true;
            
            var paramLayout = _parameter.gameObject.AddComponent<VerticalLayoutGroup>();
            paramLayout.childControlHeight = true;
            paramLayout.childForceExpandHeight = true;
            
            var contentLayout = paramLayout.gameObject.GetComponentInChildren<AdvancedLayoutGroup>();

            for (var i = 0; i < contentLayout.transform.childCount; i++)
            {
                var child = contentLayout.transform.GetChild(i);
                
                var layoutElement = child.gameObject.AddComponent<LayoutElement>();
                
                layoutElement.minHeight = 56;
                layoutElement.preferredHeight = 56;
            }
            
            contentLayout.ChangeLayoutType(AdvancedLayoutGroup.LayoutGroupType.Vertical);
        }
        
        private void Button_OnClick()
        {
            _context.ToggleVisibility();
        }
    }
}