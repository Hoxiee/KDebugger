using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Services.VisualParameters;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
    public sealed class ActionArgsDebugCmd : DebugCmd
    {
        [SerializeField] private Button _button;
        [SerializeField] private Button _buttonExtra;
        
        [Space]
        [SerializeField] private DebugCmdContext _context;
        
        [Resolve] private VisualParameterHolder _parameters;
        
        private MethodProvider _method;
        
        protected override void Started()
        {
            _button.onClick.AddListener(Button_OnClick);
            _buttonExtra.onClick.AddListener(ButtonExtra_OnClick);
        }
        
        public void Setup(string cmdName, MethodProvider method)
        {
            _method = method;
            
            Title = cmdName;
            
            
        }
        
        private void Button_OnClick()
        {
            var value = _method.Invoke();
            
            if (value != null)
            {
                KDebug.Log($"Method return value: <color=yellow>\"{value}\"</color>", "Commands");
            }
        }
        
        private void ButtonExtra_OnClick()
        {
            var value = _method.Invoke();
            
            if (value != null)
            {
                KDebug.Log($"Method return value: <color=yellow>\"{value}\"</color>", "Commands");
            }
        }
    }
}