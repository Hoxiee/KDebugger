using System;
using System.Globalization;
using KDebugger.UI.Components.UI;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KVector4Parameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;
        [SerializeField] private KValueDragField _valueDragFieldW;

        public override event Action<object> ValueChanged;

        private Vector4 _value;

        public override void Setup(object defaultValue)
        {
            _valueDragFieldX.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldZ.ValueDragHandler.OnDragValueApply += OnApplyValue;
            _valueDragFieldW.ValueDragHandler.OnDragValueApply += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            _valueDragFieldZ.ValueDragHandler.OnDragValueChanged += OnValueChangedZ;
            _valueDragFieldW.ValueDragHandler.OnDragValueChanged += OnValueChangedW;
            
            switch (defaultValue)
            {
                case Vector4 value:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldW.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    
                    _valueDragFieldX.Setup(value.x.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldY.Setup(value.y.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldZ.Setup(value.z.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldW.Setup(value.z.ToString("0.00", CultureInfo.CurrentCulture));
                    break;
                default:
                    _valueDragFieldX.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldY.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldZ.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldW.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    break;
            }
            
            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Vector4 <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Vector4</b> type</returns>
        public override object GetValue()
        {
            return (object) new Vector4(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value),
                float.Parse(_valueDragFieldZ.Value), float.Parse(_valueDragFieldW.Value));
        }
        
        public void SetValue(Vector4 value)
        {
            _valueDragFieldX.Value = value.x.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldY.Value = value.y.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldZ.Value = value.z.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldW.Value = value.w.ToString("0.00", CultureInfo.CurrentCulture);
        }

        private void OnApplyValue()
        {
            _value = new Vector4(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value),
                float.Parse(_valueDragFieldZ.Value), float.Parse(_valueDragFieldW.Value));
        }

        private void OnValueChangedX(float delta)
        {
            _valueDragFieldX.Value = (_value.x + delta / 51f).ToString("0.00");
        }

        private void OnValueChangedY(float delta)
        {
            _valueDragFieldY.Value = (_value.y + delta / 51f).ToString("0.00");
        }

        private void OnValueChangedZ(float delta)
        {
            _valueDragFieldZ.Value = (_value.z + delta / 51f).ToString("0.00");
        }

        private void OnValueChangedW(float delta)
        {
            _valueDragFieldW.Value = (_value.w + delta / 51f).ToString("0.00");
        }
    }
}