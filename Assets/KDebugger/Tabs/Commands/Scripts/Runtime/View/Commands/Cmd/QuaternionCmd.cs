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

        protected override void OnBind(Type type)
        {
            var value = Convert.ChangeType(Property.GetValue(), type);
            var parameterType = typeof(float);
            
            Context.AddParameter(ref _parameterX, value, parameterType, "X");
            Context.AddParameter(ref _parameterY, value, parameterType, "Y");
            Context.AddParameter(ref _parameterZ, value, parameterType, "Z");
            Context.AddParameter(ref _parameterW, value, parameterType, "W");
        }

        protected override void OnValueUpdated(object newValue)
        {
            
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(Quaternion);
        }
    }
}