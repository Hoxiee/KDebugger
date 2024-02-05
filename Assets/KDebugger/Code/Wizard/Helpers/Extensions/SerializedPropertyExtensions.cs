using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Helpers.Extensions
{
    public static class SerializedPropertyExtensions
    {
#if UNITY_2021_1_OR_NEWER
        private const string CREATE_FIELD_FROM_PROPERTY_NAME = "CreateOrUpdateFieldFromProperty";
        private static readonly object[] _createFieldFromPropertyParameters = new object[2];
#else
		private const string CREATE_FIELD_FROM_PROPERTY_NAME = "CreateFieldFromProperty";
		private static readonly object[] _createFieldFromPropertyParameters = new object[1];
#endif
        
        private static readonly MethodInfo _createFieldFromPropertyMethod;
        private static readonly PropertyField _createFieldFromPropertyInstance;

        static SerializedPropertyExtensions()
        {
            _createFieldFromPropertyMethod = typeof(PropertyField).GetMethod(CREATE_FIELD_FROM_PROPERTY_NAME, 
                BindingFlags.Instance | BindingFlags.NonPublic);
            _createFieldFromPropertyInstance = new PropertyField();
            
            
        }
        
        public static VisualElement CreateField(this SerializedProperty property)
        {
            _createFieldFromPropertyParameters[0] = property;
            
// #if UNITY_2021_1_OR_NEWER
//             _createFieldFromPropertyParameters[1] = property.managedReferenceValue;
// #endif

            var element = _createFieldFromPropertyMethod?
                .Invoke(_createFieldFromPropertyInstance, _createFieldFromPropertyParameters) as VisualElement;
            
            return element;
        }
        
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
    }
}