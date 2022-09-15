using System;
using System.Globalization;
using Kato.KDebugger.Runtime.Utility;
using Kato.KDebugger.Tabs.Commands.Context;

namespace Kato.KDebugger.Tabs.Commands.Cmd
{
    public sealed class KNumberCmd : KDataBoundCmd
    {
        private KCmdParam _paramValue;

        private Type _type;
        private string _prevValue;

        private void UpdateNumber(object newValue)
        {
            if (newValue.ToString() == _prevValue) return;

            try
            {
                var number = Convert.ChangeType(newValue, _type, CultureInfo.CreateSpecificCulture("es-ES"));
                
                UpdateValue(number);
                
                _prevValue = newValue.ToString();
            }
            catch
            {
                _paramValue.Value = _prevValue;
            }
        }

        protected override void OnBind(Type type)
        {
            _paramValue = Context.AddParam("Value", type);

            _paramValue.ValueChanged += UpdateNumber;

            _type = type;
            _prevValue = _paramValue.Value;
        }

        protected override void OnValueUpdated(object newValue)
        {
            var value = Convert.ToDecimal(newValue).ToString(CultureInfo.CreateSpecificCulture("es-ES"));
            
            _paramValue.Value = _prevValue;
            _prevValue = value;
        }

        public override bool CanBind(Type type)
        {
            return KNumberTypesUtility.IsInteger(type) || KNumberTypesUtility.IsDecimal(type);
        }
    }
}