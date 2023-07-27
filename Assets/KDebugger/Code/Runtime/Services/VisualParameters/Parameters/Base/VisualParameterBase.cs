using System;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Responsive;
using KDebugger.Plugins.TriInspector;
using KDebugger.Providers;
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
        
        public abstract bool CanBind(Type type);

        protected override void Awaked()
        {
            var labelMarker = GetComponentInChildren<ParameterLabelMarker>();
            if (labelMarker)
            {
                Label = labelMarker.GetComponent<TextMeshProUGUI>();
            }
        }
        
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
        
        public bool IsSetup { get; private set; }
        
        public Type Type { get; protected set; }
        public T DefaultValue { get; protected set; }
        public T Value { get; protected set; }

        public event Action<T> ValueChanged;
        
        protected PropertyProvider Property { get; private set; }

        private TextMeshProUGUI _fallbackMessage;
        
        private RectTransform _content;
        private RectTransform _fallbackContent;
        private ResponsiveRectTransform _responsiveRectTransform;

        public bool IsReadOnly => _readOnly;
        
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
        
        public void Setup(string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            DoneSetup(typeof(T), default);
        }
        
        public void Setup(T defaultValue, Type specificType = null, string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            DoneSetup(typeof(T), defaultValue, specificType);
        }
        
        public void Setup(Type specificType, string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            DoneSetup(typeof(T), default, specificType);
        }
        
        public void Setup(PropertyProvider property, string label = null)
        {
            if (IsSetup) return;
            
            SetLabel(label);
            
            Property = property;
            
            DoneSetup(property.PropertyType, (T) property.GetValue());
        }
        
        public void SetValue(T newValue)
        {
            OnSetValue(newValue);

            ValueChanged?.Invoke(newValue);
        }
        
        public void SetValueSilent(T newValue)
        {
            OnSetValue(newValue);
        }

        public void SetDefaultValue()
        {
            SetValue(DefaultValue);
        }

        public void SetDefaultValueSilent()
        {
            SetValueSilent(DefaultValue);
        }

        public void MakeReadOnly()
        {
            if (IsReadOnly) return;
            
            OnReadOnly();
            
            OnVisualize(Value);

            _readOnly = true;
        }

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
            Value = newValue;

            OnVisualize(Value);
        }
        
        
        protected abstract void OnSetup(Type specificType);
        protected abstract void OnVisualize(T value);
        
        protected virtual void OnReadOnly() {}

        private void DoneSetup(Type type, T defaultValue, Type specificType = null)
        {
            Type = type;
            DefaultValue = defaultValue;
            
            SetValueSilent(DefaultValue);
            
            OnSetup(specificType ?? Type);

            if (IsReadOnly)
            {
                OnReadOnly();
            }
            
            IsSetup = true;
        }
        
        private void OnPropertyValueChanged(PropertyProvider property)
        {
            SetValueSilent((T) property.GetValue());
        }
    }
}