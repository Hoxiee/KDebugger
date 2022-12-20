using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class QuaternionCmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;
        [SerializeField] private KParameterBase _parameterZ;
        [SerializeField] private KParameterBase _parameterW;
        
        private Quaternion _prevValue;
        
        protected override void OnBind(Type type)
        {
            var value = (Quaternion)Property.GetValue();
            var parameterType = typeof(float);
            
            Context.AddParameter(ref _parameterX, value.x, parameterType, "X");
            Context.AddParameter(ref _parameterY, value.y, parameterType, "Y");
            Context.AddParameter(ref _parameterZ, value.z, parameterType, "Z");
            Context.AddParameter(ref _parameterW, value.w, parameterType, "W");
            
            _parameterX.ValueChanged += v => UpdateQuaternion();
            _parameterY.ValueChanged += v => UpdateQuaternion();
            _parameterZ.ValueChanged += v => UpdateQuaternion();
            _parameterW.ValueChanged += v => UpdateQuaternion();

            _prevValue = GetQuaternionValue();
        }
        
        protected override void OnValueUpdated(object newValue)
        {
            var value = (Quaternion)newValue;
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            _parameterX.SetValue(value.x);
            _parameterY.SetValue(value.y);
            _parameterZ.SetValue(value.z);
            _parameterW.SetValue(value.w);
            
            _prevValue = value;
        }
        
        public override bool CanBind(Type type)
        {
            return type == typeof(Quaternion);
        }
        
        private void UpdateQuaternion()
        {
            UpdateValue(GetQuaternionValue());
        }
        
        private Quaternion GetQuaternionValue()
        {
            return new Quaternion(
                Convert.ToSingle(_parameterX.GetValue()), 
                Convert.ToSingle(_parameterY.GetValue()),
                Convert.ToSingle(_parameterZ.GetValue()),
                Convert.ToSingle(_parameterW.GetValue()));
        }
    }
}