using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    public abstract class OpenPanelTrigger : DebugBehaviourUI
    {
        [Tooltip("If not using an icon, leave the field empty.")]
        [SerializeField] private Image _icon;
        
        [ThemeEntrySelector]
        [SerializeField] private string _iconThemeKey = "Panel / Open Button / Icon";
        
        [Space]
        [SerializeField] private UIContainer _container;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IEventBus _eventBus;

        private IDebugPanel _debugPanel;
        
        [PublicAPI]
        public Image Icon => _icon;
        
        protected UIContainer Container => _container;
        protected KSettings Settings => _settings;
        protected IEventBus EventBus => _eventBus;
        
        private bool _iconOverriden;
        
        [PublicAPI]
        public void SetIcon(Sprite icon)
        {
            if (!_icon) return;
            
            _icon.sprite = icon;

            _iconOverriden = true;
        }
        
        [PublicAPI]
        public void SetDefaultIcon()
        {
            if (!_icon) return;
            
            if (KBootSettings.ThemeDatabase.CurrentTheme.TryGetBinder<Image_ColorWithSpriteBinder>(
                    _iconThemeKey, out var binder))
            {
                _icon.sprite = binder.Sprite;
            }
            
            _iconOverriden = false;
        }
        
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
            
            Configure();
            
            _debugPanel.ActiveOpenTriggers.Add(this);
        }
        
        protected override void Started()
        {
            if (_debugPanel == null) return;
            if (_settings.UI.OpenTrigger.SelectedTypes == 0) return;
            
            Bind();

            _debugPanel.PanelVisibilityChanged += OnPanelVisibilityChanged;
            
            KBootSettings.ThemeDatabase.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged(Theme theme)
        {
            if (_iconOverriden) return;
            
            SetDefaultIcon();
        }
        
        protected override void Destroyed()
        {
            if (_debugPanel == null) return;
            if (_settings.UI.OpenTrigger.SelectedTypes == 0) return;
            
            Dispose();
            
            _debugPanel.PanelVisibilityChanged -= OnPanelVisibilityChanged;
            
            KBootSettings.ThemeDatabase.ThemeChanged -= OnThemeChanged;
        }

        protected void OnShowPanel()
        {
            _debugPanel.Show();
        }

        private void OnPanelVisibilityChanged(bool visible)
        {
            _container.ChangeVisibility(!visible);
        }
        
        protected abstract void Configure();
        protected abstract void Bind();
        protected abstract void Dispose();
        
    }
}