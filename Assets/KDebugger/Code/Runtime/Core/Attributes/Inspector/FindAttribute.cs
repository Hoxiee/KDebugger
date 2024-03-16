using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    internal sealed class FindAttribute : PropertyAttribute
    {
        public readonly string Name;

        public FindAttribute()
        {
        }
        
        public FindAttribute(string name)
        {
            Name = name;
        }
    }
}