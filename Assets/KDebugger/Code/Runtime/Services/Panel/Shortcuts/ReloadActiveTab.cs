using KDebugger.Services.EventBus;

namespace KDebugger.Services.Panel.Shortcuts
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