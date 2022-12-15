using System;
using System.Globalization;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KVector3Parameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;

        private Type _type;
        private bool _isVector;
        private bool _isVectorInt;
        private Vector3 _vectorValue;
        private Vector3Int _vectorIntValue;

        public KValueDragField ValueDragFieldX => _valueDragFieldX;
        public KValueDragField ValueDragFieldY => _valueDragFieldY;
        public KValueDragField ValueDragFieldZ => _valueDragFieldZ;

        public override void Setup(object defaultValue, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }
            
            defaultValue = defaultValue is Vector3 || defaultValue is Vector3Int ? defaultValue : Vector3.zero;
            _type = type != null && type == typeof(Vector3Int) ? typeof(Vector3Int) : typeof(Vector3);
            
            _isVector = _type == typeof(Vector3);
            _isVectorInt = _type == typeof(Vector3Int);

            var characterLimitValue = _type == typeof(Vector3Int)
                ? int.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1
                : float.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;

            if (_isVector)
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }
            else if (_isVectorInt)
            {
                _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                
            }
            
            _valueDragFieldX.InputField.characterLimit = characterLimitValue;
            _valueDragFieldY.InputField.characterLimit = characterLimitValue;
            _valueDragFieldZ.InputField.characterLimit = characterLimitValue;

            SetValue(defaultValue, true);

            _valueDragFieldX.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragFieldZ.ValueDragHandler.OnDragEnd += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            _valueDragFieldZ.ValueDragHandler.OnDragValueChanged += OnValueChangedZ;
        }

        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return type == typeof(Vector3) || type == typeof(Vector3Int);
        }
        
        /// <summary>
        /// Vector3 and Vector3Int <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Vector3</b> or <b>Vector3Int</b> type</returns>
        public override object GetValue()
        {
            if (_isVector)
            {
                return (object) new Vector3(
                    float.Parse(_valueDragFieldX.Value), 
                    float.Parse(_valueDragFieldY.Value), 
                    float.Parse(_valueDragFieldZ.Value));
            }

            if (_isVectorInt)
            {
                return (object) new Vector3Int(
                    int.Parse(_valueDragFieldX.Value), 
                    int.Parse(_valueDragFieldY.Value), 
                    int.Parse(_valueDragFieldZ.Value));
            }

            return Vector3.zero;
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
                case Vector3 vec:
                    _valueDragFieldX.Value = vec.x.ToString("0.00");
                    _valueDragFieldY.Value = vec.y.ToString("0.00");
                    _valueDragFieldZ.Value = vec.z.ToString("0.00");
                    
                    break;
                case Vector3Int vecInt:
                    _valueDragFieldX.Value = vecInt.x.ToString();
                    _valueDragFieldY.Value = vecInt.y.ToString();
                    _valueDragFieldZ.Value = vecInt.z.ToString();
                    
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
                _vectorValue = (Vector3) GetValue();
            }
            else if (_isVectorInt)
            {
                _vectorIntValue = (Vector3Int) GetValue();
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

        private void OnValueChangedZ(float delta)
        {
            if (_isVector)
            {
                _valueDragFieldZ.Value = (_vectorValue.z + delta / 51f).ToString("0.00");
            }
            else if (_isVectorInt)
            {
                _valueDragFieldZ.Value = Mathf.RoundToInt(_vectorIntValue.z + delta / 2f).ToString();
            }
        }
    }
}