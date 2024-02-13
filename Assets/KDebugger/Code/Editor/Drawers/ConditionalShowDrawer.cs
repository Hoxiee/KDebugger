using KDebugger.Core;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(ConditionShowAttribute))] 
    public sealed class ConditionalShowDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            PropertyField field = null;
            
            var attr = (ConditionShowAttribute)attribute;
            var enabled = GetAttributeResult(attr, property);
            
            if (!attr.ShowInInspector || enabled)
            {
                field = new PropertyField(property);
                
                field.SetEnabled(enabled);
            }

            return field;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var attr = (ConditionShowAttribute)attribute;
            var enabled = GetAttributeResult(attr, property);
            
            var wasEnabled = GUI.enabled;
            
            GUI.enabled = enabled;
            if (!attr.ShowInInspector || enabled)
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
            GUI.enabled = wasEnabled;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var attr = (ConditionShowAttribute)attribute;
            var enabled = GetAttributeResult(attr, property);
            
            if (!attr.ShowInInspector || enabled)
            {
                return EditorGUI.GetPropertyHeight(property, label);
            }
            
            return -EditorGUIUtility.standardVerticalSpacing;
        }

        private static bool GetAttributeResult(ConditionShowAttribute attr, SerializedProperty property)
        {
            var enabled = true;
            var propertyPath = property.propertyPath;
            var conditionPath = propertyPath.Replace(property.name, attr.Condition);
            var sourcePropertyValue = property.serializedObject.FindProperty(conditionPath);

            if (sourcePropertyValue != null)
            {
                enabled = !sourcePropertyValue.boolValue;
            }
            else
            {
                Debug.LogWarning("Attempting to use a ConditionalHideAttribute but no matching SourcePropertyValue found in object: " + attr.Condition);
            }

            return enabled;
        }
    }
}