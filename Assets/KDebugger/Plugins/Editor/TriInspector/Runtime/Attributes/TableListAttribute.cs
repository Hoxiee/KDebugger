using System;
using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Plugins.TriInspector
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public class TableListAttribute : ListDrawerSettingsAttribute
    {
        public bool AllowToggleVisibility { get; set; } = true;
        public TextAlignment HeaderAlignment { get; set; } = TextAlignment.Center;
    }
}