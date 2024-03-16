using KDebugger.Core.ServiceLocator;
using KDebugger.Workflow;

namespace KDebugger.Services.Panel.Tabs
{
    internal abstract class DebugTabView<T> : DebugBehaviourUI where T : DebugTab
    {
        public bool IsSetup { get; private set; }
        
        protected T Tab { get; private set; }
        
        public void Setup(T tab)
        {
            if (IsSetup) return;
            
            Tab = tab;
            
            this.EnsureServicesWithAttributes();
            OnSetup();

            IsSetup = true;
        }

        protected abstract void OnSetup();
        protected abstract void Dispose();
        
        public abstract void Refresh();
        
        protected override void Destroyed()
        {
            if (!IsSetup) return;
            
            Dispose();
        }
    }
}