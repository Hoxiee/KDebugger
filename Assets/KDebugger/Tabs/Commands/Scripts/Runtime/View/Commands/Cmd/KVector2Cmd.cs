using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Tabs.Commands.View.Commands.Context;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector2Cmd : KDataBoundCmd
    {
        private KCmdParam _paramX;
        private KCmdParam _paramY;

        protected override void OnBind(Type type)
        {
            _paramX = Context.AddParam("X", typeof(float));
            _paramY = Context.AddParam("Y", typeof(float));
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