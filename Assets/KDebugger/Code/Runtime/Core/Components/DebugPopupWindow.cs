using System;
using System.Runtime.CompilerServices;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Tweening;
using KDebugger.Workflow;
using NiGames.Essentials;
using NiGames.Essentials.Helpers;
using NiGames.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ScreenOrientation = NiGames.Essentials.ScreenOrientation;
using TimeKind = KDebugger.Tweening.TimeKind;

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
        private Blocker _blocker;

        public RectTransform Container => _container;
        
        protected override void Awaked()
        {
            _containerCanvasGroup = _container.GetComponent<CanvasGroup>();
            
            _closeButton.onClick.AddListener(() => Hide());
            
            _container.gameObject.SetActive(false);
        }
        
        protected override void Enabled()
        {
            AdjustRect();
            
            ScreenHelper.OrientationChanged += AdjustRect;
        }

        protected override void Disabled()
        {
            Hide(true);
            
            ScreenHelper.OrientationChanged -= AdjustRect;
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
                this.CreateTween(0f, 1f, _settings.UI.Styling.Animations.AnimationDuration)
                    .WithTimeKind(TimeKind.UnscaledTime)
                    .Run(_containerCanvasGroup, (v, target) => target.alpha = v);
            }

            _blocker = new Blocker(_debugPanel.Canvas, RectTransform, () => Hide(),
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
                _blocker.Dispose(_settings.UI.Styling.Animations.AnimationDuration);
                
                this.CreateTween(_containerCanvasGroup.alpha, 0f, _settings.UI.Styling.Animations.AnimationDuration)
                    .WithTimeKind(TimeKind.UnscaledTime)
                    .OnComplete(() =>
                    {
                        _container.gameObject.SetActive(false);
                        WindowHidden?.Invoke();
                    })
                    .Run(_containerCanvasGroup, (v, target) => target.alpha = v);
            }
            else
            {
                _blocker.Dispose();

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
        private void AdjustRect(ScreenOrientation obj)
        {
            AdjustRect();
        }

        [MethodImpl(256)]
        private void AdjustRect()
        {
            if (ScreenHelper.IsPortrait)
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