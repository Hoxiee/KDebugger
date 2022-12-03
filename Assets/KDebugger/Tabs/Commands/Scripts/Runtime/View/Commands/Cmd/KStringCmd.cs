using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KStringCmd : KDataBoundCmd
    {
        private KParameterBase _parameterValue;

        private Type _type;
        private object _prevValue;

        private void StringUpdate(string text)
        {
            if (text == _prevValue.ToString()) return;

            UpdateValue(text);
        }

        protected override void OnBind(Type type)
        {
            _parameterValue = Context.AddParameter(Property.GetValue(), type.Name, type);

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