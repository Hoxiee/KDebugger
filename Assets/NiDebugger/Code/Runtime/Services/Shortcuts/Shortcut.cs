using System;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
UnityEngine.InputSystem;
#endif

namespace NiDebugger.Shortcuts
{
    [Serializable]
    public struct Shortcut
    {
        public KeyModifier Modifiers;
        public KeyCode Key;
        public string Action;
        
        public bool Alt => (Modifiers & KeyModifier.Alt) != 0;
        public bool Ctrl => (Modifiers & KeyModifier.Ctrl) != 0;
        public bool Shift => (Modifiers & KeyModifier.Shift) != 0;
        
#if ENABLE_INPUT_SYSTEM
        private Key _inputSystemKey;
                
        public Key InputSystemKey => _inputSystemKey != UnityEngine.InputSystem.Key.None 
            ? _inputSystemKey 
            : _inputSystemKey = Key.ToInputSystemKey();
#endif
        
        internal Shortcut(KeyModifier modifiers, KeyCode key, string action) : this()
        {
            Modifiers = modifiers;
            Key = key;
            Action = action;
        }
        
        public bool Equals(bool alt, bool shift, bool ctrl, KeyCode key)
        {
            return Alt == alt && Shift == shift && Ctrl == ctrl && Key == key;
        }
    }
}