using System;
using System.Globalization;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class Vector2VisualParameter : VisualParameterBase<Vector2>
    {
        [SerializeField] private ValueDragField _fieldX;
        [SerializeField] private ValueDragField _fieldY;

        private Vector2 _temp;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Vector2);
        }

        protected override void OnSetup(Type specificType)
        {
            var characterLimitValue = float.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;
            
            _fieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            _fieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            
            _fieldX.InputField.characterLimit = characterLimitValue;
            _fieldY.InputField.characterLimit = characterLimitValue;
            
            _fieldX.ValueDragHandler.OnDragBegin += OnBeginDrag;
            _fieldY.ValueDragHandler.OnDragBegin += OnBeginDrag;

            _fieldX.ValueDragHandler.OnDragValueChanged += OnValueChangedX;
            _fieldY.ValueDragHandler.OnDragValueChanged += OnValueChangedY;
            
            _fieldX.ValueDragHandler.OnDragEnd += OnApplyValue;
            _fieldY.ValueDragHandler.OnDragEnd += OnApplyValue;

            _fieldX.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
            _fieldY.ValueDragHandler.OnDragCanceled += OnCancelApplyValue;
        }

        protected override void OnVisualize(Vector2 value)
        {
            _fieldX.Value = value.x.ToString("0.00");
            _fieldY.Value = value.y.ToString("0.00");
        }

        private void OnBeginDrag()
        {
            _temp = Value;
        }

        private void OnCancelApplyValue()
        {
            OnVisualize(Value);
            
            _temp = Vector2.zero;
        }

        private void OnApplyValue()
        {
            SetValue(_temp);
            
            _temp = Vector2.zero;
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
    }
}