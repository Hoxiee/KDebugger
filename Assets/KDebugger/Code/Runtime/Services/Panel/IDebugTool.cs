using System;

namespace KDebugger.Services.Tools
{
    public interface IDebugTool : IDisposable
    {
        public void Setup();
    }
}