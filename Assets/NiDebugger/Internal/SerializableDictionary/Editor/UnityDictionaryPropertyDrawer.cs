using NiDebugger.Internal.SerializableDictionary;
using UnityEditor;
using UnityEngine;

namespace NiDebugger.Internal.Editor.SerializableDictionary
{
    [CustomPropertyDrawer(typeof(UnityDictionary<,>))]
    internal class UnityDictionaryPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var prop = property.FindPropertyRelative("list");
            EditorGUI.PropertyField(position, prop, label);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var prop = property.FindPropertyRelative("list");
            return EditorGUI.GetPropertyHeight(prop);
        }
    }
}