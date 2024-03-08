using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Services.VisualParameters.Parameters;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
    public sealed class VisualParameterDebugCmd : DebugCmd
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _extraButtonIcon;
        
        [Space]
        [SerializeField] private DebugCmdContext _context;

        private PropertyProvider _property;
        private VisualParameter _parameter;
        
        protected override void Started()
        {
            _button.onClick.AddListener(Button_OnClick);
        }
        
        public void Setup(string cmdName, PropertyProvider property)
        {
            if (!KBootSettings.VisualParameters.HasParameter(property.PropertyType))
            {
                Destroy(gameObject);
                
                return;
            }

            _property = property;
            _parameter = _context.Create(KBootSettings.VisualParameters.GetParameter(property.PropertyType));
            
            Title = cmdName;
            
            _parameter.Setup(property);
        }
        
        private void Button_OnClick()
        {
            _context.ToggleVisibility();
        }
    }
}