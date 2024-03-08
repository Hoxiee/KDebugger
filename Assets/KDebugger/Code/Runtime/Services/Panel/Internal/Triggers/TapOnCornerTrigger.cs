using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    public sealed class TapOnCornerTrigger : DebugBehaviourUI
    {
        [SerializeField] private UIContainer _container;
        [SerializeField] private Button _button;

        [Resolve] private KSettings _settings;
        [Resolve] private IEventBus _eventBus;

        private IDebugPanel _debugPanel;

        protected override void Awaked()
        {
            _debugPanel = GetComponentInParent<IDebugPanel>();

            if (_debugPanel == null)
            {
                KDebug.LogError("Open Button should be a child of DebugPanel", "Debug Panel");

                return;
            }

            var isEnable = (_settings.UI.OpenTrigger.SelectedTypes &
                            KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.TapOnCorner) != 0;

            _container.ChangeVisibility(isEnable);

            if (!isEnable) return;
            
            
        }
    }
}