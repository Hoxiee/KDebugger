using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector3Cmd : KDataBoundCmd
    {
        private KParameterBase _parameterX;
        private KParameterBase _parameterY;
        private KParameterBase _parameterZ;

        protected override void OnBind(Type type)
        {
            var value = Property.GetValue();
            
            _parameterX = Context.AddParameter(Convert.ChangeType(value, type), "X", type);
            _parameterY = Context.AddParameter(Convert.ChangeType(value, type), "Y", type);
            _parameterZ = Context.AddParameter(Convert.ChangeType(value, type), "Z", type);
        }

        protected override void OnValueUpdated(object newValue)
        {
            
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(Vector3) || type == typeof(Vector3Int);
        }
    }
}