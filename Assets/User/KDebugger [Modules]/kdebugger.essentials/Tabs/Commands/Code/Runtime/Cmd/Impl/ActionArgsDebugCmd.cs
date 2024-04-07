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

            foreach (var param in method.Parameters)
            {
                var parameter = _context.Create(_parameterHolder.GetParameter(param.ParameterType));
                var parameterResponsive = parameter.GetComponent<ResponsiveRectTransform>();
                
                parameterResponsive.SetRefreshMode(KResponsive.RefreshMode.Default);
                parameterResponsive.SetProfile("Default");
                parameterResponsive.enabled = false;
                
                parameter.RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 36);

                parameter.name = param.Name;
                parameter.Setup(new PropertyProvider(param.ParameterType), param.Name);
            }
        }
        
        private void Button_OnClick()
        {
            var args = _parameters.Select(parameter =>
            {
                var value = parameter.Property.GetValue();
                
                return value;
            });
            
            try
            {
                var value = _method.Invoke(args.ToArray());

                if (value != null)
                {
                    KDebug.Log($"Method return value: \"{value}\"", "Commands");
                }
            }
            catch
            {
                KDebug.LogError($"Method called with error", "Commands");
            }
        }
    }
}