using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Logger;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Components
{
    [AddComponentMenu(MenuPaths.PANEL + "Escape Lockers/Add GameObject To Escape Locker")]
    public sealed class AddGameObjectToEscapeLocker : DebugBehaviour
    {
        [SerializeField] private WorkMode _mode = WorkMode.OnEnableAndDisable;
        
        [Resolve] private IDebugLogger _logger;
        [Resolve] private IDebugPanel _debugPanel;

        protected override void Awaked()
        {
            if (_mode != WorkMode.OnAwakeAndOnDestroy) return;
                 
            _debugPanel ??= GetComponentInParent<IDebugPanel>();
            
            _debugPanel.AddEscapeLocker(gameObject, () => gameObject.SetActive(false));
        }

        // protected override void Awaked()
        // {
        //     if (_mode != WorkMode.OnAwakeAndOnDestroy) return;
        //     
        //     _debugPanel ??= GetComponentInParent<IDebugPanel>();
        //     
        //     _debugPanel.AddEscapeLocker(gameObject);
        // }
        //
        // protected override void Destroyed()
        // {
        //     if (_mode != WorkMode.OnAwakeAndOnDestroy) return;
        //     
        //     _debugPanel.RemoveEscapeLocker(gameObject);
        // }
        //
        // protected override void Enabled()
        // {
        //     if (_mode != WorkMode.OnEnableAndDisable) return;
        //     
        //     _debugPanel ??= GetComponentInParent<IDebugPanel>();
        //     
        //     _debugPanel.AddEscapeLocker(gameObject);
        // }
        //
        // protected override void Disabled()
        // {
        //     if (_mode != WorkMode.OnEnableAndDisable) return;
        //     
        //     _debugPanel.RemoveEscapeLocker(gameObject);
        // }
        
        private enum WorkMode
        {
            OnEnableAndDisable,
            OnAwakeAndOnDestroy,
        }
    }
}