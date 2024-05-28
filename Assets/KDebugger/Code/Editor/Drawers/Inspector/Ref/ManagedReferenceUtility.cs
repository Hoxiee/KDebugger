#if UNITY_2019_3_OR_NEWER
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.Drawers
{
    public static class ManagedReferenceUtility
    {
        public static object SetManagedReference(this SerializedProperty property, Type type)
        {
            object result = null;

#if UNITY_2021_3_OR_NEWER
            // NOTE: managedReferenceValue getter is available only in Unity 2021.3 or later.
            if (property.managedReferenceValue != null)
            {
                if (type != null)
                {
                    // Restore an previous values from json.
                    var json = JsonUtility.ToJson(property.managedReferenceValue);
                    result = JsonUtility.FromJson(json, type);
                }
            }
#endif

            if (result == null)
            {
                if (type != null)
                {
                    var ctor = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                        .FirstOrDefault(t => !t.GetParameters().Any());
                    
                    result = ctor != null ? ctor.Invoke(null) : null;
                }
            }

            property.managedReferenceValue = result;
            
            return result;
        }

        public static Type GetType(string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
            {
                return null;
            }
            
            var splitIndex = typeName.IndexOf(' ');
            var assembly = Assembly.Load(typeName.Substring(0, splitIndex));
            
            return assembly.GetType(typeName.Substring(splitIndex + 1));
        }
    }
}
#endif