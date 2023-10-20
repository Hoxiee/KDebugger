using KDebugger.Plugins.TriInspector.Editors;
using KDebugger.Plugins.TriInspector.Elements;
using KDebugger.Plugins.TriInspector.Utilities;
using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.Drawers;
using KDebugger.Plugins.TriInspector.UnityInternalBridge;

[assembly: RegisterTriValueDrawer(typeof(CustomBuiltInDrawer), TriDrawerOrder.Fallback - 999)]

namespace KDebugger.Plugins.TriInspector.Drawers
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
                    handler.SetPreferredLabel(property.DisplayName);

                    var visualElement = handler.CreatePropertyGUI(serializedProperty);

                    if (visualElement != null &&
                        TriEditorCore.UiElementsRoots.TryGetValue(property.PropertyTree, out var rootElement))
                    {
                        return new TriUiToolkitPropertyElement(property, serializedProperty,
                            visualElement, rootElement);
                    }

                    return new TriBuiltInPropertyElement(property, serializedProperty, handler);
                }
            }

            return base.CreateElement(propertyValue, next);
        }
    }
}