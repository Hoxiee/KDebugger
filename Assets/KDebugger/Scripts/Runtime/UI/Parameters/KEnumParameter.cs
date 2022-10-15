using System;
using System.Collections.Generic;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KEnumParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;

        private string[] _enumNames;
        private Type _enumType;

        public override void Setup(object defaultValue)
        {
            _dropdown.ClearOptions();
            
            if (defaultValue is Enum value)
            {
                _enumType = value.GetType();
                _enumNames = Enum.GetNames(_enumType);
                
                var names = new List<string>();
                names.AddRange(_enumNames);
                
                _dropdown.AddOptions(names);   
            }
        }

        public override object GetValue()
        {
            if (_enumNames == null || _enumNames.Length == 0) return null;
            
            var selectedName = _enumNames[_dropdown.value];
            
            return Enum.Parse(_enumType, selectedName);
        }
    }
}