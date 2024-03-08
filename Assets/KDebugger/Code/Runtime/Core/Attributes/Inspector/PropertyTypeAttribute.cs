using System;
using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    internal sealed class PropertyTypeAttribute : PropertyAttribute
    {
        public readonly Type Type;
        
        public PropertyTypeAttribute(Type type)
        {
            Type = type;
        }
    }
}