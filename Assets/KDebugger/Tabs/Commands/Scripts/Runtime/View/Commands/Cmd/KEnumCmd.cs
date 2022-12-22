using System;
using System.Linq;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KEnumCmd : KDataBoundCmd
    {
        [Header("Components")]
        [SerializeField] private TMP_Dropdown _dropdown;
        
        private string[] _enumNames;
        private Type _enumType;
        private int _prevValue;
        
        public override bool CanBind(Type type)
        {
            return type.IsEnum;
        }
        
        protected override void OnBind(Type type)
        {
            _dropdown.ClearOptions();
            
            _enumType = type;
            _enumNames = Enum.GetNames(_enumType);
            
            _dropdown.AddOptions(_enumNames.ToList());
            
            _dropdown.value = Convert.ToInt32(Property.GetValue());
            
            _dropdown.onValueChanged.AddListener(UpdateValue);
        }
        
        protected override void OnValueChanged(object newValue)
        {
            var index = Convert.ToInt32(newValue);
            
            if (index == _prevValue) return;
            
            _dropdown.value = index;
        }
        
        private void UpdateValue(int newValue)
        {
            if (newValue == _prevValue) return;
            
            SetValue(newValue);
        }
    }
}