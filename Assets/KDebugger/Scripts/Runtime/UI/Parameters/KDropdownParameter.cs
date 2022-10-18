using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KDropdownParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;

        public override event Action<object> ValueChanged;

        private string[] _values;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>string</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            if (_values == null || _values.Length == 0) return;

            if (defaultValue is string)
            {
                _dropdown.value = _values.Contains(defaultValue.ToString()) 
                    ? _values.ToList().FindIndex(t => t == defaultValue.ToString()) 
                    : 0;

                ValueChanged?.Invoke(GetValue());
            }
            
            _dropdown.onValueChanged.AddListener(val => ValueChanged?.Invoke(GetValue()));
        }

        /// <summary>
        /// Dropdown <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Current selected value with a <b>string</b> type</returns>
        public override object GetValue()
        {
            if (_values == null || _values.Length == 0) return null;

            return _values[_dropdown.value];
        }

        /// <summary>
        /// Set value for dropdown
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(string value)
        {
            if (!_values.Contains(value)) return;

            _dropdown.value = _dropdown.options.FindIndex(t => t.text == value);
            
            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Set options for dropdown
        /// </summary>
        /// <param name="options"></param>
        public void SetOptions(IEnumerable<string> options)
        {
            _dropdown.ClearOptions();
            
            _values = options.ToArray();
            
            _dropdown.AddOptions(_values.ToList());
        }
    }
}