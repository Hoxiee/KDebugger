using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Utility;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KDropdownParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;

        private string[] _values;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>string</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        /// <param name="type"></param>
        /// <param name="label"></param>
        public override void Setup(object defaultValue, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }
            
            if (_values == null || _values.Length == 0) return;

            if (defaultValue is string)
            {
                _dropdown.value = _values.Contains(defaultValue.ToString()) 
                    ? _values.ToList().FindIndex(t => t == defaultValue.ToString()) 
                    : 0;
            }
            
            SetValue(defaultValue, true);
            
            _dropdown.onValueChanged.AddListener(_ => OnValueChanged());
        }

        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return false;
        }

        /// <summary>
        /// Dropdown <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Current selected dropdown item index</returns>
        public override object GetValue()
        {
            if (_values == null || _values.Length == 0) return null;

            return _values[_dropdown.value];
        }

        /// <summary>
        /// Dropdown <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Item (string) or Index (int) of item from dropdown</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            if (newValue is string value)
            {
                if (!_values.Contains(value)) return;

                _dropdown.value = _dropdown.options.FindIndex(t => t.text == value);
                
                if (!silent) OnValueChanged();
            }
            else if (KNumberTypesUtility.IsInteger(newValue.GetType()))
            {
                var index = Convert.ToInt32(newValue);

                if (index < 0) index = 0;
                else if (index > _values.Length) index = _values.Length - 1;

                _dropdown.value = index;
                
                if (!silent) OnValueChanged();
            }
        }

        /// <summary>
        /// Set options for dropdown
        /// </summary>
        /// <param name="options"></param>
        public void SetOptions(List<string> options)
        {
            _dropdown.ClearOptions();
            
            _values = options.ToArray();
            
            _dropdown.AddOptions(options);
        }
    }
}