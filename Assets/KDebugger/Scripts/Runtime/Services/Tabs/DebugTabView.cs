using System;
using KDebugger.Workflow;

namespace KDebugger.Services.Tabs
{
    internal abstract class DebugTabView : DebugBehaviourUI, IDisposable
    {
        public abstract void Setup();
        public abstract void Refresh();
        public abstract void Dispose();
    }
}