using System;
using System.Globalization;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using KDebugger.Utility;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KNumberParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragField;

        private Type _type;
        private bool _isInteger;
        private bool _isDecimal;
        private double _value;

        public KValueDragField ValueDragField => _valueDragField;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>Integer</b> or <b>Decimal</b> number</remarks>
        /// </summary>
        /// <param name="defaultValue">Value during initialization</param>
        /// <param name="type">Select input value type. Default value is <b>Single</b></param>
        /// <param name="label"></param>
        public override void Setup(object defaultValue, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }
            
            defaultValue = KNumberTypesUtility.IsNumber(defaultValue.GetType()) ? defaultValue : 0.0f;
            _type = type != null && KNumberTypesUtility.IsNumber(type) ? type : defaultValue.GetType();
            
            _isInteger = KNumberTypesUtility.IsInteger(_type);
            _isDecimal = KNumberTypesUtility.IsDecimal(_type);

            if (_isInteger)
            {
                _valueDragField.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            }
            else if (_isDecimal)
            {
                _valueDragField.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }

            _valueDragField.InputField.characterLimit = (KNumberTypesUtility.ValueRanges[_type].MaxValue + 1)
                .ToString(CultureInfo.CurrentCulture).Length;

            SetValue(defaultValue, true);

            _valueDragField.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragField.ValueDragHandler.OnDragValueChanged += OnValueChange;
            _valueDragField.InputField.onEndEdit.AddListener(_ => OnApplyValue());
            _valueDragField.InputField.onEndEdit.AddListener(_ => ValidateInput());
            _valueDragField.InputField.onEndTextSelection.AddListener((a, b, c) => ValidateInput());
        }

        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return KNumberTypesUtility.IsNumber(type);
        }

        /// <summary>
        /// Number <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with <b>Integer</b> or <b>Decimal</b> number type</returns>
        public override object GetValue()
        {
            return Convert.ChangeType(double.Parse(_valueDragField.Value), _type);
        }

        /// <summary>
        /// Number <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Object with <b>Integer</b> or <b>Decimal</b> number type</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            if (KNumberTypesUtility.IsNumber(newValue.GetType()))
            {
                _value = Convert.ToDouble(newValue);
            }
            else
            {
                return;
            }

            if (_isInteger)
            {
                _valueDragField.Value = _value.ToString(CultureInfo.CurrentCulture);
                _valueDragField.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            }
            else if (_isDecimal)
            {
                _valueDragField.Value = _value.ToString(_type == typeof(double) ? "0.0000" : "0.00");
                _valueDragField.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }
            
            ValidateInput();
            
            OnValueChanged(silent);
        }

        private void OnApplyValue()
        {
            _value = double.Parse(_valueDragField.Value);
            
            _value = KNumberTypesUtility.FixValueRange(_type, _value);
            
            OnValueChanged();
        }

        private void OnValueChange(float delta)
        {
            if (_isInteger)
            {
                var value = Math.Round(_value + delta / 2f);

                value = KNumberTypesUtility.FixValueRange(_type, value);
                
                _valueDragField.Value = value.ToString(CultureInfo.CurrentCulture);
            }
            else if (_isDecimal)
            {
                var value = _value + delta / 51f;

                value = KNumberTypesUtility.FixValueRange(_type, value);
                
                _valueDragField.Value = value.ToString(_type == typeof(double) ? "0.0000" : "0.00");
            }
        }

        private void ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(_valueDragField.Value)) return;
            
            var value = double.Parse(_valueDragField.Value);

            value = KNumberTypesUtility.FixValueRange(_type, value);
            
            _valueDragField.Value = value.ToString(CultureInfo.CurrentCulture);
        }
    }
}