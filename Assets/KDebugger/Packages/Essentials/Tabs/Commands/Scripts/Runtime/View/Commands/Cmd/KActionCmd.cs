using KDebugger.Packages.Essentials.Tabs.Commands.Helpers;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KActionCmd : KCmdBase
    {
        [Header("Components")]
        [SerializeField] private Button _button;

        private KMethod _method;

        protected override void Start()
        {
            base.Start();
            
            _button.onClick.AddListener(Button_OnClick);
        }

        private void Button_OnClick()
        {
            var value = _method.Invoke();

            if (value != null)
            {
                Debug.Log($"[KDebugger][Commands] Method return value: <color=yellow>\"{value}\"</color>");
            }
        }

        public void Setup(string cmdName, KMethod method)
        {
            Title.SetText(cmdName);
            _method = method;
        }
    }
}