using System;
using UnityEngine;

namespace KDebugger.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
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