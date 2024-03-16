using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.Providers;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public abstract class VisualParameter : DebugBehaviour
    {
        protected PropertyProvider Property { get; private set; }
        
        protected TextMeshProUGUI Label => Components.Label;
        
        protected VisualParameterComponents Components;
        
        [PublicAPI]
        public abstract bool CanBind(Type type);
        
        protected override void Awaked()
        {
            Components = GetComponent<VisualParameterComponents>();
        }
        
        [PublicAPI]
        public void SetLabel(string text)
        {
            if (!Components) return;
            
            if (string.IsNullOrEmpty(text))
            {
                HideLabel();
            }
            
            Components.Label.SetText(text);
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
        public virtual void HideLabel()
        {
            if (!Components) return;
            
            Components.SetEnableLabel(false);
        }
    }
    
    public abstract class VisualParameter<T> : VisualParameter
    {
        [Title("Config")]
        [SerializeField] private bool _readOnly;
        [SerializeField] private bool _responsiveRect = true;
        [SerializeField] private bool _hideLabel;
        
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

            if (Components)
            {
                Components.SetEnableResponsiveRect(_responsiveRect);
            }
            
            EnableContent();

            if (_hideLabel)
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
            
            DoneSetup(property.PropertyType, default, setDefaultValue: false);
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
        public void Setup(Type specificType, string label = null, bool setDefaultValue = true)
        {
            if (IsSetup) return;
            
            base.Setup(label);
            
            DoneSetup(typeof(T), default, specificType, setDefaultValue: setDefaultValue);
        }

        [PublicAPI]
        public void Setup(PropertyProvider property, bool ignorePropertySetter = true, string label = null, bool setDefaultValue = true)
        {
            if (IsSetup) return;
            
            base.Setup(property, label);
            
            IgnorePropertySetter = ignorePropertySetter;

            // Property.ValueChanged += OnPropertyValueChanged;

            var sameType = property.PropertyType == typeof(T);

            DoneSetup(typeof(T), (T)(sameType
                ? property.GetValue()
                : Convert.ChangeType(property.GetValue(), typeof(T))), 
                sameType ? null : property.PropertyType, 
                setDefaultValue: setDefaultValue);
        }

        [PublicAPI]
        public void SetValue(T newValue)
        {
            OnSetValue(newValue);
            
            ValueChanged?.Invoke(newValue);
        }
        
        [PublicAPI]
        public void SetValueSilent(T newValue)
        {
            OnSetValue(newValue);
        }
        
        [PublicAPI]
        [MethodImpl(256)]
        public void SetDefaultValue()
        {
            SetValue(DefaultValue);
        }

        [PublicAPI]
        [MethodImpl(256)]
        public void SetDefaultValueSilent()
        {
            SetValueSilent(DefaultValue);
        }

        [PublicAPI]
        public void RefreshFromSetter()
        {
            if (Property == null) return;
            
            // TODO: Not tested
            OnSetValue((T)Property.GetValue());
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
            if (!Components) return;
            
            Components.SetEnableContent();
        }

        protected virtual void EnableFallbackContent(string message = null)
        {
            if (!Components) return;
            
            Components.SetEnableFallbackContent(message: message);
        }
        
        protected virtual void OnSetValue(T newValue)
        {
            if (Property != null && !IgnorePropertySetter)
            {
                Property.SetValue(Property.PropertyType == typeof(T)
                    ? newValue 
                    : Convert.ChangeType(newValue, Property.PropertyType));
            }
            
            Value = newValue;
            
            OnVisualize(Value);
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
                OnVisualize(Value);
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