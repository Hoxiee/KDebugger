using System;
using System.Globalization;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KVector2Parameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        
        private Type _type;
        private bool _isVector;
        private bool _isVectorInt;
        private Vector2 _vectorValue;
        private Vector2Int _vectorIntValue;
        
        public KValueDragField ValueDragFieldX => _valueDragFieldX;
        public KValueDragField ValueDragFieldY => _valueDragFieldY;
        
        public override void Setup(object defaultValue, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }
            
            defaultValue = defaultValue is Vector2 || defaultValue is Vector2Int ? defaultValue : Vector2.zero;
            _type = type != null && type == typeof(Vector2Int) ? typeof(Vector2Int) : typeof(Vector2);
            
            _isVector = _type == typeof(Vector2);
            _isVectorInt = _type == typeof(Vector2Int);

            var characterLimitValue = _type == typeof(Vector2Int)
                ? int.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1
                : float.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;

            if (_isVector)
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }
            else if (_isVectorInt)
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            }
            
            _valueDragFieldX.InputField.characterLimit = characterLimitValue;
            _valueDragFieldY.InputField.characterLimit = characterLimitValue;

            SetValue(defaultValue, true);

            _valueDragFieldX.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragEnd += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
        }

        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return type == typeof(Vector2) || type == typeof(Vector2Int);
        }

        /// <summary>
        /// Vector2 and Vector2Int <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Vector2</b> or <b>Vector2Int</b> type</returns>
        public override object GetValue()
        {
            if (_isVector)
            {
                return (object) new Vector2(
                    float.Parse(_valueDragFieldX.Value), 
                    float.Parse(_valueDragFieldY.Value));
            }

            if (_isVectorInt)
            {
                return (object) new Vector2Int(
                    int.Parse(_valueDragFieldX.Value), 
                    int.Parse(_valueDragFieldY.Value));
            }

            return Vector2.zero;
        }

        /// <summary>
        /// Vector2 <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Object with <b>Vector2</b> or <b>Vector2Int</b> type</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            switch (newValue)
            {
                case Vector2 vec:
                    _valueDragFieldX.Value = vec.x.ToString("0.00");
                    _valueDragFieldY.Value = vec.y.ToString("0.00");
                    
                    break;
                case Vector2Int vecInt:
                    _valueDragFieldX.Value = vecInt.x.ToString();
                    _valueDragFieldY.Value = vecInt.y.ToString();
                    
                    break;
                default:
                    return;
            }
            
            if (!silent) OnValueChanged();
        }

        private void OnApplyValue()
        {
            if (_isVector)
            {
                _vectorValue = (Vector2) GetValue();
            }
            else if (_isVectorInt)
            {
                _vectorIntValue = (Vector2Int) GetValue();
            }
        }

        private void OnValueChangedX(float delta)
        {
            if (_isVector)
            {
                _valueDragFieldX.Value = (_vectorValue.x + delta / 51f).ToString("0.00");
            }
            else if (_isVectorInt)
            {
                _valueDragFieldX.Value = Mathf.RoundToInt(_vectorIntValue.x + delta / 2f).ToString();
            }
        }

        private void OnValueChangedY(float delta)
        {
            if (_isVector)
            {
                _valueDragFieldY.Value = (_vectorValue.y + delta / 51f).ToString("0.00");
            }
            else if (_isVectorInt)
            {
                _valueDragFieldY.Value = Mathf.RoundToInt(_vectorIntValue.y + delta / 2f).ToString();
            }
        }
    }
}