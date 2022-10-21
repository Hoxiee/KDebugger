using System;
using System.Globalization;
using KDebugger.UI.Components.UI;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KVector2Parameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;

        public override event Action<object> ValueChanged;
        
        private Type _vectorType;
        private Vector2Int _vectorIntValue;
        private Vector2 _vectorValue;

        private bool _isVectorInt;
        private bool _isVector;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>Vector2</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            if (_isVectorInt || _isVector)
            {
                _valueDragFieldX.Setup(((Vector2) defaultValue).x.ToString("0.00", CultureInfo.CurrentCulture));
                _valueDragFieldY.Setup(((Vector2) defaultValue).y.ToString("0.00", CultureInfo.CurrentCulture));
            }
            else
            {
                _valueDragFieldX.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                _valueDragFieldY.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
            }
            
            ValueChanged?.Invoke(GetValue());
            
            _valueDragFieldX.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragValueApply += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
        }
        
        /// <summary>
        /// Vector2 and Vector2Int <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Vector2</b> or <b>Vector2Int</b> type</returns>
        public override object GetValue()
        {
            if (_isVectorInt)
            {
                return (object) new Vector2Int(int.Parse(_valueDragFieldX.Value), int.Parse(_valueDragFieldX.Value));
            }
            if (_isVector)
            {
                return (object) new Vector2(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value));
            }
            
            return Vector2.zero;
        }
        
        public void SetValue(Vector2 value)
        {
            _valueDragFieldX.Value = value.x.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldY.Value = value.y.ToString("0.00", CultureInfo.CurrentCulture);
            
            ValueChanged?.Invoke(GetValue());
        }

        public void SetInputType(Type type)
        {
            _vectorType = type;
            _isVectorInt = _vectorType == typeof(Vector2Int);
            _isVector = _vectorType == typeof(Vector2);

            if (_isVectorInt)
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            }
            else if (_isVector)
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }
        }

        public void SetInputType<TVectorType>()
        {
            SetInputType(typeof(TVectorType));
        }

        private void OnApplyValue()
        {
            if (_isVectorInt)
            {
                _vectorIntValue = (Vector2Int) GetValue();
            }
            else if (_isVector)
            {
                _vectorValue = (Vector2) GetValue();
            }
        }

        private void OnValueChangedX(float delta)
        {
            if (_isVectorInt)
            {
                _valueDragFieldX.Value = Mathf.RoundToInt(_vectorIntValue.x + delta / 2f).ToString();
            }
            else if (_isVector)
            {
                _valueDragFieldX.Value = (_vectorValue.x + delta / 51f).ToString("0.00");
            }
            
            ValueChanged?.Invoke(GetValue());
        }

        private void OnValueChangedY(float delta)
        {
            if (_isVectorInt)
            {
                _valueDragFieldY.Value = Mathf.RoundToInt(_vectorIntValue.y + delta / 2f).ToString();
            }
            else if (_isVector)
            {
                _valueDragFieldY.Value = (_vectorValue.y + delta / 51f).ToString("0.00");
            }
            
            ValueChanged?.Invoke(GetValue());
        }
    }
}