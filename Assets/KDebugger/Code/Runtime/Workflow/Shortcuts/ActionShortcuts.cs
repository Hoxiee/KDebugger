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
                    
                    KDebug.Tools.AddOnScreenDebugMessage(int.MinValue,
                        "[Game] on pause",
                        () =>
                        {
                            var isPause = Time.timeScale == 0;

                            if (!isPause)
                            {
                                KDebug.Tools.AddOnScreenDebugMessage(int.MinValue, 1f, 
                                    "[Game] unpaused", 
                                    displayColor: new Color32(81, 255, 58, 255));
                            }
                            
                            return isPause;
                        }, new Color32(255, 82, 70, 255));
                }
            }
        }
    }
}