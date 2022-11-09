using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace KDebugger.DebugPanel
{
    public sealed class KShortcutListener : MonoBehaviour
    {
        private KSettings.ShortcutSettings.KeyboardShortcut[] _openTabShortcuts;
        
        private void Awake()
        {
            _openTabShortcuts = KSettings.Instance.Shortcuts.TabOpenShortcuts;
        }

        private void Update()
        {
            UpdateSuitableInputSystem();
        }

        private void UpdateSuitableInputSystem()
        {
#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
            switch (KSettings.Instance.UI.GeneratedInputSystemType)
            {
                case KSettings.UISettings.InputSystemType.NewInputSystem:
                    UpdateNewInputSystem();
                    break;
                case KSettings.UISettings.InputSystemType.LegacyInputSystem:
                    UpdateLegacyInputSystem();
                    break;
            }
#elif ENABLE_INPUT_SYSTEM
            UpdateNewInputSystem();
#elif ENABLE_LEGACY_INPUT_MANAGER
            UpdateLegacyInputSystem();
#endif
        }

        private void UpdateNewInputSystem()
        {
            var keyboard = Keyboard.current;
            
            if (KSettings.Instance.Shortcuts.CloseOnEscape && Keyboard.current.escapeKey.isPressed && KDebug.DebugPanel.IsVisible)
            {
                KDebug.DebugPanel.Hide();
            }
            
            var alt = keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed;
            var ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
            var shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            
            HandleReleasedShortcut(_openTabShortcuts, alt, ctrl, shift, shortcut => 
                Keyboard.current[shortcut.NewInputSystemKey].wasPressedThisFrame);
        }

        private void UpdateLegacyInputSystem()
        {
            if (KSettings.Instance.Shortcuts.CloseOnEscape && Input.GetKeyDown(KeyCode.Escape) && KDebug.DebugPanel.IsVisible)
            {
                KDebug.DebugPanel.Hide();
            }
            
            var alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            var ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            var shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            
            HandleReleasedShortcut(_openTabShortcuts, alt, ctrl, shift, shortcut => 
                Input.GetKeyDown(shortcut.Key));
        }

        private void HandleReleasedShortcut(IEnumerable<KSettings.ShortcutSettings.KeyboardShortcut> shortcuts, 
            bool alt, bool ctrl, bool shift, Func<KSettings.ShortcutSettings.KeyboardShortcut, bool> key)
        {
            foreach (var shortcut in shortcuts)
            {
                if ((shortcut.Alt && !alt) || (!shortcut.Alt && alt)) continue;
                if ((shortcut.Ctrl && !ctrl) || (!shortcut.Ctrl && ctrl)) continue;
                if ((shortcut.Shift && !shift) || (!shortcut.Shift && shift)) continue;
                
                if (!key.Invoke(shortcut)) continue;
                
                ExecuteTabOpenShortcut(shortcut);
                
                break;
            }
        }

//         private void UpdateInputSystem()
//         {
// #if ENABLE_INPUT_SYSTEM
//             var keyboard = Keyboard.current;
//             
//             if (KSettings.Instance.Shortcuts.CloseOnEscape && Keyboard.current.escapeKey.isPressed && KDebug.DebugPanel.IsVisible)
//             {
//                 KDebug.DebugPanel.Hide();
//             }
//             
//             var alt = keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed;
//             var ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
//             var shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
// #elif ENABLE_LEGACY_INPUT_MANAGER
//             if (KSettings.Instance.Shortcuts.CloseOnEscape && Input.GetKeyDown(KeyCode.Escape) && KDebug.DebugPanel.IsVisible)
//             {
//                 KDebug.DebugPanel.Hide();
//             }
//             
//             var alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
//             var ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
//             var shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
// #endif
//             
//             foreach (var shortcut in KSettings.Instance.Shortcuts.TabOpenShortcuts)
//             {
//                 if ((shortcut.Alt && !alt) || (!shortcut.Alt && alt)) continue;
//                 if ((shortcut.Ctrl && !ctrl) || (!shortcut.Ctrl && ctrl)) continue;
//                 if ((shortcut.Shift && !shift) || (!shortcut.Shift && shift)) continue;
//                 
// #if ENABLE_INPUT_SYSTEM
//                 if (!keyboard[shortcut.Key].wasPressedThisFrame) continue;
// #elif ENABLE_LEGACY_INPUT_MANAGER
//                 if (!Input.GetKeyDown(shortcut.Key)) continue;
// #endif
//                 
//                 ExecuteTabOpenShortcut(shortcut);
//                 
//                 break;
//             }
//         }

        private void ExecuteTabOpenShortcut(KSettings.ShortcutSettings.KeyboardShortcut shortcut)
        {
            if (!KSettings.Instance.Shortcuts.TabOpenShortcuts.Contains(shortcut)) return;
            if (!KDebug.DebugPanel.TabController.TryGetTab(shortcut.Action, out var tab)) return;
            
            var activeTab = KDebug.DebugPanel.TabController.ActiveTab;
            
            if (KDebug.DebugPanel.IsVisible)
            {
                if (activeTab && activeTab == tab)
                {
                    KDebug.DebugPanel.Hide();
                }
                else
                {
                    KDebug.DebugPanel.TabController.ShowTab(tab);
                }
            }
            else
            {
                KDebug.DebugPanel.TabController.ShowTab(tab);
                KDebug.DebugPanel.Show();
            }
        }
    }
}