using System;
using System.Linq;
using System.Runtime.Serialization;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class EnumVisualParameter : VisualParameterBase<Enum>
    {
        [SerializeField] private TMP_Dropdown _dropdown;

        private string[] _enumNames;
        
        public override bool CanBind(Type type)
        {
            return type.IsEnum || type == typeof(Enum);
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

            var enumNamesFormatted = _enumNames.Select(t => GetEnumMemberAttributeValue(Type, t)).ToList();
            
            _dropdown.AddOptions(enumNamesFormatted);
            
            _dropdown.onValueChanged.AddListener(index =>
            {
                SetValue((Enum)Enum.Parse(Type, _enumNames[index]));
            });
        }
        
        protected override void OnVisualize(Enum value)
        {
            _dropdown.SetValueWithoutNotify(GetIndex(value));
        }
        
        protected override void OnEditable()
        {
            _dropdown.interactable = true;
        }
        
        protected override void OnReadOnly()
        {
            _dropdown.interactable = false;
        }
        
        private string GetEnumMemberAttributeValue(Type enumType, string enumValue)
        {
            var memberInfo = enumType.GetMember(enumValue);
            var attribute = memberInfo[0].GetCustomAttributes(false).OfType<EnumMemberAttribute>().FirstOrDefault();
            
            return attribute == null ? enumValue : attribute.Value;
        }

        private int GetIndex(Enum value)
        {
            return _enumNames.Length > 0 ? Array.IndexOf(_enumNames, value.ToString()) : 0;
        }
    }
}