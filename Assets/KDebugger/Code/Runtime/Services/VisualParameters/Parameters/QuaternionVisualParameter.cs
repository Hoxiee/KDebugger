using System;
using System.Globalization;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class QuaternionVisualParameter : VisualParameterBase<Quaternion>
    {
        [SerializeField] private ValueDragField _fieldX;
        [SerializeField] private ValueDragField _fieldY;
        [SerializeField] private ValueDragField _fieldZ;

        private Vector3 _temp;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Quaternion);
        }

        protected override void OnSetup(Type specificType)
        {
            var characterLimitValue = float.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;
            
            _fieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _fieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _fieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            
            _fieldX.InputField.characterLimit = characterLimitValue;
            _fieldY.InputField.characterLimit = characterLimitValue;
            _fieldZ.InputField.characterLimit = characterLimitValue;
            
            _fieldX.ValueDragHandler.OnDragBegin += OnBeginDrag;
            _fieldY.ValueDragHandler.OnDragBegin += OnBeginDrag;
            _fieldZ.ValueDragHandler.OnDragBegin += OnBeginDrag;

            _fieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _fieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            _fieldZ.ValueDragHandler.OnDragValueChanged += OnValueChangedZ;
            
            _fieldX.ValueDragHandler.OnDragEnd += OnApplyValue;
            _fieldY.ValueDragHandler.OnDragEnd += OnApplyValue;
            _fieldZ.ValueDragHandler.OnDragEnd += OnApplyValue;
            
            _fieldX.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
            _fieldY.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
            _fieldZ.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
        }

        protected override void OnVisualize(Quaternion value)
        {
            _fieldX.Value = value.eulerAngles.x.ToString("0.00");
            _fieldY.Value = value.eulerAngles.y.ToString("0.00");
            _fieldZ.Value = value.eulerAngles.z.ToString("0.00");
        }

        private void OnBeginDrag()
        {
            _temp = Value.eulerAngles;
        }
        
        private void OnCancelApplyValue()
        {
            OnVisualize(Value);
            
            _temp = Vector3.zero;
        }

        private void OnApplyValue()
        {
            SetValue(Quaternion.Euler(_temp));
            
            _temp = Vector3.zero;
        }

        private void OnValueChangedX(float delta)
        {
            _temp.x = Value.eulerAngles.x + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldX.Value = _temp.x.ToString("0.00");
        }

        private void OnValueChangedY(float delta)
        {
            _temp.y = Value.eulerAngles.y + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldY.Value = _temp.y.ToString("0.00");
        }

        private void OnValueChangedZ(float delta)
        {
            _temp.z = Value.eulerAngles.z + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldZ.Value = _temp.z.ToString("0.00");
        }
    }
}