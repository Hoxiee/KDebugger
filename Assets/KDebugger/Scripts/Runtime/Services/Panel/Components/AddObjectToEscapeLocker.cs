using KDebugger.Core;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Components
{
    [AddComponentMenu(MenuPaths.PANEL + "Add Object To Escape Locker")]
    public sealed class AddObjectToEscapeLocker : DebugBehaviour
    {
        [SerializeField] private WorkMode _mode = WorkMode.OnEnableOrDisable;
        
        [Resolve] private DebugPanel _debugPanel;

        protected override void Awaked()
        {
            if (_mode != WorkMode.OnAwakeOrOnDestroy) return;
            
            _debugPanel.AddEscapeLocker(this);
        }

        protected override void Destroyed()
        {
            if (_mode != WorkMode.OnAwakeOrOnDestroy) return;
            
            _debugPanel.RemoveEscapeLocker(this);
        }

        protected override void Enabled()
        {
            if (_mode != WorkMode.OnEnableOrDisable) return;
            
            _debugPanel.AddEscapeLocker(this);
        }

        protected override void Disabled()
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