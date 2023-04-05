using System;
using System.Collections.Generic;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Services.Command;
using KDebugger.Core.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace KDebugger.Panel
{
    public sealed class KShortcutListener : DebugBehaviour
    {
        private KSettings _settings;
        private DebugPanel _debugPanel;
        private Commands _commands;
        
        private KSettings.ShortcutSettings.KeyboardShortcut[] _shortcuts;

        private void Awake()
        {
            _settings = KDebugServices.Resolve<KSettings>();
            _debugPanel = KDebugServices.Resolve<DebugPanel>();
            _commands = KDebugServices.Resolve<Commands>();
            
            _shortcuts = _settings.Shortcuts.AllShortcuts;
        }
        
        private void Update()
        {
            UpdateSuitableInputSystem();
        }
        
        private void UpdateSuitableInputSystem()
        {
#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
            switch (_settings.UI.GeneratedInputSystemType)
            {
                case KSettings.UISettings.InputSystemType.NewInputSystem:
                    UpdateInput();
                    break;
                case KSettings.UISettings.InputSystemType.LegacyInputSystem:
                    UpdateLegacyInput();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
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
            
            if (_settings.Shortcuts.ClosePanelOnEscape && !_debugPanel.EscapeIsLocked && _debugPanel.IsVisible && 
                keyboard.escapeKey.wasPressedThisFrame)
            {
                _debugPanel.ChangeVisibility(false);
            }
            
            var alt = keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed;
            var ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
            var shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            
            HandleReleasedShortcut(_shortcuts, alt, ctrl, shift,
                shortcut => Keyboard.current[shortcut.InputSystemKey].wasPressedThisFrame);
        }
#endif
        
#if ENABLE_LEGACY_INPUT_MANAGER
        private void UpdateLegacyInput()
        {
            if (_settings.Shortcuts.ClosePanelOnEscape && !_debugPanel.EscapeIsLocked && _debugPanel.IsVisible && 
                Input.GetKeyDown(KeyCode.Escape))
            {
                _debugPanel.ChangeVisibility(false);
            }
            
            var alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            var ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            var shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            
            HandleReleasedShortcut(_shortcuts, alt, ctrl, shift, 
                shortcut => Input.GetKeyDown(shortcut.Key));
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
                
                _commands.Execute(shortcut.Action);
                
                break;
            }
        }
    }
}
