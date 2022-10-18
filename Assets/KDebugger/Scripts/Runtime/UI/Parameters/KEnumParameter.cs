using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KEnumParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;

        public override event Action<object> ValueChanged;

        private string[] _enumNames;
        private Type _enumType;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be an <b>Enum</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            if (_enumNames == null || _enumNames.Length == 0) return;

            if (defaultValue is Enum value)
            {
                _dropdown.value = _enumNames.Contains(value.ToString()) 
                    ? _enumNames.ToList().FindIndex(t => t == value.ToString()) 
                    : 0;

                ValueChanged?.Invoke(GetValue());
            }
            
            _dropdown.onValueChanged.AddListener(val => ValueChanged?.Invoke(GetValue()));
        }

        /// <summary>
        /// Enum <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Current selected value with <b>Enum</b> type</returns>
        public override object GetValue()
        {
            if (_enumNames == null || _enumNames.Length == 0) return null;
            
            var selectedName = _enumNames[_dropdown.value];
            
            return Enum.Parse(_enumType, selectedName);
        }

        /// <summary>
        /// Set Enum element value for dropdown
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(Enum value)
        {
            _dropdown.value = Array.IndexOf(_enumNames, value.ToString());

            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Set enum elements for dropdown, based on <b>Enum</b> type
        /// </summary>
        /// <param name="enumType"></param>
        public void SetEnum(Type enumType)
        {
            _dropdown.ClearOptions();
            
            _enumType = enumType;
            _enumNames = Enum.GetNames(_enumType);
                
            var names = new List<string>();
            names.AddRange(_enumNames);
                
            _dropdown.AddOptions(names);   
        }

        /// <summary>
        /// Set enum elements for dropdown, based on <b>Enum</b> type (Generic)
        /// </summary>
        /// <typeparam name="TEnum"></typeparam>
        public void SetEnum<TEnum>() where TEnum : Enum
        {
            SetEnum(typeof(TEnum));
        }
    }
}