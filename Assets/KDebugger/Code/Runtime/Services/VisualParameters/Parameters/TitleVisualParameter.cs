using System;
using KDebugger.Services.VisualParameters.Parameters.Base;
using TMPro;

namespace KDebugger.Services.VisualParameters.Parameters
{
    public sealed class TitleVisualParameter : VisualParameterBase
    {
        public override bool CanBind(Type type)
        {
            return false;
        }
        
        public void Configure(TextAlignmentOptions? alignment = null, FontStyles? fontStyle = null)
        {
            if (alignment.HasValue)
            {
                Label.alignment = alignment.Value;
            }

            if (fontStyle.HasValue)
            {
                Label.fontStyle = fontStyle.Value;
            }
        }
    }
}