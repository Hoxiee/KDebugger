using System;
using System.Reflection;

namespace Kato.KDebugger.Tabs.Commands
{
    public readonly struct KCmdEntry
    {
        public readonly string Title;
        public readonly string Category;
        public readonly int SortPriority;

        public readonly KMethod Method;
        public readonly KProperty Property;

        public bool IsMethod => Method != null;
        public bool IsProperty => Property != null;

        private KCmdEntry(string title, string category, int sortPriority) : this()
        {
            Title = title;
            Category = category.ToLower();
            SortPriority = sortPriority;
        }

        public KCmdEntry(string title, KMethod method, string category, int sortPriority) 
            : this(title, category, sortPriority)
        {
            Method = method;
        }

        public KCmdEntry(string title, KProperty property, string category, int sortPriority) 
            : this(title, category, sortPriority)
        {
            Property = property;
        }

        #region Static

        public static KCmdEntry FromMethod(string title, Action action, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, action, category, sortOrder);
        }

        public static KCmdEntry FromMethod(string title, KMethod method, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, method, category, sortOrder);
        }

        public static KCmdEntry FromMethod(string title, object target, MethodInfo method, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, new KMethod(target, method), category, sortOrder);
        }

        public static KCmdEntry FromMethod(string title, object target, string methodName, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            var method = target.GetType().GetMethod(methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
        
            return new KCmdEntry(title, new KMethod(target, method), category, sortOrder);
        }

        public static KCmdEntry FromProperty(string title, KProperty property, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, property, category, sortOrder);
        }

        public static KCmdEntry FromProperty<T>(string title, Func<T> getter, Action<T> setter, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, KProperty.FromLambda(getter, setter), category, sortOrder);
        }

        public static KCmdEntry FromProperty(string title, object target, string propertyName, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            var property = target.GetType().GetProperty(propertyName, 
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
            
            return new KCmdEntry(title, new KProperty(target, property), category, sortOrder);
        }

        public static KCmdEntry FromField<T>(string title, Func<T> getter, Action<T> setter, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            return new KCmdEntry(title, KProperty.FromLambda(getter, setter), category, sortOrder);
        }

        public static KCmdEntry FromField(string title, object target, string fieldName, 
            string category = KTabCommandsConst.DefaultCmdCategory, int sortOrder = KTabCommandsConst.DefaultCmdSortOrder)
        {
            var field = target.GetType().GetField(fieldName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);

            return field == null
                ? default
                : new KCmdEntry(title, 
                    new KProperty(field.FieldType, () => field.GetValue(target), obj => field.SetValue(target, obj)),
                    category, sortOrder);
        }

        #endregion
    }
}