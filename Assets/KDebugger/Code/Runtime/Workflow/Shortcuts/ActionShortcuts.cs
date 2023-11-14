using System;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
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
                    
                    KDebug.Tools.AddOnScreenDebugMessage(int.MinValue + 1,
                        "<color=#C0C0C0>[Game]</color> On pause",
                        () =>
                        {
                            var isPause = Time.timeScale == 0;

                            if (!isPause)
                            {
                                KDebug.Tools.AddOnScreenDebugMessage(int.MinValue + 1, 1f, 
                                    "<color=#C0C0C0>[Game]</color> Unpaused", 
                                    displayColor: new Color32(81, 255, 58, 255));
                            }
                            
                            return isPause;
                        }, new Color32(255, 82, 70, 255));
                }
            }
        }
        
        public sealed class GCCollect : IDebugShortcutEvent
        {
            public void Execute()
            {
                var before = GC.GetTotalMemory(false);
                
                GC.Collect();
                
                var after = GC.GetTotalMemory(true);
                
                KDebug.Tools.AddOnScreenDebugMessage(int.MinValue + 745, 3f, 
                    $"<color=#C0C0C0>[Game]</color> GC collect {((before - after) / 1048576D).ToString($"0.00")} MB");
            }
        }
        
        public sealed class HideDebugUI : IDebugShortcutEvent
        {
            [Resolve(true)] private IDebugPanel _debugPanel;
            
            public void Execute()
            {
                this.EnsureServicesWithAttributes();
                
                KDebug.Tools.OnScreenTools.ToggleOnScreenDebugMessagesVisibility();
            }
        }
    }
}