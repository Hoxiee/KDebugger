using JetBrains.Annotations;
using KDebugger.Services.EventBus;

// TODO: Change namespaces safely in newer unity version
namespace KDebugger.Services.Panel.Shortcuts
{
    [UsedImplicitly]
    public struct HideDebugPanel : IDebugShortcutEvent
    {
        private IDebugPanel _debugPanel;
        
        public void Execute()
        {
            _debugPanel ??= KDebug.Services.Resolve<IDebugPanel>();

            _debugPanel?.Hide();
        }
    }
}