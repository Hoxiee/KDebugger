using System;

namespace KDebugger.Packages.KDebugger.Tabs.SystemData
{
    public readonly struct KInfoEntry
    {
        public readonly string Title;

        private readonly Func<object> _getter;
        
        public object Value => _getter.Invoke();

        public KInfoEntry(string title, Func<object> getter)
        {
            Title = title;
            _getter = getter;
        }

        public KInfoEntry(string title, object value)
        {
            Title = title;
            _getter = () => value;
        }
            
        public KInfoEntry(Func<object> getter)
        {
            Title = default;
            _getter = getter;
        }

        public KInfoEntry(object value)
        {
            Title = default;
            _getter = () => value;
        }

        #region Static
        
        public static KInfoEntry Space()
        {
            return new KInfoEntry("");
        }

        public static KInfoEntry Label(Func<object> getter)
        {
            return new KInfoEntry(getter);
        }

        public static KInfoEntry Label(object getter)
        {
            return new KInfoEntry(getter);
        }

        public static KInfoEntry Field(string title, Func<object> getter)
        {
            return new KInfoEntry(title, getter);
        }

        public static KInfoEntry Field(string title, object value)
        {
            return new KInfoEntry(title, value);
        }

        #endregion
    }
}