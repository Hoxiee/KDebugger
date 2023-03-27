using System;

namespace KDebugger.Packages.Essentials.Tabs.Commands
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class KCommandAttribute : Attribute
    {
        public string Title { get; }
        public string Category { get; }
        public int SortOrder { get; }

        public KCommandAttribute(string title,
            string category = KTabCommandsConst.DEFAULT_CMD_CATEGORY,
            int sortOrder = KTabCommandsConst.DEFAULT_CMD_SORT_ORDER)
        {
            Title = title;
            Category = category;
            SortOrder = sortOrder;
        }
    }
}