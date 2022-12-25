using System;
using System.Reflection;
using KDebugger.Tabs.Commands.Helpers;

namespace KDebugger.Tabs.Commands.View.Commands
{
    public readonly struct KCmdEntry
    {
        public readonly string Title;
        public readonly string Group;
        public readonly int SortOrder;
        
        public readonly KMethod Method;
        public readonly KProperty Property;
        
        public bool IsMethod => Method != null;
        public bool IsProperty => Property != null;
        
        private const BindingFlags DefaultBindingFlags = 
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        
        private KCmdEntry(string title, string group, int sortOrder) : this()
        {
            Title = title;
            Group = group.ToLower();
            SortOrder = sortOrder;
        }

        private KCmdEntry(string title, KMethod method, string group, int sortOrder) 
            : this(title, group, sortOrder)
        {
            Method = method;
        }

        private KCmdEntry(string title, KProperty property, string group, int sortOrder) 
            : this(title, group, sortOrder)
        {
            Property = property;
        }
        
        #region Static
        
        public static KCmdEntry FromMethod(string title, Action action, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, action, group, sortOrder);
        }
        
        public static KCmdEntry FromMethod(string title, KMethod method, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, method, group, sortOrder);
        }
        
        public static KCmdEntry FromMethod(string title, object target, MethodInfo method, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, new KMethod(target, method), group, sortOrder);
        }
        
        public static KCmdEntry FromMethod(string title, object target, string methodName, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            var method = target.GetType().GetMethod(methodName, DefaultBindingFlags);
            
            return method != null 
                ? new KCmdEntry(title, new KMethod(target, method), group, sortOrder) 
                : new KCmdEntry($"<s>{title}</s>", new KMethod(null, null), group, sortOrder);
        }
        
        public static KCmdEntry FromProperty(string title, KProperty property, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, property, group, sortOrder);
        }

        public static KCmdEntry FromProperty<T>(string title, Func<T> getter, Action<T> setter, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, KProperty.FromLambda(getter, setter), group, sortOrder);
        }

        public static KCmdEntry FromProperty(string title, object target, string propertyName, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            var property = target.GetType().GetProperty(propertyName, DefaultBindingFlags);
            if (property != null)
            {
                return new KCmdEntry(title, new KProperty(target, property), group, sortOrder);
            }
            
            var field = target.GetType().GetField(propertyName, DefaultBindingFlags);
            if (field != null)
            {
                return new KCmdEntry(title, new KProperty(field.FieldType, 
                    () => field.GetValue(target), 
                    v => field.SetValue(target, v)), group, sortOrder);
            }
            
            return new KCmdEntry($"<s>{title}</s>", new KMethod(null, null), group, sortOrder);
        }

        #endregion
    }
}