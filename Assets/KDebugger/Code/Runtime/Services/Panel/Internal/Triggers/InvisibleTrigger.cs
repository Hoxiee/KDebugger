using KDebugger.Core.Components;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.ShizoExtensions.Base;
using KDebugger.Services.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    public sealed class InvisibleTrigger : OpenPanelTrigger
    {
        [SerializeField] private AdvancedButton _button;
        [SerializeField] private Image _icon;

        public Sprite Icon
        {
            set => _icon.sprite = value;
        }
        
        public override bool IsEnable()
        {
            return (Settings.UI.OpenTrigger.SelectedTypes & 
                    KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.InvisibleTrigger) != 0;
        }

        protected override void Configure()
        {
            _icon.color = _icon.color.WithA(Settings.UI.OpenTrigger.Configs.InvisibleTrigger.Alpha);
            
            _button.mode = Settings.UI.OpenTrigger.Configs.InvisibleTrigger.Mode;
            _button.clickCount = Settings.UI.OpenTrigger.Configs.InvisibleTrigger.ClickCount;
            _button.pressDuration = Settings.UI.OpenTrigger.Configs.InvisibleTrigger.PressDuration;
            
            Container.RectTransform.sizeDelta = Vector2.one * Settings.UI.OpenTrigger.Configs.InvisibleTrigger.Size;
            
            var half = new Vector2(Container.RectTransform.sizeDelta.x, Container.RectTransform.sizeDelta.y) / 2;
            switch (Settings.UI.OpenTrigger.Configs.InvisibleTrigger.Alignment)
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
            _button.onSuccess.AddListener(OnShowPanel);
        }

        protected override void Dispose()
        {
            _button.onSuccess.RemoveListener(OnShowPanel);
        }
    }
}