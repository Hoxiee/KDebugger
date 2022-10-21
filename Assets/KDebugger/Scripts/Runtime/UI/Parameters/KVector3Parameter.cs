using System;
using System.Globalization;
using KDebugger.UI.Components.UI;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KVector3Parameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;

        public override event Action<object> ValueChanged;

        private Type _vectorType;
        private Vector3Int _vectorIntValue;
        private Vector3 _vectorValue;
        
        private bool _isInteger;
        private bool _isDecimal;

        public override void Setup(object defaultValue)
        {
            _vectorType = defaultValue.GetType();
            _isInteger = _vectorType == typeof(Vector3Int);
            _isDecimal = _vectorType == typeof(Vector3);
            
            _valueDragFieldX.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldZ.ValueDragHandler.OnDragValueApply += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            _valueDragFieldZ.ValueDragHandler.OnDragValueChanged += OnValueChangedZ;
            
            switch (defaultValue)
            {
                case Vector3 floatValue:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    
                    _valueDragFieldX.Setup(floatValue.x.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldY.Setup(floatValue.y.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldZ.Setup(floatValue.z.ToString("0.00", CultureInfo.CurrentCulture));
                    break;
                case Vector3Int intValue:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    
                    _valueDragFieldX.Setup(intValue.x.ToString());
                    _valueDragFieldY.Setup(intValue.y.ToString());
                    _valueDragFieldZ.Setup(intValue.z.ToString());
                    break;
                default:
                    _valueDragFieldX.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldY.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldZ.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    break;
            }
            
            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Vector3 and Vector3Int <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Vector3</b> or <b>Vector3Int</b> type</returns>
        public override object GetValue()
        {
            if (_isInteger)
            {
                return (object) new Vector3Int(int.Parse(_valueDragFieldX.Value), int.Parse(_valueDragFieldX.Value), 
                    int.Parse(_valueDragFieldZ.Value));
            }
            else if (_isDecimal)
            {
                return (object) new Vector3(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value), 
                    float.Parse(_valueDragFieldZ.Value));
            }
            
            return Vector2.zero;
        }
        
        public void SetValue(Vector3 value)
        {
            _valueDragFieldX.Value = value.x.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldY.Value = value.y.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldZ.Value = value.z.ToString("0.00", CultureInfo.CurrentCulture);
        } 

        private void OnApplyValue()
        {
            if (_isInteger)
            {
                _vectorIntValue = new Vector3Int(int.Parse(_valueDragFieldX.Value), int.Parse(_valueDragFieldX.Value), 
                    int.Parse(_valueDragFieldZ.Value));
            }
            else if (_isDecimal)
            {
                _vectorValue = new Vector3(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value), 
                    float.Parse(_valueDragFieldZ.Value));
            }
        }

        private void OnValueChangedX(float delta)
        {
            if (_isInteger)
            {
                _valueDragFieldX.Value = Mathf.RoundToInt(_vectorIntValue.x + delta / 2f).ToString();
            }
            else if (_isDecimal)
            {
                _valueDragFieldX.Value = (_vectorValue.x + delta / 51f).ToString("0.00");
            }
        }

        private void OnValueChangedY(float delta)
        {
            if (_isInteger)
            {
                _valueDragFieldY.Value = Mathf.RoundToInt(_vectorIntValue.y + delta / 2f).ToString();
            }
            else if (_isDecimal)
            {
                _valueDragFieldY.Value = (_vectorValue.y + delta / 51f).ToString("0.00");
            }
        }

        private void OnValueChangedZ(float delta)
        {
            if (_isInteger)
            {
                _valueDragFieldZ.Value = Mathf.RoundToInt(_vectorIntValue.z + delta / 2f).ToString();
            }
            else if (_isDecimal)
            {
                _valueDragFieldZ.Value = (_vectorValue.z + delta / 51f).ToString("0.00");
            }
        }
    }
}