using NiDebugger.Editor.Elements;
using NiDebugger.Shortcuts;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(Shortcut))]
    internal sealed class ShortcutDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var element = new ShortcutElement(NiBootSettings.References.Commands, property.displayName);

            element.BindProperty(property);
            
            return element;
        }
    }
}