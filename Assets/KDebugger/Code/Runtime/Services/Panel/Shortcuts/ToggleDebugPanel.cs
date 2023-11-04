using JetBrains.Annotations;
using KDebugger.Services.EventBus;

namespace KDebugger.Services.Panel.Shortcuts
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