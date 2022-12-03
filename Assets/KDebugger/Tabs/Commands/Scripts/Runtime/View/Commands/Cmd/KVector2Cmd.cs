using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector2Cmd : KDataBoundCmd
    {
        private KParameterBase _parameterX;
        private KParameterBase _parameterY;

        protected override void OnBind(Type type)
        {
            var value = Property.GetValue();
            
            _parameterX = Context.AddParameter(Convert.ChangeType(value, type), "X", type);
            _parameterY = Context.AddParameter(Convert.ChangeType(value, type), "Y", type);
        }

        protected override void OnValueUpdated(object newValue)
        {
            
        }

        public override bool CanBind(Type type)
        {
            return type == typeof(Vector2) || type == typeof(Vector2Int);
        }
    }
}