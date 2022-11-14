using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Tabs.Commands.View.Commands.Context;
using UnityEngine;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector4Cmd : KDataBoundCmd
    {
        private KCmdParam _paramX;
        private KCmdParam _paramY;
        private KCmdParam _paramZ;
        private KCmdParam _paramW;

        protected override void OnBind(Type type)
        {
            _paramX = Context.AddParam("X", typeof(float));
            _paramY = Context.AddParam("Y", typeof(float));
            _paramZ = Context.AddParam("Z", typeof(float));
            _paramW = Context.AddParam("W", typeof(float));
        }

        protected override void OnValueUpdated(object newValue)
        {
            
        }

        public override bool CanBind(Type type) => type == typeof(Vector4);
    }
}