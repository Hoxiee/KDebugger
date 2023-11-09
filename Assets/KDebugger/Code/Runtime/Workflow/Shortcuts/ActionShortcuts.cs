using JetBrains.Annotations;
using KDebugger.Services.EventBus;
using UnityEngine;

namespace KDebugger.Workflow.Shortcuts
{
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
        
        public sealed class Pause : IDebugShortcutEvent
        {
            private float _cachedTimeScale;
            
            public void Execute()
            {
                if (Time.timeScale == 0)
                {
                    Time.timeScale = _cachedTimeScale;
                }
                else
                {
                    _cachedTimeScale = Time.timeScale;
                    
                    Time.timeScale = 0;
                }
            }
        }
    }
}