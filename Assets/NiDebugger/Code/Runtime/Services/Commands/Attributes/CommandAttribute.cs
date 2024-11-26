using System;

namespace NiDebugger.Commands
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class CommandAttribute : Attribute
    {
        public string Alias;
    }
}