using KDebugger.Core;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(PropertyTypeAttribute))]
    internal sealed class PropertyTypeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var attr = (PropertyTypeAttribute)attribute;
            
            if (property.propertyType != SerializedPropertyType.ObjectReference)
            {
                EditorGUI.LabelField(position, label.text, "Attribute applies only to Object.");
                
                return;
            }
            
            var component = EditorGUI.ObjectField(position, label, property.objectReferenceValue, attr.Type, true);
            
            property.objectReferenceValue = component;
            property.serializedObject.ApplyModifiedProperties();
        }
    }
}