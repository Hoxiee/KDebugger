using System;
using System.Collections.Generic;
using NiDebugger.Commands;
using NiDebugger.Events;
using NiDebugger.VContainer.Unity;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NiDebugger.Shortcuts
{
    [Serializable]
    public sealed class ShortcutListener : IShortcutListener, ITickable
    {
        private readonly IEventBus _eventBus;
        private readonly ICommands _commands;

        private Shortcut[] _shortcuts;

        public ShortcutListener(IEventBus eventBus, ICommands commands)
        {
            _eventBus = eventBus;
            _commands = commands;
        }

        public void Tick()
        {
            UpdateSuitableInputSystem();
        }
        
        private void UpdateSuitableInputSystem()
        {
#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
            switch (NiSettings.Current.UI.GenEventSystemType)
            {
                case NiSettings.UISettings.EventSystemType.NewInputSystem:
                    UpdateInput();
                    break;
                case NiSettings.UISettings.EventSystemType.LegacyInputSystem:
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
            
            if (!NiSettings.Current.Shortcuts.Enable) return;
            
            var alt = keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed;
            var ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
            var shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            
            HandleReleasedShortcut(_shortcuts, alt, ctrl, shift, shortcut => Keyboard.current[shortcut.InputSystemKey].wasPressedThisFrame);
        }
#endif
        
#if ENABLE_LEGACY_INPUT_MANAGER
        private void UpdateLegacyInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _eventBus.Fire<InputBackEvent>();
            }
            
            if (!NiSettings.Current.Shortcuts.Enable) return;
            
            var alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            var ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            var shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            
            HandleReleasedShortcut(_shortcuts, alt, ctrl, shift, shortcut => Input.GetKeyDown(shortcut.Key));
        }
#endif
        
        private void HandleReleasedShortcut(IEnumerable<Shortcut> shortcuts, bool alt, bool ctrl, bool shift, 
            Func<Shortcut, bool> key)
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