using System;
using System.Globalization;
using KDebugger.UI.Components.UI;
using KDebugger.UI.Parameters.Base;
using KDebugger.Utility;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KNumberParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragField;

        public override event Action<object> ValueChanged;
        
        private double _value;
        private Type _numberType;
        
        private bool _isInteger;
        private bool _isDecimal;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>Integer</b> or <b>Decimal</b> number</remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            if (KNumberTypesUtility.IsNumber(_numberType))
            {
                _valueDragField.Setup(defaultValue.ToString());
            }
            else
            {
                _valueDragField.Setup(0.0f.ToString(CultureInfo.CurrentCulture));
            }
            
            ValueChanged?.Invoke(GetValue());
            
            _valueDragField.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragField.ValueDragHandler.OnDragValueChanged += OnValueChange;
            _valueDragField.InputField.onValueChanged.AddListener(val => ValueChanged?.Invoke(val));
        }

        /// <summary>
        /// Number <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with <b>integer</b> or <b>decimal</b> number type</returns>
        public override object GetValue()
        {
            return Convert.ChangeType(double.Parse(_valueDragField.Value), _numberType);
        }

        /// <summary>
        /// Set <b>integer</b> or <b>decimal</b> number
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(double value)
        {
            _valueDragField.Value = _isInteger
                ? value.ToString(CultureInfo.CurrentCulture)
                : value.ToString("0.00", CultureInfo.CurrentCulture);

            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public void SetInputType(Type type)
        {
            _numberType = type;
            _isInteger = KNumberTypesUtility.IsInteger(_numberType);
            _isDecimal = KNumberTypesUtility.IsDecimal(_numberType);
            
            if (KNumberTypesUtility.IsNumber(_numberType))
            {
                var valueRange = KNumberTypesUtility.ValueRanges[_numberType];

                _valueDragField.InputField.contentType = _isInteger
                    ? TMP_InputField.ContentType.IntegerNumber
                    : TMP_InputField.ContentType.DecimalNumber;
                _valueDragField.InputField.characterLimit = (valueRange.MaxValue + 1)
                    .ToString(CultureInfo.CurrentCulture).Length;
                _valueDragField.InputField.placeholder.GetComponent<TextMeshProUGUI>()
                    .SetText($"{valueRange.MinValue}-{valueRange.MaxValue}");
            }
        }

        public void SetInputType<TNumber>() where TNumber : unmanaged
        {
            SetInputType(typeof(TNumber));
        }

        private void OnApplyValue()
        {
            _value = double.Parse(_valueDragField.Value);
        }

        private void OnValueChange(float delta)
        {
            if (_isInteger)
            {
                _valueDragField.Value = Mathf.RoundToInt((float) (_value + delta / 2f)).ToString();
            }
            else if (_isDecimal)
            {
                if (_numberType == typeof(double))
                {
                    _valueDragField.Value = (_value + delta / 51f).ToString("0.0000");
                }
                else if (_numberType == typeof(float))
                {
                    _valueDragField.Value = (_value + delta / 51f).ToString("0.00");
                }
            }
        }
    }
}