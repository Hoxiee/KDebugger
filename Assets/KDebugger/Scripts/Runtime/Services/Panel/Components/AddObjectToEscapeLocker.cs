using KDebugger.Core;
using KDebugger.Workflow;

namespace KDebugger.Services.Panel.Components
{
    public sealed class AddObjectToEscapeLocker : DebugBehaviour
    {
        private DebugPanel _debugPanel;
        
        private void Awake()
        {
            _debugPanel = KDebug.Services.Resolve<DebugPanel>();
        }
        
        public override void OnEnabled()
        {
            _debugPanel.AddEscapeLocker(this);
        }
        
        public override void OnDisabled()
        {
            _debugPanel.RemoveEscapeLocker(this);
        }
    }
}