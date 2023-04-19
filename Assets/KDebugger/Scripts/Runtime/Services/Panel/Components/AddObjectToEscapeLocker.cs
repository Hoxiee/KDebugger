using KDebugger.Core;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Components
{
    [AddComponentMenu(MenuPaths.PANEL + "Add Object To Escape Locker")]
    public sealed class AddObjectToEscapeLocker : DebugBehaviour
    {
        [SerializeField] private WorkMode _mode = WorkMode.OnEnableOrDisable;
        
        private DebugPanel _debugPanel;
        
        private void Awake()
        {
            _debugPanel = KDebug.Services.Resolve<DebugPanel>();
            
            if (_mode != WorkMode.OnAwakeOrOnDestroy) return;
            
            _debugPanel.AddEscapeLocker(this);
        }
        
        private void OnDestroy()
        {
            if (_mode != WorkMode.OnAwakeOrOnDestroy) return;
            
            _debugPanel.RemoveEscapeLocker(this);
        }
        
        public override void OnEnabled()
        {
            if (_mode != WorkMode.OnEnableOrDisable) return;
            
            _debugPanel.AddEscapeLocker(this);
        }
        
        public override void OnDisabled()
        {
            if (_mode != WorkMode.OnEnableOrDisable) return;
            
            _debugPanel.RemoveEscapeLocker(this);
        }
        
        private enum WorkMode
        {
            OnEnableOrDisable,
            OnAwakeOrOnDestroy,
        }
    }
}