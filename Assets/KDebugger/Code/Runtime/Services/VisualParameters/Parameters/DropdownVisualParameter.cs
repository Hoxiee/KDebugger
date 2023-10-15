using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class DropdownVisualParameter : VisualParameterBase<string>
    {
        [SerializeField] private TMP_Dropdown _dropdown;
        
        private string[] _values;
        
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

        public void SetSource(IEnumerable<string> values)
        {
            if (!HasEntries) return;
            
            _dropdown.ClearOptions();
            
            _values = values.ToArray();
            
            _dropdown.AddOptions(_values.ToList());
        }

        private int GetIndex(string value)
        {
            return Array.IndexOf(_values, value);
        }
    }
}