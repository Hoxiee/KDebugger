using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Utility;
using TMPro;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KNumberCmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterValue;

        [Header("Components")]
        [SerializeField] private TextMeshProUGUI _placeholder;

        private Type _type;
        private object _prevValue;

        protected override void OnBind(Type type)
        {
            _type = type;

            Context.AddParameter(ref _parameterValue, Property.GetValue(), type, type.Name);

            _parameterValue.ValueChanged += v => UpdateNumber(Convert.ChangeType(v, _type));

            _prevValue = _parameterValue.GetValue();
        }

        protected override void OnValueUpdated(object newValue)
        {
            var value = Convert.ChangeType(newValue, _type);
            
            if (_prevValue.ToString() == value.ToString()) return;
            
            _parameterValue.SetValue(_prevValue);
            _prevValue = value;
        }

        public override bool CanBind(Type type)
        {
            return KNumberTypesUtility.IsNumber(type);
        }

        private void UpdateNumber(object newValue)
        {
            if (!KNumberTypesUtility.IsNumber(newValue.GetType())) return;

            try
            {
                var number = Convert.ChangeType(newValue, _type);
                
                UpdateValue(number);
                
                _prevValue = number;
            }
            catch
            {
                _parameterValue.SetValue(_prevValue);
            }
        }
    }
}