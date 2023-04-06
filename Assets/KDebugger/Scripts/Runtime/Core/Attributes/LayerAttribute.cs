using System;
using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public class LayerAttribute : PropertyAttribute
    {
    }
}