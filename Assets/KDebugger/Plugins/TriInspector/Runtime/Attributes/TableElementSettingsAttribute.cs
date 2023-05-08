using System;
using System.Diagnostics;

namespace KDebugger.Plugins.TriInspector
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public class TableElementSettingsAttribute : Attribute
    {
        public float MinSize { get; set; }
        public float MaxSize { get; set; }
    }
}