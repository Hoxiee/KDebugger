using System;
using KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector4Cmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;
        [SerializeField] private KParameterBase _parameterZ;
        [SerializeField] private KParameterBase _parameterW;

        private Vector4 _prevValue;

        public override bool CanBind(Type type)
        {
            return type == typeof(Vector4);
        }

        protected override void OnBind(Type type)
        {
            var value = (Vector4) Property.GetValue();
            var parameterType = typeof(float);

            Context.AddParameter(ref _parameterX, value.x, parameterType, "X");
            Context.AddParameter(ref _parameterY, value.y, parameterType, "Y");
            Context.AddParameter(ref _parameterZ, value.z, parameterType, "Z");
            Context.AddParameter(ref _parameterW, value.w, parameterType, "W");

            _parameterX.ValueChanged += UpdateValue;
            _parameterY.ValueChanged += UpdateValue;
            _parameterZ.ValueChanged += UpdateValue;
            _parameterW.ValueChanged += UpdateValue;

            _prevValue = value;
        }

        protected override void OnValueChanged(object newValue)
        {
            var value = (Vector4)newValue;
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            _parameterX.SetValue(value.x);
            _parameterY.SetValue(value.y);
            _parameterZ.SetValue(value.z);
            _parameterZ.SetValue(value.w);
        }

        private void UpdateValue(object newValue)
        {
            var value = GetVectorValueFromParameters();
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            SetValue(value);
            
            _prevValue = value;
        }

        private Vector4 GetVectorValueFromParameters()
        {
            var x = Convert.ToSingle(_parameterX.GetValue());
            var y = Convert.ToSingle(_parameterY.GetValue());
            var z = Convert.ToSingle(_parameterZ.GetValue());
            var w = Convert.ToSingle(_parameterW.GetValue());
            
            return new Vector4(x, y, z, w);
        }
    }
}