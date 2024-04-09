using System;
using System.Diagnostics;

// TODO: Not implemented

namespace KDebugger.Services.Styling
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [Conditional("UNITY_EDITOR")]
    public sealed class ThemeEntrySelectorAttribute : Attribute
    {
        public string ThemeDatabaseName { get; }

        public ThemeEntrySelectorAttribute()
        {
        }
        
        public ThemeEntrySelectorAttribute(string themeDatabaseName)
        {
            ThemeDatabaseName = themeDatabaseName;
        }
    }
}