using System;
using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public class InterfaceSelectionAttribute : PropertyAttribute
    {
        public readonly Type InterfaceType;
        public readonly bool OnlyIfDefaultConstructor;
        
        public InterfaceSelectionAttribute(Type type, bool onlyIfDefaultConstructor = true)
        {
            InterfaceType = type;
            OnlyIfDefaultConstructor = onlyIfDefaultConstructor;
        }
    }
}