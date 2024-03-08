using KDebugger.Core;
using KDebugger.Core.Components;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.EventBus;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal.Triggers
{
    [DisallowMultipleComponent]
    public sealed class ScreenButtonTrigger : DebugBehaviourUI
    {
        [SerializeField] private UIContainer _container;
        [SerializeField] private Button _button;
        [SerializeField] private DraggableRect _draggable;
        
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
                            KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.ScreenButton) != 0;

            _container.ChangeVisibility(isEnable);
            
            if (!isEnable) return;
            
            _container.CanvasGroup.alpha = _settings.UI.OpenTrigger.Configs.ScreenButton.Alpha;
            _draggable.Interactable = _settings.UI.OpenTrigger.Configs.ScreenButton.Draggable;
            _draggable.Restriction = _settings.UI.OpenTrigger.Configs.ScreenButton.Strict
                ? DraggableRect.DraggableRestriction.Strict
                : DraggableRect.DraggableRestriction.None;
            
            RectTransform.offsetMin = new Vector2(
                _settings.UI.OpenTrigger.Configs.ScreenButton.Indent, _settings.UI.OpenTrigger.Configs.ScreenButton.Indent);
            RectTransform.offsetMax = new Vector2(
                -_settings.UI.OpenTrigger.Configs.ScreenButton.Indent, -_settings.UI.OpenTrigger.Configs.ScreenButton.Indent);
            
            var half = new Vector2(_container.RectTransform.sizeDelta.x, _container.RectTransform.sizeDelta.y) / 2;
            switch (_settings.UI.OpenTrigger.Configs.ScreenButton.Alignment)
            {
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.TopLeft:
                    _container.RectTransform.SetAnchor(AnchorPresets.TopLeft);
                    _container.RectTransform.anchoredPosition = new Vector2(half.x, -half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.TopCenter:
                    _container.RectTransform.SetAnchor(AnchorPresets.TopCenter);
                    _container.RectTransform.anchoredPosition = new Vector2(0, -half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.TopRight:
                    _container.RectTransform.SetAnchor(AnchorPresets.TopRight);
                    _container.RectTransform.anchoredPosition = new Vector2(-half.x, -half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.MiddleLeft:
                    _container.RectTransform.SetAnchor(AnchorPresets.MiddleLeft);
                    _container.RectTransform.anchoredPosition = new Vector2(half.x, 0);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.MiddleCenter:
                    _container.RectTransform.SetAnchor(AnchorPresets.MiddleCenter);
                    _container.RectTransform.anchoredPosition = Vector2.zero;
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.MiddleRight:
                    _container.RectTransform.SetAnchor(AnchorPresets.MiddleRight);
                    _container.RectTransform.anchoredPosition = new Vector2(-half.x, 0);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.BottomLeft:
                    _container.RectTransform.SetAnchor(AnchorPresets.BottomLeft);
                    _container.RectTransform.anchoredPosition = new Vector2(half.x, half.y); 
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.BottomCenter:
                    _container.RectTransform.SetAnchor(AnchorPresets.BottomCenter);
                    _container.RectTransform.anchoredPosition = new Vector2(0, half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.BottomRight:
                    _container.RectTransform.SetAnchor(AnchorPresets.BottomRight);
                    _container.RectTransform.anchoredPosition = new Vector2(-half.x, half.y);
                    break;
            }
        }
        
        protected override void Started()
        {
            if (_debugPanel == null) return;
            if (_settings.UI.OpenTrigger.SelectedTypes == 0) return;
            
            _button.onClick.AddListener(() => _debugPanel.Show());

            _debugPanel.PanelVisibilityChanged += OnPanelVisibilityChanged;
        }
        
        protected override void Destroyed()
        {
            if (_debugPanel == null) return;
            if (_settings.UI.OpenTrigger.SelectedTypes == 0) return;
            
            _debugPanel.PanelVisibilityChanged -= OnPanelVisibilityChanged;
        }
        
        private void OnPanelVisibilityChanged(bool visible)
        {
            _container.ChangeVisibility(!visible);
        }
    }
}