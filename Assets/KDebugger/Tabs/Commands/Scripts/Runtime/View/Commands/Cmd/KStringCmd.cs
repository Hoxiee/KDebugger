using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Tabs.Commands.View.Commands.Context;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KStringCmd : KDataBoundCmd
    {
        private KCmdParam _paramValue;
        private string _prevValue;

        private void StringUpdate(string text)
        {
            if (text == _prevValue) return;

            UpdateValue(text);
        }

        protected override void OnBind(Type type)
        {
            _paramValue = Context.AddParam("Value", type);

            _paramValue.ValueChanged += StringUpdate;
            _prevValue = _paramValue.Value;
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