using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Panel.Internal
{
    public abstract class OpenPanelTrigger : DebugBehaviourUI
    {
        [SerializeField] private UIContainer _container;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IEventBus _eventBus;

        private IDebugPanel _debugPanel;

        protected UIContainer Container => _container;
        protected KSettings Settings => _settings;
        protected IEventBus EventBus => _eventBus;
        
        protected override void Awaked()
        {
            _debugPanel = GetComponentInParent<IDebugPanel>();

            if (_debugPanel == null)
            {
                KDebug.LogError("Open Button should be a child of DebugPanel", "Debug Panel");

                return;
            }

            _settings = KDebug.Services.Resolve<KSettings>();
            _eventBus = KDebug.Services.Resolve<IEventBus>();
            
            var isEnable = IsEnable();

            _container.ChangeVisibility(isEnable);
            
            if (!isEnable) return;
            
            Configure();
            
            _debugPanel.ActiveTriggers.Add(this);
        }
        
        protected override void Started()
        {
            if (_debugPanel == null) return;
            if (_settings.UI.OpenTrigger.SelectedTypes == 0) return;
            
            Bind();

            _debugPanel.PanelVisibilityChanged += OnPanelVisibilityChanged;
        }
        
        protected override void Destroyed()
        {
            if (_debugPanel == null) return;
            if (_settings.UI.OpenTrigger.SelectedTypes == 0) return;
            
            Dispose();
            
            _debugPanel.PanelVisibilityChanged -= OnPanelVisibilityChanged;
        }
        
        private void OnPanelVisibilityChanged(bool visible)
        {
            _container.ChangeVisibility(!visible);
        }

        protected void OnShowPanel()
        {
            _debugPanel.Show();
        }

        public abstract bool IsEnable();
        
        protected abstract void Configure();
        protected abstract void Bind();
        protected abstract void Dispose();
        
    }
}