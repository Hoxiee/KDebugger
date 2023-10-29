using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;

namespace KDebugger.Workflow.Shortcuts.Panel
{
    public struct ReloadActiveTab : IDebugShortcutEvent
    {
        private IDebugPanel _debugPanel;
        
        public void Execute()
        {
            _debugPanel ??= KDebug.Services.Resolve<IDebugPanel>();
            
            _debugPanel?.Tabs.ReloadActiveTab();
        }
    }
}