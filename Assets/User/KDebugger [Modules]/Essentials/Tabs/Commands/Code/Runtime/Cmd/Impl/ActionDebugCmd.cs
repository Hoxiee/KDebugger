using KDebugger.Core.Providers;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
    public sealed class ActionDebugCmd : DebugCmd
    {
        [SerializeField] private Button _button;
        
        private MethodProvider _method;
        
        protected override void Started()
        {
            _button.onClick.AddListener(Button_OnClick);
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
    }
}