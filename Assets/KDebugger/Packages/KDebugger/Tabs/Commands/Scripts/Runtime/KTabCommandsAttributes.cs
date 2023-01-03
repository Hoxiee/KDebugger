using System;

namespace KDebugger.Packages.KDebugger.Tabs.Commands
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class KCommandAttribute : Attribute
    {
        public string Title { get; }
        public string Category { get; }
        public int SortOrder { get; }

        public KCommandAttribute(string title,
            string category = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            Title = title;
            Category = category;
            SortOrder = sortOrder;
        }
    }
}