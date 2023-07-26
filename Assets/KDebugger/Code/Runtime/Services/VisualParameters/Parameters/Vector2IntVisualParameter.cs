using System;
using System.Globalization;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class Vector2IntVisualParameter : VisualParameterBase<Vector2Int>
    {
        [SerializeField] private ValueDragField _fieldX;
        [SerializeField] private ValueDragField _fieldY;

        private Vector2Int _temp;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Vector2Int);
        }

        protected override void OnSetup(Type specificType)
        {
            var characterLimitValue = int.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;
            
            _fieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            _fieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            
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

        protected override void OnVisualize(Vector2Int value)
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
            
            _temp = Vector2Int.zero;
        }

        private void OnApplyValue()
        {
            SetValue(_temp);
            
            _temp = Vector2Int.zero;
        }
        
        private void OnValueChangedX(float delta)
        {
            _temp.x = Mathf.RoundToInt(Value.x + delta * VisualParameterHolder.INTEGER_DRAG_DELTA);
            
            _fieldX.Value = _temp.x.ToString();
        }
        
        private void OnValueChangedY(float delta)
        {
            _temp.y = Mathf.RoundToInt(Value.y + delta * VisualParameterHolder.INTEGER_DRAG_DELTA);
            
            _fieldY.Value = _temp.y.ToString();
        }
    }
}