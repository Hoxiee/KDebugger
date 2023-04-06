using KDebugger.Plugins.TriInspector.Attributes;
using KDebugger.Plugins.TriInspector.Editor;
using KDebugger.Plugins.TriInspector.Editor.Drawers;
using UnityEditor;
using UnityEngine;

[assembly: RegisterTriAttributeDrawer(typeof(LabelWidthDrawer), TriDrawerOrder.Decorator)]

namespace KDebugger.Plugins.TriInspector.Editor.Drawers
{
    public class LabelWidthDrawer : TriAttributeDrawer<LabelWidthAttribute>
    {
        public override void OnGUI(Rect position, TriProperty property, TriElement next)
        {
            var oldLabelWidth = EditorGUIUtility.labelWidth;

            EditorGUIUtility.labelWidth = Attribute.Width;
            next.OnGUI(position);
            EditorGUIUtility.labelWidth = oldLabelWidth;
        }
    }
}