using System;
using System.Collections.Generic;
using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Commands;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using KDebugger.Workflow.Events;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace KDebugger.Services.Panel
{
    public sealed class ShortcutListener : DebugBehaviour
    {
        [Resolve] private KSettings _settings;
        [Resolve] private CommandHolder _commands;
        
        private IDebugPanel _debugPanel;
        
        private KSettings.ShortcutSettings.KeyboardShortcut[] _shortcuts;

        [Resolve] private IEventBus _eventBus;
        
        protected override void Awaked()
        {
            _debugPanel = GetComponent<IDebugPanel>();
            
            if (_debugPanel == null)
            {
                KDebug.LogError("ShortcutListener must be on an object with an IDebugPanel component", 
                    "Debug Panel");
                
                return;
            }
            
            _shortcuts = _settings.Shortcuts.AllShortcuts;
        }
        
        internal override void OnTick()
        {
            if (_debugPanel == null) return;
            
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
            
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                _eventBus.Fire<InputBackEvent>();
            }
            
            if (!_settings.Shortcuts.Enable) return;
            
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
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _eventBus.Fire<InputBackEvent>();
            }
            
            if (!_settings.Shortcuts.Enable) return;
            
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
