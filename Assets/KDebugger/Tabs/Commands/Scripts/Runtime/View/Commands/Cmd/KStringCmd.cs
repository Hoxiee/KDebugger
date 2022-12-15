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
        private object _prevValue;

        private void StringUpdate(string text)
        {
            if (text == _prevValue.ToString()) return;

            UpdateValue(text);
        }

        protected override void OnBind(Type type)
        {
            Context.AddParameter(ref _parameterValue, Property.GetValue(), type, type.Name);

            _parameterValue.ValueChanged += v => StringUpdate(v.ToString());
            _prevValue = _parameterValue.GetValue();
        }

        protected override void OnValueUpdated(object newValue)
        {
            UpdateValue(newValue);
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(string) || type == typeof(char);
        }
    }
}