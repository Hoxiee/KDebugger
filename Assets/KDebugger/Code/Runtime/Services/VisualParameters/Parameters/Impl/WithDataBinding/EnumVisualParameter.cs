using System;
using System.Linq;
using System.Runtime.Serialization;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding
{
    public class EnumVisualParameter : VisualParameter<Enum>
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
                SetValue((Enum)Enum.Parse(Type, _enumNames[index]), true);
            });
        }
        
        protected override void OnVisualize(Enum value)
        {
            if (value == null)
            {
                _dropdown.SetValueWithoutNotify(0);
                
                return;
            }
            
            _dropdown.SetValueWithoutNotify(GetIndex(value));
        }

        protected override void OnReadOnly()
        {
            _dropdown.interactable = false;
        }

        protected override void OnEditable()
        {
            _dropdown.interactable = true;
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