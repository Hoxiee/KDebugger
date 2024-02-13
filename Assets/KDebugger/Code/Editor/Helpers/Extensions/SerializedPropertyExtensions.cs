using System;
using System.Collections.Generic;
using UnityEditor;

namespace KDebugger.Editor.Helpers.Extensions
{
    public static class SerializedPropertyExtensions
    {
        public static IEnumerable<SerializedProperty> Children(this SerializedProperty property)
        {
            if (property.isArray)
            {
                for (var i = 0; i < property.arraySize; i++)
                {
                    yield return property.GetArrayElementAtIndex(i);
                }
            }
            else if (string.IsNullOrEmpty(property.propertyPath))
            {
                var iterator = property.Copy();
                var valid = iterator.NextVisible(true);

                while (valid)
                {
                    yield return iterator.Copy();
                    
                    valid = iterator.NextVisible(false);
                }
            }
            else
            {
                var iterator = property.Copy();
                var end = iterator.GetEndProperty();
                var valid = iterator.NextVisible(true);

                while (valid && !SerializedProperty.EqualContents(iterator, end))
                {
                    yield return iterator.Copy();
                    
                    valid = iterator.NextVisible(false);
                }
            }
        }

        public static void SetPropertyValueFromString(this SerializedProperty property, string value)
        {
            try
            {
                switch (property.propertyType)
                {
                    case SerializedPropertyType.Integer:
                        property.intValue = Convert.ToInt32(value);
                        break;
                    case SerializedPropertyType.Float:
                        property.floatValue = Convert.ToSingle(value);
                        break;
                    case SerializedPropertyType.String:
                        property.stringValue = value;
                        break;
                    default:
                        EditorGUILayout.HelpBox($"The type {property.propertyType} is not supported", MessageType.Warning);
                        break;
                }
            }
            catch (FormatException)
            {
                EditorGUILayout.HelpBox($"Could not convert the value \"{value}\" to {property.propertyType}", MessageType.Error);
            }
        }

        public static string GetPropertyValueAsString(this SerializedProperty property)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    return property.intValue.ToString();
                case SerializedPropertyType.Float:
                    return property.floatValue.ToString();
                case SerializedPropertyType.String:
                    return property.stringValue;
                default:
                    return string.Empty;
            }
        }
    }
}