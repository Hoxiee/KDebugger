using KDebugger.Core.ServiceLocator;
using KDebugger.Workflow;

namespace KDebugger.Services.Panel.Components
{
    public sealed class AddObjectToEscapeLocker : DebugBehaviour
    {
        private DebugPanel _debugPanel;
        
        private void Awake()
        {
            _debugPanel = KDebugServices.Resolve<DebugPanel>();
        }
        
        private void OnEnable()
        {
            _debugPanel.AddEscapeLocker(this);
        }
        
        private void OnDisable()
        {
            _debugPanel.RemoveEscapeLocker(this);
        }
    }
}