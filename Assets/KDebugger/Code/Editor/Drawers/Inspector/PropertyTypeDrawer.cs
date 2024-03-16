using KDebugger.Core;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(PropertyTypeAttribute))]
    internal sealed class PropertyTypeDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var attr = (PropertyTypeAttribute)attribute;

            var field = new ObjectField();
            field.BindProperty(property);
            
            field.objectType = attr.Type;
            field.allowSceneObjects = true;

            field.RegisterValueChangedCallback(evt =>
            {
                property.objectReferenceValue = evt.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });
            
            return field;
        }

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