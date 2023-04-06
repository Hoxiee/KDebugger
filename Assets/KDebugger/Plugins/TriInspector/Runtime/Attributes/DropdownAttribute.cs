using System;
using System.Diagnostics;

namespace KDebugger.Plugins.TriInspector.Attributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public class DropdownAttribute : Attribute
    {
        public string Values { get; }

        public DropdownAttribute(string values)
        {
            Values = values;
        }
    }
}