using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace KDebugger.Packages.Essentials.Tabs.Commands.Helpers
{
    public delegate void PropertyValueChangedHandler(KProperty property);

    public sealed class KProperty
    {
        public Type PropertyType { get; private set; }

        private readonly Func<object> _getter;
        private readonly Action<object> _setter;

        private readonly object _target;
        private readonly List<PropertyValueChangedHandler> _valueListeners = new List<PropertyValueChangedHandler>();
        
        public event PropertyValueChangedHandler ValueChanged
        {
            add
            {
                _valueListeners.Add(value);
                
                if (_valueListeners.Count == 1 && _target is INotifyPropertyChanged target)
                {
                    target.PropertyChanged += NotifyListeners;
                }
            }
            remove
            {
                if (_valueListeners.Remove(value) && _valueListeners.Count == 0 && _target is INotifyPropertyChanged target)
                {
                    target.PropertyChanged -= NotifyListeners;
                }
            }
        }

        public KProperty(Type type, Func<object> getter = null, Action<object> setter = null)
        {
            PropertyType = type;
            _getter = getter;
            _setter = setter;
        }

        public KProperty(object target, PropertyInfo property)
        {
            PropertyType = property.PropertyType;

            _target = target;

            var getter = property.GetGetMethod(true);
            if (getter != null)
            {
                _getter = () => getter.Invoke(target, null);
            }

            var setter = property.GetSetMethod(true);
            if (setter != null)
            {
                _setter = value => setter.Invoke(target, new[] { value });
            }
        } 

        public void SetValue(object value)
        {
            _setter?.Invoke(value);
        }

        public object GetValue()
        {
            return _getter?.Invoke();
        }

        private void NotifyListeners(object sender, PropertyChangedEventArgs args)
        {
            foreach (var handler in _valueListeners)
            {
                handler.Invoke(this);
            }
        }
        
        public static KProperty FromLambda<T>(Func<T> getter, Action<T> setter)
        {
            return new KProperty(typeof(T), () => getter.Invoke(), obj => setter.Invoke((T) obj));
        }
    }
}