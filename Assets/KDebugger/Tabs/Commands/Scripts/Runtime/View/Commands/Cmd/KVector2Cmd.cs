using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector2Cmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;

        protected override void OnBind(Type type)
        {
            var value = Convert.ChangeType(Property.GetValue(), type);
            var parameterType = type == typeof(Vector2Int) ? typeof(int) : typeof(float);
            
            Context.AddParameter(ref _parameterX, value, parameterType, "X");
            Context.AddParameter(ref _parameterY, value, parameterType, "Y");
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