using System;
using System.Diagnostics;

namespace KDebugger.Plugins.TriInspector.Attributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public class TableListAttribute : ListDrawerSettingsAttribute
    {
    }
}