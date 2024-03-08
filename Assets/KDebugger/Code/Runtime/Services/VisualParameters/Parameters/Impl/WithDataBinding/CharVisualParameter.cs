using System;

namespace KDebugger.Services.VisualParameters.Parameters.Impl.WithDataBinding
{
    public class CharVisualParameter : VisualParameter<char>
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