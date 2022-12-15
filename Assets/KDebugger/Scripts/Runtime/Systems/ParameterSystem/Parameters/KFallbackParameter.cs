using System;
using KDebugger.Systems.ParameterSystem.Parameters.Base;

namespace KDebugger.Systems.ParameterSystem.Parameters
{
    public sealed class KFallbackParameter : KParameterBase
    {
        public override void Setup(object defaultValue = null, Type type = null, string label = null)
        {
            if (!string.IsNullOrEmpty(label))
            {
                Label = label;
            }
        }

        public override bool CanBind(Type type)
        {
            return false;
        }

        public override object GetValue()
        {
            return null;
        }

        public override void SetValue(object newValue, bool silent = false)
        {
            
        }
    }
}