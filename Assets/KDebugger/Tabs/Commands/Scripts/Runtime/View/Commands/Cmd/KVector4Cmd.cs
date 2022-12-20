using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector4Cmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;
        [SerializeField] private KParameterBase _parameterZ;
        [SerializeField] private KParameterBase _parameterW;

        private Vector4 _prevValue;

        protected override void OnBind(Type type)
        {
            var value = (Vector4)Property.GetValue();
            var parameterType = typeof(float);
            
            Context.AddParameter(ref _parameterX, value.x, parameterType, "X");
            Context.AddParameter(ref _parameterY, value.y, parameterType, "Y");
            Context.AddParameter(ref _parameterZ, value.z, parameterType, "Z");
            Context.AddParameter(ref _parameterW, value.w, parameterType, "W");

            _parameterX.ValueChanged += v => UpdateVector();
            _parameterY.ValueChanged += v => UpdateVector();
            _parameterZ.ValueChanged += v => UpdateVector();
            _parameterW.ValueChanged += v => UpdateVector();

            _prevValue = GetVector4Value();
        }

        protected override void OnValueUpdated(object newValue)
        {
            var value = (Vector4)newValue;

            Debug.Log($"{value.ToString()}   ///   {_prevValue.ToString()}");
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            _parameterX.SetValue(value.x);
            _parameterY.SetValue(value.y);
            _parameterZ.SetValue(value.z);
            _parameterW.SetValue(value.w);
            
            _prevValue = value;
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(Vector4);
        }

        private void UpdateVector()
        {
            var value = GetVector4Value();
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            UpdateValue(value);
        }

        private Vector4 GetVector4Value()
        {
            return new Vector4(
                Convert.ToSingle(_parameterX.GetValue()), 
                Convert.ToSingle(_parameterY.GetValue()),
                Convert.ToSingle(_parameterZ.GetValue()),
                Convert.ToSingle(_parameterW.GetValue()));
        }
    }
}