using System;
using JetBrains.Annotations;
using KDebugger.Core.Providers;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Responsive;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.VisualParameters.Markers;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters.Base
{
    [DisallowMultipleComponent]
    public abstract class VisualParameterBase : DebugBehaviour
    {
        protected TextMeshProUGUI Label { get; private set; }
        
        protected bool HasLabel => Label;
        
        [PublicAPI]
        public abstract bool CanBind(Type type);
        
        protected override void Awaked()
        {
            var labelMarker = GetComponentInChildren<ParameterLabelMarker>();
            if (labelMarker)
            {
                Label = labelMarker.GetComponent<TextMeshProUGUI>();
            }
        }
        
        [PublicAPI]
        public void SetLabel(string text)
        {
            if (HasLabel && !string.IsNullOrEmpty(text))
            {
                Label.text = text;
            }
        }
    }
    
    [DeclareFoldoutGroup("Config")]
    public abstract class VisualParameterBase<T> : VisualParameterBase
    {
        [Group("Config")]
        [SerializeField] private bool _readOnly;
        
        [Group("Config")]
        [SerializeField] private bool _responsiveRect = true;
        
        [Group("Config")]
        [SerializeField] private bool _hideLabel;
        
        [PublicAPI] public bool IsSetup { get; private set; }
        [PublicAPI] public Type Type { get; protected set; }
        [PublicAPI] public T DefaultValue { get; protected set; }
        [PublicAPI] public T Value { get; protected set; }
        
        public event Action<T> ValueChanged;
        
        protected PropertyProvider Property { get; private set; }
        protected bool IgnorePropertySetter { get; private set; }
        
        private TextMeshProUGUI _fallbackMessage;
        
        private RectTransform _content;
        private RectTransform _fallbackContent;
        private ResponsiveRectTransform _responsiveRectTransform;
        
        [PublicAPI] public bool IsReadOnly => _readOnly;
        
        protected override void Awaked()
        {
            base.Awaked();
            
            _responsiveRectTransform = GetComponentInChildren<ParameterResponsiveRectTransformMarker>(true)
                .GetComponent<ResponsiveRectTransform>();
            if (_responsiveRectTransform)
            {
                _responsiveRectTransform.gameObject.SetActive(_responsiveRect);
            }

            var fallbackContentMarker = GetComponentInChildren<ParameterFallbackContentMarker>(true);
            if (fallbackContentMarker)
            {
                _fallbackContent = fallbackContentMarker.transform as RectTransform;
            }

            var fallbackMessageMarker = GetComponentInChildren<ParameterFallbackMessageMarker>(true);
            if (fallbackMessageMarker)
            {
                _fallbackMessage = fallbackMessageMarker.GetComponent<TextMeshProUGUI>();
            }

            var contentMarker = GetComponentInChildren<ParameterContentMarker>(true);
            if (contentMarker)
            {
                _content = contentMarker.transform as RectTransform;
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
        
        [PublicAPI]
        public void Setup(string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            DoneSetup(typeof(T), default);
        }
        
        [PublicAPI]
        public void Setup(T defaultValue, Type specificType = null, string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            DoneSetup(typeof(T), defaultValue, specificType);
        }
        
        [PublicAPI]
        public void Setup(Type specificType, string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            DoneSetup(typeof(T), default, specificType);
        }

        [PublicAPI]
        public void Setup(PropertyProvider property, bool ignorePropertySetter = true, string label = null)
        {
            if (IsSetup) return;

            SetLabel(label);

            Property = property;
            IgnorePropertySetter = ignorePropertySetter;

            // Property.ValueChanged += OnPropertyValueChanged;

            var sameType = property.PropertyType == typeof(T);

            DoneSetup(typeof(T), (T)(sameType
                ? property.GetValue()
                : Convert.ChangeType(property.GetValue(), typeof(T))), sameType ? null : property.PropertyType);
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
        public void SetDefaultValue()
        {
            SetValue(DefaultValue);
        }

        [PublicAPI]
        public void SetDefaultValueSilent()
        {
            SetValueSilent(DefaultValue);
        }

        [PublicAPI]
        public void RefreshFromSetter()
        {
            if (Property == null) return;
            
            // TODO: Not testing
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

        [PublicAPI]
        public void HideLabel()
        {
            _responsiveRectTransform.gameObject.SetActive(false);
            
            _content.SetAnchor(AnchorPresets.StretchAll);
        }

        protected virtual void EnableContent()
        {
            if (_content)
            {
                _content.gameObject.SetActive(true);
            }
            
            if (_fallbackContent)
            {
                _fallbackContent.gameObject.SetActive(false);
            }
        }

        protected virtual void EnableFallbackContent(string message = null)
        {
            if (_content)
            {
                _content.gameObject.SetActive(false);
            }
            
            if (_fallbackContent)
            {
                _fallbackContent.gameObject.SetActive(true);
            }
            
            if (_fallbackMessage)
            {
                _fallbackMessage.SetText(message ?? string.Empty);
            }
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
        
        protected abstract void OnSetup(Type specificType);
        protected abstract void OnVisualize(T value);
        
        protected virtual void OnReadOnly() {}
        protected virtual void OnEditable() {}
        
        private void DoneSetup(Type type, T defaultValue, Type specificType = null)
        {
            Type = type;
            DefaultValue = defaultValue;
            
            OnSetup(specificType ?? Type);
            
            SetValueSilent(DefaultValue);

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
    }
}