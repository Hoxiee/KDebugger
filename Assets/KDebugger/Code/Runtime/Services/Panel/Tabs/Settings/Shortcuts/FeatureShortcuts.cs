using KDebugger.Services.EventBus;
using KDebugger.Services.Panel.Tabs.Settings.BuiltIn;
using KDebugger.Services.VisualParameters.Parameters.Base;

// ReSharper disable once CheckNamespace
namespace KDebugger.Workflow.Shortcuts
{
    internal static partial class FeatureShortcuts
    {
        public sealed class ShowWireframes : IDebugShortcutEvent
        {
            private const string PARAMETER_GROUP = GameSettings.FEATURES_GROUP;
            private const string PARAMETER_NAME = "Show Wireframes";
            
            private VisualParameterBase<bool> _parameter;
            
            private static readonly int _parameterNameHash = $"{PARAMETER_GROUP}/{PARAMETER_NAME}".GetHashCode();
            
            public void Execute()
            {
                if (!_parameter)
                {
                    _parameter = KDebug.Tabs.Settings.GetEntry<bool>(PARAMETER_GROUP, PARAMETER_NAME);
                }
                
                var value = _parameter.Value;
                
                _parameter.SetValue(!value);
                
                KDebug.Tools.AddOnScreenDebugMessage(_parameterNameHash, 1f,
                    $"<color=#C0C0C0>[FEATURE]</color> {PARAMETER_NAME} is <color={(value ? "red>disabled" : "green>enabled")}</color>");
            }
        }
    }
}