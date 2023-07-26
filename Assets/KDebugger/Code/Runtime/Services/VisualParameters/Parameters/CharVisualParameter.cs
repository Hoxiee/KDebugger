using System;
using KDebugger.Services.VisualParameters.Parameters.Base;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class CharVisualParameter : VisualParameterBase<char>
    {
        public override bool CanBind(Type type)
        {
            return type == typeof(char);
        }

        protected override void OnSetup(Type specificType)
        {
            
        }

        protected override void OnVisualize(char value)
        {
            
        }
    }
}