using System.Collections;
using System.Linq;
using KDebugger.Core;
using KDebugger.Editor.Helpers.Utilities;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(DropdownAttribute))]
    public class DictionaryDrawer : PropertyDrawer
    {
        private DropdownList<object> _values;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var result = SetupValues(property);
            
            if (!result.Success)
            {
                return new Label(result.ErrorMessage);
            }
            
            var field = new DropdownField(_values.Keys.ToList(), _values.Values.ToList()
                .FindIndex(v => v.ToString() == property.boxedValue.ToString()))
            {
                label = property.displayName
            };
            
            field.RegisterValueChangedCallback(evt =>
            {
                property.boxedValue = _values[evt.newValue];
                property.serializedObject.ApplyModifiedProperties();
            });
            
            return field;
        }
        
        private (bool Success, string ErrorMessage) SetupValues(SerializedProperty property)
        {
            var attr = (DropdownAttribute)attribute;
            var obj = property.serializedObject.targetObject;
            
            var prop = ReflectionUtility.FindProperty(attr.CollectionName, obj);
            
            if (prop == null)
            {
                return (false, "Property not found.");
            }
            
            var val = prop.GetValue(obj);
            
            if (val is IDictionary dict)
            {
                _values = new DropdownList<object>();
                
                var keys = new string[dict.Count];
                var values = new object[dict.Count];

                var counter = 0;
                foreach (var k in dict.Keys)
                {
                    keys[counter++] = k.ToString();
                }

                counter = 0;
                foreach (var v in dict.Values)
                {
                    values[counter++] = v;
                }
                
                for (var i = 0; i < keys.Length; i++)
                {
                    _values.Add(keys[i], values[i]);
                }
            }
            
            return _values == null 
                ? (false, "Has not values.") 
                : (true, null);
        }
    }
}