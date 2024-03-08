using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    internal sealed class DropdownAttribute : PropertyAttribute
    {
        public readonly string CollectionName;
        
        public DropdownAttribute(string collectionName)
        {
            CollectionName = collectionName;
        }
    }
    
    [Serializable]
    internal class DropdownList<T> : Dictionary<string, T>
    {
    }
}