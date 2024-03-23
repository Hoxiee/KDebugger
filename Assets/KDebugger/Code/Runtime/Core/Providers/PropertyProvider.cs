using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace KDebugger.Core.Providers
{
    public delegate void PropertyValueChangedHandler(PropertyProvider property);

    public sealed class PropertyProvider
    {
        public Type PropertyType { get; private set; }

        private readonly Func<object> _getter;
        private readonly Action<object> _setter;

        private readonly Attribute[] _attributes;
        
        private readonly object _target;
        private readonly List<PropertyValueChangedHandler> _listeners = new List<PropertyValueChangedHandler>();
        
        public event PropertyValueChangedHandler ValueChanged
        {
            add
            {
                _listeners.Add(value);
                
                if (_listeners.Count == 1 && _target is INotifyPropertyChanged target)
                {
                    target.PropertyChanged += NotifyListeners;
                }
            }
            remove
            {
                if (_listeners.Remove(value) && _listeners.Count == 0 && _target is INotifyPropertyChanged target)
                {
                    target.PropertyChanged -= NotifyListeners;
                }
            }
        }

        public PropertyProvider(Type type, Func<object> getter = null, Action<object> setter = null)
        {
            PropertyType = type;
            
            _getter = getter;
            _setter = setter;
        }

        public PropertyProvider(object target, PropertyInfo property)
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

            var attributes = property.GetCustomAttributes();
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
            foreach (var handler in _listeners)
            {
                handler.Invoke(this);
            }
        }
        
        public static PropertyProvider FromLambda<T>(Func<T> getter, Action<T> setter)
        {
            return new PropertyProvider(typeof(T), 
                () => getter.Invoke(), 
                obj => setter.Invoke((T) obj));
        }
        
        public static PropertyProvider FromField(object target, string memberName)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
            
            var property = target.GetType().GetProperty(memberName, flags);
            if (property != null)
            {
                return new PropertyProvider(target, property);
            }

            var field = target.GetType().GetField(memberName, flags);
            if (field != null)
            {
                return new PropertyProvider(field.FieldType,
                    () => field.GetValue(target),
                    v => field.SetValue(target, v));
            }

            return null;
        }
    }
}