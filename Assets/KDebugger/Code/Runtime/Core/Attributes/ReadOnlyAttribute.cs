using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    internal sealed class ReadOnlyAttribute : PropertyAttribute
    {
        
    }
}