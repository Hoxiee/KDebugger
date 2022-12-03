using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KEnumCmd : KDataBoundCmd
    {
        protected override void OnBind(Type type)
        {
            
        }

        protected override void OnValueUpdated(object newValue)
        {
            
        }

        public override bool CanBind(Type type)
        {
            return type.IsEnum;
        }
    }
}