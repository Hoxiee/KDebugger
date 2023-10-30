using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class ScriptAttributeUtilityProxy
    {
        private static MethodInfo _getHandler;
        
        public static PropertyInfo hasPropertyDrawer;
        public static PropertyInfo propertyDrawer;
        public static MethodInfo createPropertyGUI;
        public static MethodInfo getHeight;
        public static MethodInfo onGUI;
        
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            var asm = typeof(Editor).Assembly;
            var type = asm.GetType("UnityEditor.ScriptAttributeUtility", throwOnError: true);
            
            _getHandler = type.GetMethod("GetHandler", BindingFlags.NonPublic | BindingFlags.Static);
            
            var propertyHandlerType = asm.GetType("UnityEditor.PropertyHandler");

            hasPropertyDrawer = propertyHandlerType.GetProperty("hasPropertyDrawer");
            propertyDrawer = propertyHandlerType.GetProperty("propertyDrawer", BindingFlags.Instance | BindingFlags.NonPublic);
            getHeight = propertyHandlerType.GetMethod("GetHeight");
            onGUI = propertyHandlerType.GetMethod("OnGUI");
        }
        
        public static PropertyHandlerProxy GetHandler(SerializedProperty property)
        {
            var handler = _getHandler.Invoke(null, new object[] { property, });
            
            return new PropertyHandlerProxy(handler);
        }
    }

    internal readonly struct PropertyHandlerProxy
    {
        private readonly object _handler;
        
        internal PropertyHandlerProxy(object handler)
        {
            _handler = handler;
        }

        // ReSharper disable once InconsistentNaming
        public bool hasPropertyDrawer => (bool) ScriptAttributeUtilityProxy.hasPropertyDrawer.GetValue(_handler);

        public void SetPreferredLabel(string label)
        {
#if UNITY_2022_2_OR_NEWER
            var ins = ScriptAttributeUtilityProxy.propertyDrawer.GetValue(_handler);
            
            if (ins != null)
            {
                typeof(PropertyDrawer)
                    .GetField("m_PreferredLabel", BindingFlags.NonPublic | BindingFlags.Instance)?
                    .SetValue(ins, label);
            }
#endif
        }

        public VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var drawer = (PropertyDrawer) ScriptAttributeUtilityProxy.propertyDrawer.GetValue(_handler);

            return drawer?.CreatePropertyGUI(property);
        }

        public float GetHeight(SerializedProperty property, GUIContent label, bool includeChildren)
        {
            return (float) ScriptAttributeUtilityProxy.getHeight.Invoke(_handler, new object[]
            {
                property, label, includeChildren,
            });
        }

        public bool OnGUI(Rect position, SerializedProperty property, GUIContent label, bool includeChildren)
        {
            return (bool) ScriptAttributeUtilityProxy.onGUI.Invoke(_handler, new object[]
            {
                position, property, label, includeChildren,
            });
        }
    }
}