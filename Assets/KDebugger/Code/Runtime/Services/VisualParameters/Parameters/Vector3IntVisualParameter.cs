using System;
using System.Globalization;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class Vector3IntVisualParameter : VisualParameterBase<Vector3Int>
    {
        [SerializeField] private ValueDragField _fieldX;
        [SerializeField] private ValueDragField _fieldY;
        [SerializeField] private ValueDragField _fieldZ;

        private Vector3Int _temp;
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Vector3Int);
        }

        protected override void OnSetup(Type specificType)
        {
            var characterLimitValue = int.MaxValue.ToString(CultureInfo.CurrentCulture).Length + 1;
            
            _fieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            _fieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            _fieldZ.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            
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

        protected override void OnVisualize(Vector3Int value)
        {
            _fieldX.Value = value.x.ToString("0.00");
            _fieldY.Value = value.y.ToString("0.00");
            _fieldZ.Value = value.z.ToString("0.00");
        }

        private void OnBeginDrag()
        {
            _temp = Value;
        }
        
        private void OnCancelApplyValue()
        {
            OnVisualize(Value);
            
            _temp = Vector3Int.zero;
        }

        private void OnApplyValue()
        {
            SetValue(_temp);
            
            _temp = Vector3Int.zero;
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
        
        private void OnValueChangedZ(float delta)
        {
            _temp.z = Mathf.RoundToInt(Value.z + delta * VisualParameterHolder.INTEGER_DRAG_DELTA);

            _fieldZ.Value = _temp.z.ToString();
        }
    }
}