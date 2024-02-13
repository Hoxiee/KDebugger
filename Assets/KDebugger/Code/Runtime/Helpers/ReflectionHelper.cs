using System.Reflection;
using UnityEngine;

namespace KDebugger
{
    public static class ReflectionHelper
    {
        public static void SetValueToField<T>(T obj, string name, object value, 
            BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic)
        {
            var field = typeof(T).GetField(name, bindingFlags);

            if (field == null)
            {
                Debug.LogError($"Field with name `{name}` of an object of type `{typeof(T)}` was not found.");
                    
                return;
            }
                
            field.SetValue(obj, value);
        }
        
        public static FieldInfo GetField<T>(T obj, string name, 
            BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic)
        {
            var field = typeof(T).GetField(name, bindingFlags);
            
            if (field == null)
            {
                Debug.LogError($"Field with name `{name}` of an object of type `{typeof(T)}` was not found.");
                    
                return null;
            }

            return field;
        }
        
        public static PropertyInfo GetProperty<T>(T obj, string name, 
            BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic)
        {
            var prop = typeof(T).GetProperty(name, bindingFlags);
            
            if (prop == null)
            {
                Debug.LogError($"Field with name `{name}` of an object of type `{typeof(T)}` was not found.");
                    
                return null;
            }

            return prop;
        }
    }
}