using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Utility.Extensions
{
    public static class KEventSystemExtensions
    {
        public static bool IsMouseClick(this EventSystem eventSystem, int button = -1)
        {
            var input = eventSystem.currentInputModule.input;
            var buttonUp = button == -1 || input.GetMouseButtonUp(button);
            
            return input.mousePresent && buttonUp && input.touchCount == 0;
        }

        public static bool IsMouseClick(this PointerEventData eventData, int button = -1)
        {
            var input = eventData.currentInputModule.input;
            var buttonUp = button == -1 || input.GetMouseButtonUp(button);
            
            return input.mousePresent && buttonUp && input.touchCount == 0;
        }

        public static bool IsTouch(this EventSystem eventSystem, int touchCount = -1)
        {
            var input = eventSystem.currentInputModule.input;
            
            return input.touchSupported && input.touchCount == touchCount;
        }

        public static bool IsTouch(this PointerEventData eventData, int touchCount = -1)
        {
            var input = eventData.currentInputModule.input;
            
            return input.touchSupported && input.touchCount == touchCount;
        }

        public static void Reselect(this Selectable selectable)
        {
            if (EventSystem.current == null) return;

            EventSystem.current.SetSelectedGameObject(null);
            selectable.Select();
        }
    }
}