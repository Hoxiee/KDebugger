using JetBrains.Annotations;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;

namespace KDebugger.Workflow.Shortcuts.Panel
{
    [UsedImplicitly]
    public struct ToggleDebugPanel : IDebugShortcutEvent
    {
        private IDebugPanel _debugPanel;
        
        public void Execute()
        {
            _debugPanel ??= KDebug.Services.Resolve<IDebugPanel>();

            _debugPanel?.ToggleVisibility();
        }
    }
}