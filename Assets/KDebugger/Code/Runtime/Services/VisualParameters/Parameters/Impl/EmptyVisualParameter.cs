using System;
using KDebugger.Services.VisualParameters.Parameters;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class EmptyVisualParameter : VisualParameter
    {
        public override bool CanBind(Type type)
        {
            return false;
        }
    }
}