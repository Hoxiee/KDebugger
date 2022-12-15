using System;
using System.Globalization;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using TMPro;
using UnityEngine;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KQuaternionParameter : KParameterBase
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;
        [SerializeField] private KValueDragField _valueDragFieldW;

        private Quaternion _value;
                
        public KValueDragField ValueDragFieldX => _valueDragFieldX;
        public KValueDragField ValueDragFieldY => _valueDragFieldY;
        public KValueDragField ValueDragFieldZ => _valueDragFieldZ;
        public KValueDragField ValueDragFieldW => _valueDragFieldW;
        
        public override void Setup(object defaultValue, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }
            
            defaultValue = defaultValue is Quaternion ? defaultValue : Quaternion.identity;
            
            var characterLimitValue = float.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;
            
            _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _valueDragFieldW.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            
            _valueDragFieldX.InputField.characterLimit = characterLimitValue;
            _valueDragFieldY.InputField.characterLimit = characterLimitValue;
            _valueDragFieldZ.InputField.characterLimit = characterLimitValue;
            _valueDragFieldW.InputField.characterLimit = characterLimitValue;
            
            SetValue(defaultValue, true);
            
            _valueDragFieldX.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragFieldY.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragFieldZ.ValueDragHandler.OnDragEnd += OnApplyValue;
            _valueDragFieldW.ValueDragHandler.OnDragEnd += OnApplyValue;

            _valueDragFieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _valueDragFieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            _valueDragFieldZ.ValueDragHandler.OnDragValueChanged += OnValueChangedZ;
            _valueDragFieldW.ValueDragHandler.OnDragValueChanged += OnValueChangedW;
        }
        
        /// <summary>
        /// Checking for the possibility of binding
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override bool CanBind(Type type)
        {
            return type == typeof(Quaternion);
        }

        /// <summary>
        /// Quaternion <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Quaternion</b> type</returns>
        public override object GetValue()
        {
            return (object) new Quaternion(
                float.Parse(_valueDragFieldX.Value), 
                float.Parse(_valueDragFieldY.Value),
                float.Parse(_valueDragFieldZ.Value), 
                float.Parse(_valueDragFieldW.Value));
        }

        /// <summary>
        /// Quaternion <b>SetValue()</b> implementation
        /// </summary>
        /// <param name="newValue">Object with <b>Quaternion</b> type</param>
        /// <param name="silent"></param>
        public override void SetValue(object newValue, bool silent = false)
        {
            if (newValue is Quaternion value)
            {
                _valueDragFieldX.Value = value.x.ToString("0.00");
                _valueDragFieldY.Value = value.y.ToString("0.00");
                _valueDragFieldZ.Value = value.z.ToString("0.00");
                _valueDragFieldW.Value = value.w.ToString("0.00");
            }
            else
            {
                return;
            }
            
            if (!silent) OnValueChanged();
        }

        private void OnApplyValue()
        {
            _value = (Quaternion) GetValue();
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