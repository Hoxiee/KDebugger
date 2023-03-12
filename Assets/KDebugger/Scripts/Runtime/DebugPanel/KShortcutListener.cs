using System;
using System.Collections.Generic;
using System.Linq;

#if ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine;
#endif

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace KDebugger.DebugPanel
{
    public sealed class KShortcutListener : KMonoBehaviour
    {
        private KSettings.ShortcutSettings.KeyboardShortcut[] _shortcuts;

        private void Awake()
        {
            _shortcuts = KDebug.Settings.Shortcuts.AllShortcuts;
        }

        private void Update()
        {
            UpdateSuitableInputSystem();
        }

        private void UpdateSuitableInputSystem()
        {
#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
            switch (KDebug.Settings.UI.GeneratedInputSystemType)
            {
                case KSettings.UISettings.InputSystemType.NewInputSystem:
                    UpdateInput();
                    break;
                case KSettings.UISettings.InputSystemType.LegacyInputSystem:
                    UpdateLegacyInput();
                    break;
            }
#elif ENABLE_INPUT_SYSTEM
            UpdateInput();
#elif ENABLE_LEGACY_INPUT_MANAGER
            UpdateLegacyInput();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        private void UpdateInput()
        {
            var keyboard = Keyboard.current;
            
            if (KDebug.Settings.Shortcuts.CloseOnEscape && KDebug.Settings.Shortcuts.CanCloseOnEscape && 
                Keyboard.current.escapeKey.wasPressedThisFrame && KDebug.DebugPanel.IsVisible)
            {
                KDebug.DebugPanel.Hide();
            }
            
            var alt = keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed;
            var ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
            var shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            
            HandleReleasedShortcut(_shortcuts, alt, ctrl, shift, shortcut => 
                Keyboard.current[shortcut.InputSystemKey].wasPressedThisFrame);
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        private void UpdateLegacyInput()
        {
            if (KDebug.Settings.Shortcuts.CloseOnEscape && KDebug.Settings.Shortcuts.CanCloseOnEscape && 
                Input.GetKeyDown(KeyCode.Escape) && KDebug.DebugPanel.IsVisible)
            {
                KDebug.DebugPanel.Hide();
            }
            
            var alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            var ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            var shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            
            HandleReleasedShortcut(_shortcuts, alt, ctrl, shift, shortcut => 
                Input.GetKeyDown(shortcut.Key));
        }
#endif

        private void HandleReleasedShortcut(IEnumerable<KSettings.ShortcutSettings.KeyboardShortcut> shortcuts, 
            bool alt, bool ctrl, bool shift, Func<KSettings.ShortcutSettings.KeyboardShortcut, bool> key)
        {
            foreach (var shortcut in shortcuts)
            {
                if ((shortcut.Alt && !alt) || (!shortcut.Alt && alt)) continue;
                if ((shortcut.Ctrl && !ctrl) || (!shortcut.Ctrl && ctrl)) continue;
                if ((shortcut.Shift && !shift) || (!shortcut.Shift && shift)) continue;
                
                if (!key.Invoke(shortcut)) continue;
                
                ExecuteShortcut(shortcut);
                
                break;
            }
        }

        private void ExecuteShortcut(KSettings.ShortcutSettings.KeyboardShortcut shortcut)
        {
            if (!KDebug.Settings.Shortcuts.AllShortcuts.Contains(shortcut)) return;

            switch (shortcut.ActionType)
            {
                case KSettings.ShortcutSettings.KeyboardShortcut.ShortcutActionType.Command:
                {
                    KDebug.Commands.TryExecute(shortcut.Action);
                    
                    return;
                }
                case KSettings.ShortcutSettings.KeyboardShortcut.ShortcutActionType.TabOpening:
                {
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
                    
                    return;
                }
            }
        }
    }
}
