using System;
using System.Globalization;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class Vector4VisualParameter : VisualParameterBase<Vector4>
    {
        [SerializeField] private ValueDragField _fieldX;
        [SerializeField] private ValueDragField _fieldY;
        [SerializeField] private ValueDragField _fieldZ;
        [SerializeField] private ValueDragField _fieldW;

        private Vector4 _temp;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Vector4);
        }

        protected override void OnSetup(Type specificType)
        {
            var characterLimitValue = float.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;
            
            _fieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _fieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _fieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _fieldW.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            
            _fieldX.InputField.characterLimit = characterLimitValue;
            _fieldY.InputField.characterLimit = characterLimitValue;
            _fieldZ.InputField.characterLimit = characterLimitValue;
            _fieldW.InputField.characterLimit = characterLimitValue;
            
            _fieldX.ValueDragHandler.OnDragBegin += OnBeginDrag;
            _fieldY.ValueDragHandler.OnDragBegin += OnBeginDrag;
            _fieldZ.ValueDragHandler.OnDragBegin += OnBeginDrag;
            _fieldW.ValueDragHandler.OnDragBegin += OnBeginDrag;

            _fieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _fieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            _fieldZ.ValueDragHandler.OnDragValueChanged += OnValueChangedZ;
            _fieldW.ValueDragHandler.OnDragValueChanged += OnValueChangedW;
            
            _fieldX.ValueDragHandler.OnDragEnd += OnApplyValue;
            _fieldY.ValueDragHandler.OnDragEnd += OnApplyValue;
            _fieldZ.ValueDragHandler.OnDragEnd += OnApplyValue;
            _fieldW.ValueDragHandler.OnDragEnd += OnApplyValue;
            
            _fieldX.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
            _fieldY.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
            _fieldZ.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
            _fieldW.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
        }
        
        protected override void OnVisualize(Vector4 value)
        {
            _fieldX.Value = value.x.ToString("0.00");
            _fieldY.Value = value.y.ToString("0.00");
            _fieldZ.Value = value.z.ToString("0.00");
            _fieldW.Value = value.w.ToString("0.00");
        }
        
        private void OnBeginDrag()
        {
            _temp = Value;
        }
        
        private void OnCancelApplyValue()
        {
            OnVisualize(Value);
            
            _temp = Vector4.zero;
        }

        private void OnApplyValue()
        {
            SetValue(_temp);
            
            _temp = Vector4.zero;
        }

        private void OnValueChangedX(float delta)
        {
            _temp.x = Value.x + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldX.Value = _temp.x.ToString("0.00");
        }

        private void OnValueChangedY(float delta)
        {
            _temp.y = Value.y + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldY.Value = _temp.y.ToString("0.00");
        }

        private void OnValueChangedZ(float delta)
        {
            _temp.z = Value.z + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldZ.Value = _temp.z.ToString("0.00");
        }

        private void OnValueChangedW(float delta)
        {
            _temp.w = Value.w + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            
            _fieldW.Value = _temp.w.ToString("0.00");
        }
    }
}