using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KEnumParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;

        private string[] _enumNames;
        private Type _enumType;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be an <b>Enum</b></remarks>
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

            if (_enumNames == null || _enumNames.Length == 0)
            {
                //
                
                return;
            }

            if (defaultValue is Enum value)
            {
                _dropdown.value = _enumNames.Contains(value.ToString()) 
                    ? _enumNames.ToList().FindIndex(t => t == value.ToString()) 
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
            return type.IsEnum;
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
        /// Enum <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Enum item</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            if (newValue.GetType().IsEnum)
            {
                _dropdown.value = Array.IndexOf(_enumNames, newValue.ToString());

                if (!silent) OnValueChanged();
            }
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