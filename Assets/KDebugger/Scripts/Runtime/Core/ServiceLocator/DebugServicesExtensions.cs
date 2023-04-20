using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace KDebugger.Core.ServiceLocator
{
    public static class DebugServicesExtensions
    {
        public static void ProcessServiceAttributes(this MonoBehaviour monoBehaviour)
        {
            ProcessServiceAttributesForFields(monoBehaviour);
        }

        private static void ProcessServiceAttributesForFields(MonoBehaviour monoBehaviour)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                       BindingFlags.CreateInstance | BindingFlags.Static | BindingFlags.GetField;
            
            var fields = monoBehaviour.GetType()
                .GetFields(flags)
                .Where(field => Attribute.IsDefined(field, typeof(ResolveAttribute)));

            foreach (var field in fields)
            {
                // var service = KDebug.Services.Resolve();
                
                // field.SetValue(monoBehaviour, );
            }
        }
    }
}