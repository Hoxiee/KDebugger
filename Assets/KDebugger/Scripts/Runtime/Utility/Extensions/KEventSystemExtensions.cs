using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Utility.Extensions
{
    public static class KEventSystemExtensions
    {
        public static bool IsMouseClick(this EventSystem eventSystem, int button = -1, MouseClickPhase phase = MouseClickPhase.Any)
        {
            return IsMouseClick(eventSystem.currentInputModule.input, button, phase);
        }

        public static bool IsMouseClick(this PointerEventData eventData, int button = -1, MouseClickPhase phase = MouseClickPhase.Any)
        {
            return IsMouseClick(eventData.currentInputModule.input, button, phase);
        }

        public static bool IsMouseClick(this PointerEventData eventData, int button = -1, int clickCount = -1)
        {
            var input = eventData.currentInputModule.input;
            
            var isProcess = input.GetMouseButton(button) && clickCount == -1 ? eventData.clickCount > 0 : eventData.clickCount == clickCount;

            return isProcess && input.touchCount == 0;
        }

        public static bool IsTouch(this EventSystem eventSystem, int touchCount = -1)
        {
            return IsTouch(eventSystem.currentInputModule.input, touchCount);
        }

        public static bool IsTouch(this PointerEventData eventData, int touchCount = -1)
        {
            return IsTouch(eventData.currentInputModule.input, touchCount);
        }

        public static bool IsTouch(this EventSystem eventSystem, TouchPhase phase)
        {
            return IsTouch(eventSystem.currentInputModule.input, phase);
        }

        public static bool IsTouch(this PointerEventData eventData, TouchPhase phase)
        {
            return IsTouch(eventData.currentInputModule.input, phase);
        }

        public static void Reselect(this Selectable selectable)
        {
            if (EventSystem.current == null) return;

            EventSystem.current.SetSelectedGameObject(null);
            selectable.Select();
        }
        
        private static bool IsMouseClick(BaseInput input, int button = -1, MouseClickPhase phase = MouseClickPhase.Any)
        {
            if (!input.mousePresent) return false;

            bool isProcess;

            if (phase == MouseClickPhase.Any)
            {
                isProcess = input.GetMouseButton(button);
            }
            else
            {
                isProcess = phase == MouseClickPhase.Down
                    ? input.GetMouseButtonDown(button)
                    : input.GetMouseButtonUp(button);
            }
            
            return isProcess && input.touchCount == 0;
        }
        
        private static bool IsTouch(BaseInput input, int touchCount = -1)
        {
            if (!input.touchSupported) return false;

            var touchSuccess = touchCount == -1 ? input.touchCount > 0 : input.touchCount == touchCount;

            return touchSuccess;
        }
        
        private static bool IsTouch(BaseInput input, TouchPhase phase)
        {
            if (!input.touchSupported) return false;
            if (input.touchCount != 1) return false;

            var touch = input.GetTouch(0);
            var touchSuccess = touch.phase == phase;

            return touchSuccess;
        }

        public enum MouseClickPhase
        {
            Any,
            Up,
            Down,
        }
    }
}