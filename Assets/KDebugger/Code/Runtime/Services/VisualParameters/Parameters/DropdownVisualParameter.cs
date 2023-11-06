using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class DropdownVisualParameter : VisualParameterBase<string>
    {
        [SerializeField] private TMP_Dropdown _dropdown;

        private Func<IEnumerable<string>> _sourceGetter;
        private string[] _values;
        private bool _isExpanded;
        
        public int ValueIndex => GetIndex(Value);
        
        private bool HasEntries => _values?.Length != 0;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(IEnumerable<string>);
        }

        protected override void OnSetup(Type specificType)
        {
            if (!HasEntries)
            {
                EnableFallbackContent("has no values");
                
                return;
            }
            
            _dropdown.onValueChanged.AddListener(index => SetValue(_values[index]));
            _isExpanded = _dropdown.IsExpanded;
        }

        protected override void OnVisualize(string value)
        {
            if (!HasEntries) return;
            
            _dropdown.SetValueWithoutNotify(GetIndex(value));
        }

        protected override void OnEditable()
        {
            _dropdown.interactable = true;
        }

        protected override void OnReadOnly()
        {
            _dropdown.interactable = false;
        }

        internal override void OnTick()
        {
            if (_sourceGetter == null) return;
            
            if (_isExpanded != _dropdown.IsExpanded)
            {
                _isExpanded = _dropdown.IsExpanded;
                
                if (!_isExpanded) return;
                
                SetValuesFromGetter();
            }
        }

        public void SetSource(IEnumerable<string> values)
        {
            _dropdown.ClearOptions();
            
            _values = values.ToArray();
            
            _dropdown.AddOptions(_values.ToList());
        }

        public void SetSourceGetter(Func<IEnumerable<string>> getter)
        {
            _sourceGetter = getter;
            
            SetValuesFromGetter();
        }

        private void SetValuesFromGetter()
        {
            _values = _sourceGetter.Invoke().ToArray();

            if (_values == _dropdown.options.Select(t => t.text))
            {
                return;
            }

            var oldValue = (index: _dropdown.value, _dropdown.itemText.text);
            
            _dropdown.ClearOptions();
            _dropdown.AddOptions(_values.ToList());

            typeof(TMP_Dropdown).GetMethod("SetupTemplate", BindingFlags.NonPublic)?.Invoke(_dropdown, null);
            
            _dropdown.SetValueWithoutNotify(oldValue.index);
        }
        
        private int GetIndex(string value)
        {
            return Array.IndexOf(_values, value);
        }
    }
}