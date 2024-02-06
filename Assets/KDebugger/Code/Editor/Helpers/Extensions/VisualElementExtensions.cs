using UnityEngine.UIElements;

namespace KDebugger.Editor.Helpers.Extensions
{
    internal static class VisualElementExtensions
    {
        public static void SetDisplay(this VisualElement visualElement, bool display)
        {
            if (visualElement == null) return;
            
            visualElement.style.display = new StyleEnum<DisplayStyle>(display ? DisplayStyle.Flex : DisplayStyle.None);
        }
    }
}