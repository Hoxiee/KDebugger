using System;
using System.Linq;
using System.Reflection;

namespace KDebugger.Utilities
{
    public static class ConvertUtility
    {
        public static T ChangeType<T>(object obj)
        {
            if (obj == null)
            {
                return default;
            }

            if (obj is T objT)
            {
                return objT;
            }

            if (obj is IConvertible)
            {
                return (T)Convert.ChangeType(obj, typeof(T));
            }
            
            var objType = obj.GetType();
            
            var method = objType
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(t => (t.Name == "op_Implicit" || t.Name == "op_Explicit") && t.ReturnType == typeof(T));
            
            if (method != null)
            {
                return (T)method.Invoke(null, new[] { obj });
            }
            
            return default;
        }
    }
}