using System;
using System.Linq;
using KDebugger.Core.Providers;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Responsive;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Responsive.Base;
using KDebugger.Services.VisualParameters;
using KDebugger.Services.VisualParameters.Parameters;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.Cmd.Impl
{
    public sealed class ActionArgsDebugCmd : DebugCmd
    {
        [SerializeField] private Button _button;
        
        [Space]
        [SerializeField] private Button _extraButton;
        
        [Space]
        [SerializeField] private DebugCmdContext _context;
        
        private VisualParameterHolder _parameterHolder;

        private VisualParameter[] _parameters;
        private MethodProvider _method;
        
        protected override void Started()
        {
            _button.onClick.AddListener(Button_OnClick);
            _extraButton.onClick.AddListener(_context.ToggleVisibility);
        }
        
        public void Setup(string cmdName, MethodProvider method)
        {
            _parameterHolder ??= KDebug.Services.Resolve<VisualParameterHolder>();
            
            _method = method;
            
            Title = cmdName;

            _parameters = new VisualParameter[method.Parameters.Length];

            for (var i = 0; i < method.Parameters.Length; i++)
            {
                var parameterInfo = method.Parameters[i];
                
                var parameter = _context.Create(_parameterHolder.GetParameter(parameterInfo.ParameterType));
                var responsive = parameter.GetComponent<ResponsiveRectTransform>();
                
                responsive.SetRefreshMode(KResponsive.RefreshMode.Default);
                responsive.SetProfile("Default");
                responsive.enabled = false;
                
                parameter.RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 36);
                
                parameter.name = parameterInfo.Name;
                
                parameter.Setup(new PropertyProvider(parameterInfo.ParameterType), parameterInfo.Name);
                
                if (parameterInfo.HasDefaultValue)
                {
                    parameter.SetValue(parameterInfo.DefaultValue);
                }
                
                _parameters[i] = parameter;
            }
        }
        
        private void Button_OnClick()
        {
            var args = _parameters.Select(parameter =>
            {
                var val = parameter.GetValue();

                if (val is IConvertible)
                {
                    val = Convert.ChangeType(val, parameter.Property.PropertyType);
                }

                return val;
            });
            
            try
            {
                var value = _method.Invoke(args.ToArray());

                if (value != null)
                {
                    KDebug.Log($"Method return value: \"{value}\"", "Commands");
                }
            }
            catch (Exception e)
            {
                KDebug.LogError($"Method called with error:\n\n{e.Message}", "Commands");
            }
        }
    }
}