using KDebugger.Plugins.UnityTweens2;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Components
{
    [RequireComponent(typeof(CanvasGroup))]
    public class UIContainer : DebugBehaviourUI
    {
        public bool IsVisible => gameObject.activeSelf;
        public bool IsInvisible => !gameObject.activeSelf;
        
        public CanvasGroup CanvasGroup => _canvasGroup ? _canvasGroup : _canvasGroup = GetComponent<CanvasGroup>();
        
        private CanvasGroup _canvasGroup;
        private KSettings _settings;
        
        protected override void Awaked()
        {
            TryInit();
        }
        
        public void Show()
        {
            ChangeVisibility(true);
        }
        
        public void Hide()
        {
            ChangeVisibility(false);
        }
        
        public void ToggleVisibility()
        {
            ChangeVisibility(!gameObject.activeSelf);
        }
        
        public void ChangeVisibility(bool visible)
        {
            TryInit();
            
            if (_settings.UI.Styling.Animations.Enabled)
            {
                CanvasGroup.alpha = visible ? 1f : 0f;
                
                if (visible)
                {
                    gameObject.SetActive(true);
                    
                    CanvasGroup
                        .TweenCanvasGroupAlpha(1f, _settings.UI.Styling.Animations.AnimationDuration)
                        .SetUseUnscaledTime(true);
                }
                else
                {
                    CanvasGroup
                        .TweenCanvasGroupAlpha(0f, _settings.UI.Styling.Animations.AnimationDuration)
                        .SetOnComplete(() => gameObject.SetActive(false))
                        .SetUseUnscaledTime(true);
                }
            }
            else
            {
                gameObject.SetActive(visible);
            }
        }
        
        private void TryInit()
        {
            if (_settings && CanvasGroup) return;
            
            _settings = KDebug.Services.Resolve<KSettings>();
        }
        
        public static implicit operator Transform(UIContainer container) => container.transform;
        public static implicit operator RectTransform(UIContainer container) => container.transform as RectTransform;
    }
}