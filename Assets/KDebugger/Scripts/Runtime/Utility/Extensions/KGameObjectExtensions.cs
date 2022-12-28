using System;
using UnityEngine;

namespace KDebugger.Utility.Extensions
{
    public static class KGameObjectExtensions
    {
        public static bool HasComponent(this GameObject gameObject, Type type)
        {
            return gameObject.GetComponent(type) != null;
        }
        
        public static bool HasComponent<T>(this GameObject gameObject)
        {
            return gameObject.GetComponent<T>() != null;
        }
        
        public static Component GetOrAddComponent(this GameObject gameObject, Type type)
        {
            var component = gameObject.GetComponent(type);
            
            if (!component)
            {
                component = gameObject.AddComponent(type);
            }
            
            return component;
        }
        
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            var component = gameObject.GetComponent<T>();
            
            if (!component)
            {
                component = gameObject.AddComponent<T>();
            }
            
            return component;
        }
    }
}