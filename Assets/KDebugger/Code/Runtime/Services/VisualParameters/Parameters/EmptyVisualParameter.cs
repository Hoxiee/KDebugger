using System;
using KDebugger.Services.VisualParameters.Parameters.Base;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class EmptyVisualParameter : VisualParameterBase
    {
        public override bool CanBind(Type type)
        {
            return false;
        }
    }
}