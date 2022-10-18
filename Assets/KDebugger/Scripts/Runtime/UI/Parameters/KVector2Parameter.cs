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
            _valueDragFieldX.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragValueApply += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;

            if (_isVectorInt)
            {
                var value = defaultValue is Vector2Int vector2Int ? vector2Int : default;
                
                _valueDragFieldX.Setup(value.x.ToString());
                _valueDragFieldY.Setup(value.y.ToString());
            }
            else if (_isVector)
            {
                var value = defaultValue is Vector2 vector2 ? vector2 : default;
                
                _valueDragFieldX.Setup(value.x.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                _valueDragFieldY.Setup(value.y.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
            }
            else
            {
                _valueDragFieldX.Setup("0.0");
                _valueDragFieldY.Setup("0.0");
            }
            
            ValueChanged?.Invoke(GetValue());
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
            else if (_isVector)
            {
                return (object) new Vector2(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value));
            }
            
            return Vector2.zero;
        }
        
        public void SetValue(Vector2 value)
        {
            _valueDragFieldX.Value = value.x.ToString();
            _valueDragFieldY.Value = value.y.ToString();
            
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
            else
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }
        }

        public void SetInputType<TVectorType>() where TVectorType : struct
        {
            SetInputType(typeof(TVectorType));
        }

        private void OnApplyValue()
        {
            if (_isVectorInt)
            {
                _vectorIntValue = new Vector2Int(int.Parse(_valueDragFieldX.Value), int.Parse(_valueDragFieldY.Value));
            }
            else if (_isVector)
            {
                _vectorValue = new Vector2(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value));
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
        }
    }
}