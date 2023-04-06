using System;

namespace KDebugger.Plugins.TriInspector.Attributes
{
    [AttributeUsage((AttributeTargets.Field | AttributeTargets.Property))]
    public class RequiredAttribute : Attribute
    {
        public string Message { get; set; }
    }
}