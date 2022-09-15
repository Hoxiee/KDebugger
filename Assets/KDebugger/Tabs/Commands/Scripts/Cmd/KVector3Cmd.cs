using System;
using Kato.KDebugger.Tabs.Commands.Context;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands.Cmd
{
    public sealed class KVector3Cmd : KDataBoundCmd
    {
        private KCmdParam _paramX;
        private KCmdParam _paramY;
        private KCmdParam _paramZ;

        protected override void OnBind(Type type)
        {
            _paramX = Context.AddParam("X", typeof(float));
            _paramY = Context.AddParam("Y", typeof(float));
            _paramZ = Context.AddParam("Z", typeof(float));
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