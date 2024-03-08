using System;
using System.Runtime.CompilerServices;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Components
{
    [DisallowMultipleComponent]
    public class DebugPopupWindow : DebugBehaviourUI
    {
        [Title("General")]
        [SerializeField] private RectTransform _container;
        
        [Title("Config")]
        [SerializeField] private Color _blockerColor = Color.black / 2;
        
        [Title("Components")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private TextMeshProUGUI _title;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IDebugPanel _debugPanel;
        
        public event Action WindowShown;
        public event Action WindowHidden;
        
        private CanvasGroup _containerCanvasGroup;
        private UIUtility.Blocker _blocker;

        public RectTransform Container => _container;
        
        protected override void Awaked()
        {
            _containerCanvasGroup = _container.GetComponent<CanvasGroup>();
            
            _closeButton.onClick.AddListener(() => Hide());
            
            _container.gameObject.SetActive(false);

            Debug.Log(_debugPanel);
        }
        
        protected override void Enabled()
        {
            AdjustRect();
            
            ScreenUtility.OrientationChanged += AdjustRect;
        }

        protected override void Disabled()
        {
            Hide(true);
            
            ScreenUtility.OrientationChanged -= AdjustRect;
        }
        
        public void SetTitle(string text)
        {
            _title.SetText(text);
        }

        public virtual void Show(bool skipAnimation = false, bool addToEscapeLocker = true)
        {
            _container.gameObject.SetActive(true);
            
            if (!skipAnimation && _settings.UI.Styling.Animations.Enabled)
            {
                _containerCanvasGroup.alpha = 0f;
                _containerCanvasGroup.TweenCanvasGroupAlpha(1f, _settings.UI.Styling.Animations.AnimationDuration)
                    .SetUseUnscaledTime(true);
            }
            
            _blocker = UIUtility.CreateBlocker(
                _debugPanel.Canvas, RectTransform, () => Hide(), 
                _blockerColor, _settings.UI.Styling.Animations.AnimationDuration);

            if (addToEscapeLocker)
            {
                _debugPanel.AddEscapeLocker(_container, () => Hide());
            }
            
            WindowShown?.Invoke();
        }

        public virtual void Hide(bool skipAnimation = false)
        {
            if (!_container.gameObject.activeSelf)
            {
                _container.gameObject.SetActive(false);
                
                return;
            }

            if (!skipAnimation && _settings.UI.Styling.Animations.Enabled)
            {
                UIUtility.DestroyBlocker(_blocker, _settings.UI.Styling.Animations.AnimationDuration);

                _containerCanvasGroup.TweenCanvasGroupAlpha(0f, _settings.UI.Styling.Animations.AnimationDuration)
                    .SetOnComplete(() =>
                    {
                        _container.gameObject.SetActive(false);

                        WindowHidden?.Invoke();
                    })
                    .SetUseUnscaledTime(true);
            }
            else
            {
                UIUtility.DestroyBlocker(_blocker);

                _container.gameObject.SetActive(false);
                
                WindowHidden?.Invoke();
            }

            _debugPanel.TryRemoveEscapeLocker(_container);
        }

        public void Toggle(bool enable)
        {
            if (enable)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        public void Toggle()
        {
            Toggle(!_container.gameObject.activeSelf);
        }
        
        [MethodImpl(256)]
        private void AdjustRect(ScreenUtility.ScreenOrientation obj)
        {
            AdjustRect();
        }

        [MethodImpl(256)]
        private void AdjustRect()
        {
            if (ScreenUtility.IsPortrait)
            {
                _container.anchorMin = new Vector2(0.05f, 0.5f);
                _container.anchorMax = new Vector2(0.95f, 0.5f);
            }
            else
            {
                _container.anchorMin = new Vector2(0.25f, 0.5f);
                _container.anchorMax = new Vector2(0.75f, 0.5f);
            }
            
            _container.SetLeft(0);
            _container.SetRight(0);
        }
    }
}