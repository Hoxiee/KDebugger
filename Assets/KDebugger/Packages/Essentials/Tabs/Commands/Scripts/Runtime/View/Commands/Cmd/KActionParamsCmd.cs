using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Packages.Essentials.Tabs.Commands.Helpers;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KActionParamsCmd : KCmdBase
    {
        [Header("Components")]
        [SerializeField] private Button _button;

        private readonly List<KParameterBase> _parameters = new List<KParameterBase>();

        private KMethod _method;

        protected override void Start()
        {
            base.Start();
            
            _button.onClick.AddListener(Button_OnClick);
            
            foreach (var parameterInfo in _method.Parameters)
            {
                var parameter = Context.AddParameter(
                    parameterInfo.ParameterType, 
                    parameterInfo.Name, 
                    parameterInfo.HasDefaultValue ? parameterInfo.DefaultValue : null);
                
                _parameters.Add(parameter);
            }
        }

        private void Button_OnClick()
        {
            var args = _parameters.Select(parameter =>
            {
                var value = parameter.GetValue();

                return Convert.ChangeType(value, value.GetType());
            });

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