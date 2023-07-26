using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Logger;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Components
{
    [AddComponentMenu(MenuPaths.PANEL + "Escape Lockers/Add Target GameObject To Escape Locker")]
    public sealed class AddTargetGameObjectToEscapeLocker : DebugBehaviour
    {
        [SerializeField] private WorkMode _mode = WorkMode.OnEnableAndDisable;

        [Space]
        [SerializeField, Required] private GameObject _target;
        
        [Resolve] private IDebugLogger _logger;
        [Resolve] private IDebugPanel _debugPanel;
        
        protected override void Awaked()
        {
            if (_mode != WorkMode.OnAwakeAndOnDestroy) return;
            
            _debugPanel ??= GetComponentInParent<IDebugPanel>();
            
            _debugPanel.AddEscapeLocker(_target, () => _target.SetActive(false));
        }
        
        protected override void Destroyed()
        {
            if (_mode != WorkMode.OnAwakeAndOnDestroy) return;
            
            _debugPanel.TryRemoveEscapeLocker(_target);
        }
        
        protected override void Enabled()
        {
            if (_mode != WorkMode.OnEnableAndDisable) return;
            
            _debugPanel ??= GetComponentInParent<IDebugPanel>();
            
            _debugPanel.AddEscapeLocker(_target, () => _target.SetActive(false));
        }
        
        protected override void Disabled()
        {
            if (_mode != WorkMode.OnEnableAndDisable) return;
            
            _debugPanel.TryRemoveEscapeLocker(_target);
        }
        
        private enum WorkMode
        {
            OnEnableAndDisable,
            OnAwakeAndOnDestroy,
        }
    }
}