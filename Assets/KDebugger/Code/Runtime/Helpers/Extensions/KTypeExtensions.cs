using System;
using System.Linq;
using System.Reflection;

namespace KDebugger.Extensions
{
    public static class KTypeExtensions
    {
        public static T To<T>(this object obj)
        {
            var type = obj.GetType();
            
            if (type == typeof(T))
            {
                return (T)obj;
            }

            if (obj is IConvertible)
            {
                return (T)Convert.ChangeType(obj, typeof(T));
            }
            
            var method = type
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