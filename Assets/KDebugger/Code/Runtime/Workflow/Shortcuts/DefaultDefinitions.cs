using JetBrains.Annotations;
using KDebugger.Services.EventBus;

namespace KDebugger.Workflow.Shortcuts
{
    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    internal static partial class FeatureShortcuts
    {
        
    }
    
    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    internal static partial class ActionShortcuts
    {
        public sealed class Quit : IDebugShortcutEvent
        {
            public void Execute()
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.ExitPlaymode();
#else
                Application.Quit();
#endif
            }
        }
    }
}