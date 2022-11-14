using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using KDebugger.Tabs.Commands.Helpers;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Tabs.Commands.View.Commands.Context;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KActionParamsCmd : KCmd
    {
        [Header("Components")]
        [SerializeField] private Button _button;

        private readonly List<KCmdParam> _params = new List<KCmdParam>();

        private KMethod _method;

        protected override void Start()
        {
            base.Start();
    
            _button.onClick.AddListener(Button_OnClick);

            foreach (var parameterInfo in _method.Parameters)
            {
                var param = Context.AddParam(parameterInfo.Name, parameterInfo.ParameterType);

                if (parameterInfo.HasDefaultValue)
                {
                    param.Value = parameterInfo.DefaultValue?.ToString();
                }
                
                _params.Add(param);
            }
        }

        private void Button_OnClick()
        {
            var args = _params.Select(cmd => Convert.ChangeType(cmd.Value, cmd.ParamType, CultureInfo.InvariantCulture));

            try
            {
                var value = _method.Invoke(args.ToArray());

                if (value != null)
                {
                    Debug.Log($"[KDebugger][Commands] Method return value: \"{value}\"");
                }
            }
            catch
            {
                Debug.LogError($"[KDebugger][Commands] Method called with error");
            }
        }

        public void Setup(string cmdName, KMethod method)
        {
            Title.SetText(cmdName);
            _method = method;
        }
    }
}