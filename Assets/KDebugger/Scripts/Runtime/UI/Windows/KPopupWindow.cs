using System;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Utility;
using KDebugger.Utility.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.UI.Windows
{
    [DisallowMultipleComponent]
    public sealed class KPopupWindow : KMonoBehaviour
    {
        [Header("General")]
        [SerializeField] private RectTransform _container;
        
        [Header("Config")]
        [SerializeField] private Color _blockerColor = Color.black / 2;
        
        [Header("Components")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private TextMeshProUGUI _title;
        
        public event Action WindowOpen;
        public event Action WindowClose;
        
        private CanvasGroup _containerCanvasGroup;
        private GameObject _blocker;
        
        private void Awake()
        {
            _containerCanvasGroup = _container.GetComponent<CanvasGroup>();
            _closeButton.onClick.AddListener(() => Hide());
        }
        
        private void Start()
        {
            KScreenUtility.OrientationChanged += AdjustRect;
        }

        private void OnDestroy()
        {
            KScreenUtility.OrientationChanged -= AdjustRect;
        }
        
        private void OnDisable()
        {
            Hide(true);
        }
        
        private void Update()
        {
            if (KInputUtility.GetCancelKey())
            {
                Hide();
            }
        }
        
        public void SetTitle(string text)
        {
            _title.SetText(text);
        }
        
        public void Show(bool ignoreAnimation = false)
        {
            _container.gameObject.SetActive(true);
            
            if (!ignoreAnimation && KDebug.Settings.UI.EnableAnimations)
            {
                _containerCanvasGroup.alpha = 0f;
                _containerCanvasGroup.TweenCanvasGroupAlpha(1f, KDebug.Settings.UI.AnimationDuration)
                    .SetOnComplete(() =>
                    {
                        KDebug.Settings.Shortcuts.CanCloseOnEscape = false;
                    })
                    .SetUseUnscaledTime(true);
            }
            else
            {
                KDebug.Settings.Shortcuts.CanCloseOnEscape = false;
            }
            
            _blocker = KRectTransformUtility.CreateBlocker(
                KDebug.DebugPanel.Canvas, RectTransform, () => Hide(), 
                _blockerColor, KDebug.Settings.UI.AnimationDuration);
            
            WindowOpen?.Invoke();
        }

        public void Hide(bool ignoreAnimation = false)
        {
            if (!_container.gameObject.activeSelf)
            {
                _container.gameObject.SetActive(false);
                
                return;
            }
            
            KDebug.Settings.Shortcuts.CanCloseOnEscape = true;

            if (!ignoreAnimation && KDebug.Settings.UI.EnableAnimations)
            {
                KRectTransformUtility.DestroyBlocker(_blocker, KDebug.Settings.UI.AnimationDuration);

                _containerCanvasGroup.TweenCanvasGroupAlpha(0f, KDebug.Settings.UI.AnimationDuration)
                    .SetOnComplete(() =>
                    {
                        _container.gameObject.SetActive(false);

                        WindowClose?.Invoke();
                    })
                    .SetUseUnscaledTime(true);
            }
            else
            {
                KRectTransformUtility.DestroyBlocker(_blocker);

                _container.gameObject.SetActive(false);
                
                WindowClose?.Invoke();
            }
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
        
        private void AdjustRect(KScreenUtility.ScreenOrientation obj)
        {
            AdjustRect();
        }

        private void AdjustRect()
        {
            if (KScreenUtility.IsPortrait)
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