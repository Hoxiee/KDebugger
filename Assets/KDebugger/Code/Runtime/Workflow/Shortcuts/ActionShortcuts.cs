using System;
using System.Globalization;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#else
using System.Collections;
using UnityEngine.SceneManagement;
#endif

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
                EditorApplication.ExitPlaymode();
#else
                DebugBehaviourUpdater.CoroutineRunner.Run(Routine());
#endif
            }

#if !UNITY_EDITOR
            IEnumerator Routine()
            {
                for (var i = 3; i > 0; i--)
                {
                    KDebug.AddOnScreenDebugMessage(int.MinValue + 740, -1,
                        $"<color=#C0C0C0>[Game]</color> Qutting in {i}...");
                    
                    yield return new WaitForSeconds(1);
                }
                
                Application.Quit();
            }
#endif
        }
        
        public sealed class Restart : IDebugShortcutEvent
        {
            public void Execute()
            {
#if UNITY_EDITOR
                EditorPrefs.SetBool($"{KBootSettings.ProjectID}_RestartRequest", true);
                
                EditorApplication.ExitPlaymode();
#else
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                
                KDebug.AddOnScreenDebugMessage(int.MinValue + 2, 1f,
                    "<color=#C0C0C0>[Game]</color> Scene reloaded");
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
                    
                    KDebug.AddOnScreenDebugMessage(int.MinValue + 1,
                        $"<color=#C0C0C0>[Game]</color> On pause (Time.timeScale = {Time.timeScale.ToString(CultureInfo.CurrentCulture)})",
                        () =>
                        {
                            var isPause = Time.timeScale == 0;

                            if (!isPause)
                            {
                                KDebug.AddOnScreenDebugMessage(int.MinValue + 1, 1f, 
                                    $"<color=#C0C0C0>[Game]</color> Unpaused (Time.timeScale = {Time.timeScale.ToString(CultureInfo.CurrentCulture)})", 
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
                
                KDebug.AddOnScreenDebugMessage(int.MinValue + 745, 3f, 
                    $"<color=#C0C0C0>[Game]</color> GC collect {((before - after) / 1048576D).ToString($"0.00")} MB");
            }
        }
        
        public sealed class HideDebugUI : IDebugShortcutEvent
        {
            [Resolve(true)] private IDebugPanel _debugPanel;
            
            public void Execute()
            {
                this.EnsureServicesWithAttributes();
                
                var isActive = !_debugPanel.InGameCanvas.gameObject.activeSelf;
                
                _debugPanel.InGameCanvas.gameObject.SetActive(isActive);
                KDebug.ScreenMessagesController.ChangeVisibility(isActive);
            }
        }
    }
}