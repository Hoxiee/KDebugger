using System;
using KDebugger.UI.Components;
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

        private double _value;
        private Type _numberType;
        
        public override void Setup(object defaultValue)
        {
            _numberType = defaultValue.GetType();
            
            _valueDragField.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragField.ValueDragHandler.OnDragValueChanged += OnValueChange;
            
            if (KNumberTypesUtility.IsNumber(_numberType))
            {
                var valueRange = KNumberTypesUtility.ValueRanges[_numberType];
                
                if (KNumberTypesUtility.IsInteger(_numberType))
                {
                    _valueDragField.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                }
                else if (KNumberTypesUtility.IsDecimal(_numberType))
                {
                    _valueDragField.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                }
                
                _valueDragField.InputField.characterLimit = (valueRange.MaxValue + 1).ToString().Length;
                _valueDragField.InputField.placeholder.GetComponent<TextMeshProUGUI>()
                    .SetText($"{valueRange.MinValue}-{valueRange.MaxValue}");
                
                _valueDragField.Setup(defaultValue.ToString());
            }
            else
            {
                _valueDragField.Setup(KNumberTypesUtility.IsInteger(_numberType) ? "0" : "0.0");
            }
        }

        public override object GetValue()
        {
            return Convert.ChangeType(double.Parse(_valueDragField.Value), _numberType);
        }

        private void OnApplyValue()
        {
            _value = int.Parse(_valueDragField.Value);
        }

        private void OnValueChange(float delta)
        {
            _valueDragField.Value = Mathf.RoundToInt((float) (_value + delta / 2f)).ToString();
        }
    }
}