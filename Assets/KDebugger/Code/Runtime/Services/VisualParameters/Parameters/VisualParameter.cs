using System;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Utility;
using KDebugger.Workflow;
using NiGames.Essentials;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public abstract class VisualParameter : DebugBehaviourUI
    {
        [Title("Config")]
        [SerializeField] protected VisualParameterComponents _components;
        [SerializeField] protected bool _hideLabel;
        
        public PropertyProvider Property { get; private set; }
        
        protected TextMeshProUGUI Label => _components.Label;
        
        [PublicAPI]
        public abstract bool CanBind(Type type);
        
        [PublicAPI]
        public void SetLabel(string text)
        {
            if (!_components) return;
            
            _components.SetLabelText(text);
        }

        [PublicAPI]
        public void BindProperty(PropertyProvider property)
        {
            Property = property;
        }

        [PublicAPI]
        public virtual void Setup(string label = null)
        {
            SetLabel(label);
        }

        [PublicAPI]
        public virtual void Setup(PropertyProvider property, string label = null)
        {
            BindProperty(property);
            SetLabel(label);
        }

        [PublicAPI]
        public virtual void SetValue(object value)
        {
            Property?.SetValue(value);
        }

        [PublicAPI]
        public virtual object GetValue()
        {
            return Property?.GetValue();
        }

        [PublicAPI]
        public virtual void HideLabel()
        {
            if (!_components) return;
            
            _components.SetEnableLabel(false);
        }
    }
    
    public abstract class VisualParameter<T> : VisualParameter
    {
        [SerializeField] private bool _readOnly;
        [SerializeField] private bool _responsiveRect = true;
        
        public bool IsSetup { get; private set; }
        public Type Type { get; protected set; }
        public T DefaultValue { get; protected set; }
        public T Value { get; protected set; }
        
        public event Action<T> ValueChanged;
        
        protected bool IgnorePropertySetter { get; private set; }

        public bool IsReadOnly => _readOnly;
        
        protected override void Awaked()
        {
            base.Awaked();

            if (_components)
            {
                _components.SetEnableResponsiveRect(_responsiveRect);
            }
            
            EnableContent();

            if (_hideLabel || (_components && _components.Label && string.IsNullOrEmpty(_components.Label.text)))
            {
                HideLabel();
            }
        }
        
        protected override void Destroyed()
        {
            if (Property != null)
            {
                Property.ValueChanged -= OnPropertyValueChanged;
            }
        }
        
        public override void Setup(PropertyProvider property, string label = null)
        {
            if (IsSetup) return;
            
            base.Setup(property, label);
            
            var value = ConvertUtility.ChangeType<T>(property.GetValue()) ?? (T)property.GetValue();
            
            DoneSetup(property.PropertyType, value, setDefaultValue: false);
        }
        
        public override void Setup(string label = null)
        {
            if (IsSetup) return;
            
            base.Setup(label);
            
            DoneSetup(typeof(T), default);
        }
        
        [PublicAPI]
        public void Setup(T defaultValue, Type specificType = null, string label = null, bool setDefaultValue = true)
        {
            if (IsSetup) return;
            
            base.Setup(label);
            
            DoneSetup(typeof(T), defaultValue, specificType, setDefaultValue: setDefaultValue);
        }
        
        [PublicAPI]
        public void Setup(Type specificType, string label = null)
        {
            if (IsSetup) return;
            
            base.Setup(label);
            
            DoneSetup(typeof(T), default, specificType, setDefaultValue: false);
        }

        [PublicAPI]
        public void Setup(PropertyProvider property, bool ignorePropertySetter = true, string label = null, 
            bool setDefaultValue = true)
        {
            if (IsSetup) return;
            
            base.Setup(property, label);
            
            IgnorePropertySetter = ignorePropertySetter;

            // Property.ValueChanged += OnPropertyValueChanged;

            var propertyValue = property.GetValue();
            var value = ConvertUtility.ChangeType<T>(propertyValue) ?? (T)propertyValue;

            DoneSetup(typeof(T), 
                value,
                property.PropertyType == typeof(T) ? null : property.PropertyType, 
                setDefaultValue: setDefaultValue);
        }

        public override void SetValue(object value)
        {
            SetValue(ConvertUtility.ChangeType<T>(value));
        }

        public override object GetValue()
        {
            return Value;
        }

        [PublicAPI]
        public virtual void SetValue(T newValue, bool withoutVisualization = false)
        {
            OnSetValue(newValue, withoutVisualization);
            
            ValueChanged?.Invoke(newValue);
        }
        
        [PublicAPI]
        public virtual void SetValueSilent(T newValue, bool withoutVisualization = false)
        {
            OnSetValue(newValue, withoutVisualization);
        }
        
        [PublicAPI]
        public void SetDefaultValue(bool withoutVisualization = false)
        {
            SetValue(DefaultValue, withoutVisualization);
        }

        [PublicAPI]
        public void SetDefaultValueSilent(bool withoutVisualization = false)
        {
            SetValueSilent(DefaultValue, withoutVisualization);
        }

        [PublicAPI]
        public void RefreshFromGetter()
        {
            if (Property == null) return;
            
            OnVisualize((T)Property.GetValue());
        }

        [PublicAPI]
        public void MakeReadOnly()
        {
            if (IsReadOnly) return;
            
            OnReadOnly();
            
            OnVisualize(Value);

            _readOnly = true;
        }

        [PublicAPI]
        public void MakeEditable()
        {
            if (!IsReadOnly) return;
            
            OnEditable();
            
            OnVisualize(Value);
            
            _readOnly = false;
        }

        protected virtual void EnableContent()
        {
            if (!_components) return;
            
            _components.SetEnableContent();
        }

        protected virtual void EnableFallbackContent(string message = null)
        {
            if (!_components) return;
            
            _components.SetEnableFallbackContent(message: message);
        }
        
        protected virtual void OnSetValue(T newValue, bool withoutVisualization = false)
        {
            if (Property != null && !IgnorePropertySetter)
            {
                Property.SetValue(Property.PropertyType == typeof(T)
                    ? newValue 
                    : Convert.ChangeType(newValue, Property.PropertyType));
            }
            
            Value = newValue;

            if (!withoutVisualization)
            {
                OnVisualize(Value);
            }
        }
        
        protected virtual void OnReadOnly() {}
        protected virtual void OnEditable() {}
        
        private void DoneSetup(Type type, T defaultValue, Type specificType = null, bool setDefaultValue = true)
        {
            Type = type;
            DefaultValue = defaultValue;
            
            OnSetup(specificType ?? Type);
            
            if (setDefaultValue)
            {
                SetValueSilent(DefaultValue);
            }
            else
            {
                OnVisualize(Value ?? DefaultValue);
            }

            if (IsReadOnly)
            {
                OnReadOnly();
            }
            else
            {
                OnEditable();
            }
            
            IsSetup = true;
        }
        
        private void OnPropertyValueChanged(PropertyProvider property)
        {
            SetValueSilent((T) property.GetValue());
        }
        
        protected abstract void OnSetup(Type specificType);
        protected abstract void OnVisualize(T value);
    }
}