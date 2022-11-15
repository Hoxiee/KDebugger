using System;
using System.Reflection;
using KDebugger.Tabs.Commands.Helpers;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd.Base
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

        private KCmdEntry(string title, string group, int sortOrder) : this()
        {
            Title = title;
            Group = group.ToLower();
            SortOrder = sortOrder;
        }

        public KCmdEntry(string title, KMethod method, string group, int sortPriority) 
            : this(title, group, sortPriority)
        {
            Method = method;
        }

        public KCmdEntry(string title, KProperty property, string group, int sortPriority) 
            : this(title, group, sortPriority)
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
            var method = target.GetType().GetMethod(methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
        
            return new KCmdEntry(title, new KMethod(target, method), group, sortOrder);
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
            var property = target.GetType().GetProperty(propertyName, 
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
            
            return new KCmdEntry(title, new KProperty(target, property), group, sortOrder);
        }

        public static KCmdEntry FromField<T>(string title, Func<T> getter, Action<T> setter, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, KProperty.FromLambda(getter, setter), group, sortOrder);
        }

        public static KCmdEntry FromField(string title, object target, string fieldName, 
            string group = KTabCommandsConst.DefaultCmdCategory,
            int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            var field = target.GetType().GetField(fieldName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);

            return field == null
                ? default
                : new KCmdEntry(title, 
                    new KProperty(field.FieldType, () => field.GetValue(target), obj => field.SetValue(target, obj)),
                    group, sortOrder);
        }

        #endregion
    }
}