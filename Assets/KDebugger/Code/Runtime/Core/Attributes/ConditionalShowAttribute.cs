using System;
using System.Diagnostics;
using PropertyAttribute = UnityEngine.PropertyAttribute;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct, Inherited = true)]
    internal sealed class ConditionShowAttribute : PropertyAttribute
    {
        public readonly string Condition;
        public readonly bool ShowInInspector = false;

        public ConditionShowAttribute(string condition)
        {
            Condition = condition;
            ShowInInspector = true;
        }

        public ConditionShowAttribute(string condition, bool showInInspector)
        {
            Condition = condition;
            ShowInInspector = !showInInspector;
        }
    }
}