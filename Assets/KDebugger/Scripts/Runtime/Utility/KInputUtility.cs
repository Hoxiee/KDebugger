using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace KDebugger.Utility
{
    public static class KInputUtility
    {
        public static bool GetKeyDown(KeyCode key)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(key);
#elif ENABLE_INPUT_SYSTEM
            return Keyboard.current[ConvertToKey(key)].wasPressedThisFrame; 
#endif
        }
        
        public static bool GetKey(KeyCode key)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(key);
#elif ENABLE_INPUT_SYSTEM
            return Keyboard.current[ConvertToKey(key)].isPressed; 
#endif
        }
        
#if ENABLE_LEGACY_INPUT_MANAGER
        public static bool GetKeyUp(KeyCode key)
        {
            return Input.GetKeyUp(key);
        }
#endif
        
#if ENABLE_INPUT_SYSTEM 
        public static bool GetKeyUp(GamepadButton key)
        {
            return Gamepad.current != null && Gamepad.current[key].wasReleasedThisFrame; 
        }
        
        public static bool GetKeyUp(Key key)
        {
            return Gamepad.current != null && Keyboard.current[key].wasReleasedThisFrame; 
        }
#endif

        public static bool GetCancelKey()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.Escape) || Input.GetKey(KeyCode.JoystickButton1);
#elif ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                return Keyboard.current[Key.Escape].isPressed;
            }
            
            if (Gamepad.current != null)
            {
                return Gamepad.current.bButton.isPressed;
            }

            return false;
#endif
        }

#if ENABLE_INPUT_SYSTEM
        public static Key ConvertToKey(KeyCode keyCode)
        {
            var key = Key.None;

            if (Keyboard.current[keyCode.ToString()] is KeyControl keyControl)
            {
                for (var i = 0; i < Keyboard.current.allKeys.Count; i++)
                {
                    if (Keyboard.current.allKeys[i] != keyControl) continue;

                    key = (Key)(i + 1);

                    break;
                }
            }

            return key;
        }
#endif
    }
}
