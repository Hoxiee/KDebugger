using System;

namespace NiDebugger.VContainer
{
    public interface IInjectParameter
    {
        bool Match(Type parameterType, string parameterName);
        object GetValue(IObjectResolver resolver);
    }
}