using System;

namespace KDebugger.Services.Panel
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DebugToolResourceAttribute : Attribute
    {
        public string Path { get; }

        public DebugToolResourceAttribute(string path)
        {
            Path = path;
        }
    }
}