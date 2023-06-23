using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components.Drag;
using KDebugger.Services.EventBus;
using KDebugger.Services.Logger;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    public sealed class PanelOpenButton : DebugBehaviourUI
    {
        [SerializeField] private UIContainer _container;
        [SerializeField] private Button _button;
        [SerializeField] private DraggableRect _draggable;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IEventBus _eventBus;
        [Resolve] private IDebugLogger _logger;
        
        private IDebugPanel _debugPanel;
        
        protected override void Awaked()
        {
            _debugPanel = GetComponentInParent<IDebugPanel>();
            
            if (_debugPanel == null)
            {
                _logger.LogError("Open Button should be a child of DebugPanel");
                
                return;
            }
            
            if (Application.isMobilePlatform)
            {
                _container.ChangeVisibility(_settings.UI.OpeningButton.AutoEnableOnMobile || _settings.UI.OpeningButton.Enabled);
            }
            else
            {
                _container.ChangeVisibility(_settings.UI.OpeningButton.Enabled);
                
                if (!_settings.UI.OpeningButton.Enabled) return;
            }
            
            _container.CanvasGroup.alpha = _settings.UI.OpeningButton.Alpha;
            _draggable.Interactable = _settings.UI.OpeningButton.Draggable;
            _draggable.Restriction = _settings.UI.OpeningButton.Strict
                ? DraggableRect.DraggableRestriction.Strict
                : DraggableRect.DraggableRestriction.None;
            
            RectTransform.offsetMin = new Vector2(_settings.UI.OpeningButton.Indent, _settings.UI.OpeningButton.Indent);
            RectTransform.offsetMax = new Vector2(-_settings.UI.OpeningButton.Indent, -_settings.UI.OpeningButton.Indent);
            
            var half = new Vector2(_container.RectTransform.sizeDelta.x, _container.RectTransform.sizeDelta.y) / 2;
            switch (_settings.UI.OpeningButton.Alignment)
            {
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.TopLeft:
                    _container.RectTransform.SetAnchor(AnchorPresets.TopLeft);
                    _container.RectTransform.anchoredPosition = new Vector2(half.x, -half.y);
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.TopCenter:
                    _container.RectTransform.SetAnchor(AnchorPresets.TopCenter);
                    _container.RectTransform.anchoredPosition = new Vector2(0, -half.y);
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.TopRight:
                    _container.RectTransform.SetAnchor(AnchorPresets.TopRight);
                    _container.RectTransform.anchoredPosition = new Vector2(-half.x, -half.y);
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.MiddleLeft:
                    _container.RectTransform.SetAnchor(AnchorPresets.MiddleLeft);
                    _container.RectTransform.anchoredPosition = new Vector2(half.x, 0);
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.MiddleCenter:
                    _container.RectTransform.SetAnchor(AnchorPresets.MiddleCenter);
                    _container.RectTransform.anchoredPosition = Vector2.zero;
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.MiddleRight:
                    _container.RectTransform.SetAnchor(AnchorPresets.MiddleRight);
                    _container.RectTransform.anchoredPosition = new Vector2(-half.x, 0);
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.BottomLeft:
                    _container.RectTransform.SetAnchor(AnchorPresets.BottomLeft);
                    _container.RectTransform.anchoredPosition = new Vector2(half.x, half.y); 
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.BottomCenter:
                    _container.RectTransform.SetAnchor(AnchorPresets.BottomCenter);
                    _container.RectTransform.anchoredPosition = new Vector2(0, half.y);
                    break;
                case KSettings.UISettings.OpeningButtonSettings.ButtonPosition.BottomRight:
                    _container.RectTransform.SetAnchor(AnchorPresets.BottomRight);
                    _container.RectTransform.anchoredPosition = new Vector2(-half.x, half.y);
                    break;
            }
        }
        
        protected override void Started()
        {
            if (_debugPanel == null) return;
            if (!_settings.UI.OpeningButton.Enabled) return;
            
            _button.onClick.AddListener(() => _debugPanel.Show());

            _debugPanel.PanelVisibilityChanged += OnPanelVisibilityChanged;
        }
        
        protected override void Destroyed()
        {
            if (_debugPanel == null) return;
            if (!_settings.UI.OpeningButton.Enabled) return;
            
            _debugPanel.PanelVisibilityChanged -= OnPanelVisibilityChanged;
        }
        
        private void OnPanelVisibilityChanged(bool visible)
        {
            _container.ChangeVisibility(!visible);
        }
    }
}