using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Services.Settings;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Base.Container
{
    [RequireComponent(typeof(CanvasGroup))]
    public class UIContainer : DebugBehaviour
    {
        public bool IsVisible => gameObject.activeSelf;
        public bool IsInvisible => !gameObject.activeSelf;
        
        public CanvasGroup CanvasGroup { get; private set; }
        
        private KSettings _settings;
        
        private void Awake()
        {
            _settings = KDebugServices.Resolve<KSettings>();
            
            CanvasGroup = GetComponent<CanvasGroup>();
        }
        
        public void Visible()
        {
            ChangeVisibility(true);
        }
        
        public void Invisible()
        {
            ChangeVisibility(false);
        }
        
        public void ToggleVisibility()
        {
            ChangeVisibility(!gameObject.activeSelf);
        }
        
        public void ChangeVisibility(bool visible)
        {
            if (_settings.UI.EnableAnimations)
            {
                CanvasGroup
                    .TweenCanvasGroupAlpha(visible ? 1f: 0f, _settings.UI.AnimationDuration)
                    .SetOnComplete(() => gameObject.SetActive(visible))
                    .SetUseUnscaledTime(true);
            }
            else
            {
                gameObject.SetActive(visible);
            }
        }
    }
}