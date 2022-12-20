using System;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;

namespace KDebugger.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KEnumCmd : KDataBoundCmd
    {
        public override bool CanBind(Type type)
        {
            return type.IsEnum;
        }

        protected override void OnBind(Type type)
        {
            
        }

        protected override void OnValueChanged(object newValue)
        {
            
        }
    }
}