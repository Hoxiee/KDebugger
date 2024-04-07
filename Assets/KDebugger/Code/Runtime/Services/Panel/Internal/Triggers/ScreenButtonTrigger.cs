using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Services.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal.Triggers
{
    [DisallowMultipleComponent]
    public sealed class ScreenButtonTrigger : OpenPanelTrigger
    {
        [SerializeField] private Button _button;
        [SerializeField] private DraggableRect _draggable;

        public override bool IsEnable()
        {
            return (Settings.UI.OpenTrigger.SelectedTypes & 
                    KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.ScreenButton) != 0;
        }

        protected override void Configure()
        {
            Container.CanvasGroup.alpha = Settings.UI.OpenTrigger.Configs.ScreenButton.Alpha;
            _draggable.Interactable = Settings.UI.OpenTrigger.Configs.ScreenButton.Draggable;
            _draggable.Restriction = Settings.UI.OpenTrigger.Configs.ScreenButton.Strict
                ? DraggableRect.DraggableRestriction.Strict
                : DraggableRect.DraggableRestriction.None;
            
            RectTransform.offsetMin = new Vector2(
                Settings.UI.OpenTrigger.Configs.ScreenButton.Indent, Settings.UI.OpenTrigger.Configs.ScreenButton.Indent);
            RectTransform.offsetMax = new Vector2(
                -Settings.UI.OpenTrigger.Configs.ScreenButton.Indent, -Settings.UI.OpenTrigger.Configs.ScreenButton.Indent);
            
            var half = new Vector2(Container.RectTransform.sizeDelta.x, Container.RectTransform.sizeDelta.y) / 2;
            switch (Settings.UI.OpenTrigger.Configs.ScreenButton.Alignment)
            {
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.TopLeft:
                    Container.RectTransform.SetAnchor(AnchorPresets.TopLeft);
                    Container.RectTransform.anchoredPosition = new Vector2(half.x, -half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.TopCenter:
                    Container.RectTransform.SetAnchor(AnchorPresets.TopCenter);
                    Container.RectTransform.anchoredPosition = new Vector2(0, -half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.TopRight:
                    Container.RectTransform.SetAnchor(AnchorPresets.TopRight);
                    Container.RectTransform.anchoredPosition = new Vector2(-half.x, -half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.MiddleLeft:
                    Container.RectTransform.SetAnchor(AnchorPresets.MiddleLeft);
                    Container.RectTransform.anchoredPosition = new Vector2(half.x, 0);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.MiddleCenter:
                    Container.RectTransform.SetAnchor(AnchorPresets.MiddleCenter);
                    Container.RectTransform.anchoredPosition = Vector2.zero;
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.MiddleRight:
                    Container.RectTransform.SetAnchor(AnchorPresets.MiddleRight);
                    Container.RectTransform.anchoredPosition = new Vector2(-half.x, 0);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.BottomLeft:
                    Container.RectTransform.SetAnchor(AnchorPresets.BottomLeft);
                    Container.RectTransform.anchoredPosition = new Vector2(half.x, half.y); 
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.BottomCenter:
                    Container.RectTransform.SetAnchor(AnchorPresets.BottomCenter);
                    Container.RectTransform.anchoredPosition = new Vector2(0, half.y);
                    break;
                case KSettings.UISettings.OpenTriggerSettings.TriggerPosition.BottomRight:
                    Container.RectTransform.SetAnchor(AnchorPresets.BottomRight);
                    Container.RectTransform.anchoredPosition = new Vector2(-half.x, half.y);
                    break;
            }
        }

        protected override void Bind()
        {
            _button.onClick.AddListener(OnShowPanel);
        }

        protected override void Dispose()
        {
            _button.onClick.RemoveListener(OnShowPanel);
        }
    }
}