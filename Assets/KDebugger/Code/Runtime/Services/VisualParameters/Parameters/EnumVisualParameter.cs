using System;
using System.Collections.Generic;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class EnumVisualParameter : VisualParameterBase<Enum>
    {
        [SerializeField] private TMP_Dropdown _dropdown;

        private string[] _enumNames = { };
        
        public override bool CanBind(Type type)
        {
            return type.IsEnum;
        }

        protected override void OnSetup(Type specificType)
        {
            if (specificType is { IsEnum: true })
            {
                Type = specificType;
            }

            _dropdown.ClearOptions();
            
            _enumNames = Enum.GetNames(Type);
            
            if (_enumNames.Length == 0) 
            {
                EnableFallbackContent("has no values");

                return;
            }
            
            _dropdown.AddOptions(new List<string>(_enumNames));
            
            var enumValues = Enum.GetValues(Type);
            
            DefaultValue ??= enumValues.GetValue(0) as Enum;
                
            SetValueSilent(DefaultValue);

            _dropdown.onValueChanged.AddListener(index => SetValue((Enum) Enum.Parse(Type, _enumNames[index])));
        }

        protected override void OnSetValue(Enum newValue)
        {
            Value = newValue;

            OnVisualize(Value);
        }

        protected override void OnVisualize(Enum value)
        {
            _dropdown.SetValueWithoutNotify(GetIndex(value));
        }

        protected override void OnReadOnly()
        {
            _dropdown.interactable = false;
        }

        private int GetIndex(Enum value)
        {
            return Array.IndexOf(_enumNames, value.ToString());
        }
    }
}