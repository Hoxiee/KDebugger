using KDebugger.Plugins.TriInspector.Editor;
using KDebugger.Plugins.TriInspector.Editor.Elements;
using KDebugger.Plugins.TriInspector.Editor.Drawers;
using KDebugger.Plugins.TriInspector.Editor.Utilities;
using KDebugger.Plugins.TriInspector.UnityInternalAPIEditorBridge012;

[assembly: RegisterTriValueDrawer(typeof(CustomBuiltInDrawer), TriDrawerOrder.Fallback - 999)]

namespace KDebugger.Plugins.TriInspector.Editor.Drawers
{
    public class CustomBuiltInDrawer : TriValueDrawer<object>
    {
        public override TriElement CreateElement(TriValue<object> propertyValue, TriElement next)
        {
            var property = propertyValue.Property;

            if (property.TryGetSerializedProperty(out var serializedProperty))
            {
                var handler = ScriptAttributeUtilityProxy.GetHandler(serializedProperty);

                var drawWithHandler = handler.hasPropertyDrawer ||
                                      property.PropertyType == TriPropertyType.Primitive ||
                                      TriUnityInspectorUtilities.MustDrawWithUnity(property);

                if (drawWithHandler)
                {
                    return new TriBuiltInPropertyElement(property, serializedProperty, handler);
                }
            }

            return base.CreateElement(propertyValue, next);
        }
    }
}