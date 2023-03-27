using System;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Utility;
using TMPro;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KNumberCmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterValue;

        [Header("Components")]
        [SerializeField] private TextMeshProUGUI _placeholder;

        private Type _type;
        private object _prevValue;

        public override bool CanBind(Type type)
        {
            return KNumberTypesUtility.IsNumber(type);
        }

        protected override void OnBind(Type type)
        {
            _type = type;

            var value = Property.GetValue();
            
            Context.AddParameter(ref _parameterValue, value, type, type.Name);

            _prevValue = value;

            _parameterValue.ValueChanged += UpdateValue;
        }

        protected override void OnValueChanged(object newValue)
        {
            var value = Convert.ChangeType(newValue, _type);
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            _parameterValue.SetValue(_prevValue);
            
            _prevValue = value;
        }

        private void UpdateValue(object newValue)
        {
            if (!KNumberTypesUtility.IsNumber(newValue.GetType())) return;
            
            try
            {
                var value = Convert.ChangeType(newValue, _type);
                
                if (value.ToString() == _prevValue.ToString()) return;
                
                SetValue(value);
                
                _prevValue = value;
            }
            catch
            {
                _parameterValue.SetValue(_prevValue);
            }
        }
    }
}