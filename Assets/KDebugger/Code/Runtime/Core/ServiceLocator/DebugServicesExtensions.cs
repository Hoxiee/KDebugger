using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace KDebugger.Core.ServiceLocator
{
    internal static class DebugServicesExtensions
    {
        public static void EnsureServicesWithAttributes(this object obj)
        {
            ProcessServiceAttributesForFields(obj);
        }

        private static void ProcessServiceAttributesForFields(object obj)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                       BindingFlags.CreateInstance | BindingFlags.Static | BindingFlags.GetField;

            var fields = obj.GetType()
                .GetFields(flags)
                .Where(field => Attribute.IsDefined(field, typeof(ResolveAttribute)));

            foreach (var field in fields)
            {
                var attribute = (ResolveAttribute)Attribute.GetCustomAttribute(field, typeof(ResolveAttribute));
                
                if (attribute.Cache && field.GetValue(obj) != null) continue;
                
                var service = KDebug.Services.Resolve(field.FieldType, true);
                
                if (service == default)
                {
                    if (!field.FieldType.IsInstanceOfType(typeof(Component))) return;
                    if (!field.FieldType.IsInterface) return;
                    
                    if (obj is Component component)
                    {
                        Component result;
                        
                        switch (attribute.GetFromIfFailed)
                        {
                            case GetFrom.Self:
                                result = component.GetComponent(field.FieldType);
                                break;
                            case GetFrom.Parent:
                                result = component.GetComponentInParent(field.FieldType);
                                break;
                            case GetFrom.Children:
                                result = component.GetComponentInChildren(field.FieldType);
                                break;
                            default: return;
                        }
                        
                        if (result)
                        {
                            service = (IDebugService)result;
                        }
                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        return;
                    }
                }
                
                field.SetValue(obj, service);
            }
        }
    }
}