using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KStringCmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterValue;

        private Type _type;
        private string _prevValue;

        public override bool CanBind(Type type)
        {
            return type == typeof(string) || type == typeof(char);
        }

        protected override void OnBind(Type type)
        {
            _type = type;
            
            var value = Property.GetValue()?.ToString();
            
            Context.AddParameter(ref _parameterValue, value, type, type.Name);

            if (type == typeof(char))
            {
                // _parameterValue.
            }

            _prevValue = value;
            
            _parameterValue.ValueChanged += v => UpdateValue(v.ToString());
        }

        protected override void OnValueChanged(object newValue)
        {
            var value = newValue.ToString();
            
            if (value == _prevValue) return;
            
            _parameterValue.SetValue(value);

            _prevValue = value;
        }

        private void UpdateValue(string newValue)
        {
            if (newValue == _prevValue) return;
            
            SetValue(newValue);
        }
    }
}