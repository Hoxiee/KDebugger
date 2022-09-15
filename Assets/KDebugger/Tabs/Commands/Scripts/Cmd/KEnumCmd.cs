using System;

namespace Kato.KDebugger.Tabs.Commands.Cmd
{
    public sealed class KEnumCmd : KDataBoundCmd
    {
        protected override void OnBind(Type type)
        {
            
        }

        protected override void OnValueUpdated(object newValue)
        {
            
        }

        public override bool CanBind(Type type) => type.IsEnum;
    }
}