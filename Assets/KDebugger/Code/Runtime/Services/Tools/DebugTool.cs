using System;

namespace KDebugger.Services.Tools
{
    public abstract class DebugTool : IDisposable
    {
        public void Setup()
        {
            OnSetup();
        }
        
        public void Dispose()
        {
            OnDispose();
        }

        protected abstract void OnSetup();
        protected abstract void OnDispose();
    }
}