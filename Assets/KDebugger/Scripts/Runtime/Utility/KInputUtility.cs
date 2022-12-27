using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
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
        
        public static bool GetKeyUp(KeyCode key)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyUp(key);
#elif ENABLE_INPUT_SYSTEM
            return Keyboard.current[ConvertToKey(key)].wasReleasedThisFrame; 
#endif
        }

        public static bool GetCancelKey()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.Escape) || Input.GetKey(KeyCode.JoystickButton1);
#elif ENABLE_INPUT_SYSTEM
            return Keyboard.current[Key.Escape].isPressed || Gamepad.current.bButton.isPressed;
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