using System;
using System.Globalization;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Utility;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KNumberCmd : KDataBoundCmd
    {
        private KParameterBase _parameterValue;

        private Type _type;
        private object _prevValue;

        private void UpdateNumber(object newValue)
        {
            if (!KNumberTypesUtility.IsNumber(newValue.GetType())) return;
            
            try
            {
                var number = Convert.ChangeType(newValue, _type, CultureInfo.CurrentCulture);
                
                UpdateValue(number);
                
                _prevValue = number;
            }
            catch
            {
                _parameterValue.SetValue(_prevValue);
            }
        }

        protected override void OnBind(Type type)
        {
            _type = type;

            _parameterValue = Context.AddParameter(Property.GetValue(), type.Name, type);

            _parameterValue.ValueChanged += UpdateNumber;

            _prevValue = _parameterValue.GetValue();
        }

        protected override void OnValueUpdated(object newValue)
        {
            var value = Convert.ToDecimal(newValue).ToString(CultureInfo.CurrentCulture);

            _parameterValue.SetValue(_prevValue);
            _prevValue = value;
        }

        public override bool CanBind(Type type)
        {
            return KNumberTypesUtility.IsNumber(type);
        }
    }
}