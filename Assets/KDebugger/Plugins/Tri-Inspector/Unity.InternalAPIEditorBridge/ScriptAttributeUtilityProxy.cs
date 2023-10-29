using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class ScriptAttributeUtilityProxy
    {
        private static MethodInfo _method;
        
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            var asm = typeof(UnityEditor.Editor).Assembly;
            var type = asm.GetType("UnityEditor.ScriptAttributeUtility", throwOnError: true);

            // Debug.Log(type);
            
            _method = type.GetMethod("GetHandler", 
                BindingFlags.NonPublic | BindingFlags.Static);
        }
        
        public static PropertyHandlerProxy GetHandler(SerializedProperty property)
        {
            var handler = _method.Invoke(null, new object[] { property, });

            // var handler = ScriptAttributeUtility.GetHandler(property);
            
            return new PropertyHandlerProxy(handler);
        }
    }

    internal readonly struct PropertyHandlerProxy
    {
        private readonly object _handler;
        
        private readonly PropertyInfo _hasPropertyDrawer;
        private readonly PropertyInfo _propertyDrawer;
        private readonly MethodInfo _createPropertyGUI;
        private readonly MethodInfo _getHeight;
        private readonly MethodInfo _onGUI;
        
        internal PropertyHandlerProxy(object handler)
        {
            _handler = handler;
            
            var asm = typeof(UnityEditor.Editor).Assembly;
            var type = asm.GetType("UnityEditor.PropertyHandler");

            _hasPropertyDrawer = type.GetProperty("hasPropertyDrawer");
            _propertyDrawer = type.GetProperty("propertyDrawer", BindingFlags.NonPublic);
            _createPropertyGUI = typeof(PropertyDrawer).GetMethod("CreatePropertyGUI", BindingFlags.NonPublic);
            _getHeight = type.GetMethod("GetHeight");
            _onGUI = type.GetMethod("OnGUI");
        }

        // ReSharper disable once InconsistentNaming
        public bool hasPropertyDrawer => (bool) _hasPropertyDrawer.GetValue(_handler);

        public void SetPreferredLabel(string label)
        {
#if UNITY_2022_2_OR_NEWER
            if (_propertyDrawer.GetValue(_handler) != null)
            {
                typeof(PropertyDrawer).GetProperty("m_PreferredLabel").SetValue(label);
            }

            // if (_handler.propertyDrawer != null)
            // {
            //     _handler.propertyDrawer.m_PreferredLabel = label;
            // }
#endif
        }

        public VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return null;
            var drawer = _propertyDrawer.GetValue(_handler);

            if (drawer == null) return null;

            return (VisualElement) _createPropertyGUI.Invoke(drawer, new object[] { property, });
        }

        public float GetHeight(SerializedProperty property, GUIContent label, bool includeChildren)
        {
            return (float) _getHeight.Invoke(_handler, new object[] { property, label, includeChildren, });
        }

        public bool OnGUI(Rect position, SerializedProperty property, GUIContent label, bool includeChildren)
        {
            return (bool) _onGUI.Invoke(_handler, new object[] { position, property, label, includeChildren, });
        }
    }
}