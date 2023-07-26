using System;
using System.Globalization;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    internal sealed class NumberVisualParameter : VisualParameterBase<double>
    {
        [SerializeField] private ValueDragField _fieldValue;
        
        public bool IsInteger { get; private set; }
        public bool IsDecimal { get; private set; }
        
        public override bool CanBind(Type type)
        {
            return NumberTypesUtility.IsNumber(type);
        }

        protected override void OnSetup(Type specificType)
        {
            if (specificType != null && NumberTypesUtility.IsNumber(specificType))
            {
                Type = specificType;
            }
            
            IsInteger = NumberTypesUtility.IsInteger(Type);
            IsDecimal = NumberTypesUtility.IsDecimal(Type);
            
            if (IsInteger)
            {
                _fieldValue.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            }
            else if (IsDecimal)
            {
                _fieldValue.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
            }
            
            _fieldValue.InputField.characterLimit = (NumberTypesUtility.ValueRanges[Type].MaxValue + 1)
                .ToString(CultureInfo.CurrentCulture).Length;
            
            _fieldValue.ValueDragHandler.OnDragValueChanged += OnDragValue;
            _fieldValue.ValueDragHandler.OnDragCanceled += () => SetValueSilent(Value);
            _fieldValue.ValueDragHandler.OnDragEnd += () => OnApplyValueFromString(_fieldValue.Value);
            
            _fieldValue.InputField.onEndEdit.AddListener(OnApplyValueFromString);
            _fieldValue.InputField.onEndEdit.AddListener(_ => OnValidateInput());
            
            _fieldValue.InputField.onEndTextSelection.AddListener((a, b, c) => OnValidateInput());
        }
        
        protected override void OnVisualize(double value)
        {
            if (IsInteger)
            {
                _fieldValue.Value = value.ToString(CultureInfo.CurrentCulture);
            }
            else if (IsDecimal)
            {
                _fieldValue.Value = value.ToString(Type == typeof(double) ? "0.0000" : "0.00", CultureInfo.CurrentCulture);
            }
            
            OnValidateInput();
        }

        private void OnApplyValueFromString(string input)
        {
            if (double.TryParse(input, out var value))
            {
                SetValue(value);
            }
        }
        
        private void OnDragValue(float delta)
        {
            var value = 0d;
            
            if (IsInteger)
            {
                value = Math.Round(Value + delta * VisualParameterHolder.INTEGER_DRAG_DELTA);
            }
            else if (IsDecimal)
            {
                value = Value + delta * VisualParameterHolder.DECIMAL_DRAG_DELTA;
            }
            
            value = NumberTypesUtility.ClampInRange(value, Type);
            
            OnVisualize(value);
        }
        
        private void OnValidateInput()
        {
            if (string.IsNullOrWhiteSpace(_fieldValue.Value)) return;
            
            if (double.TryParse(_fieldValue.Value, out var value))
            {
                value = NumberTypesUtility.ClampInRange(value, Type);

                _fieldValue.Value = value.ToString(CultureInfo.CurrentCulture);
            }
        }
    }
}