using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KDebugger.Core;
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KDebugger.Tabs.Commands.Cmd
{
    public sealed class DebugCmdContext : DebugBehaviourUI
    {
        [SerializeField] private RectTransform _content;
        
        [Header("Config")]
        [SerializeField] private bool _autoBlocker = true;
        
        [Header("Offset config")]
        [SerializeField] private bool _staticSize;
        [SerializeField] private float _staticSizeWidth;
        
        [Space]
        [SerializeField] private float _contextYOffset = 2;
        [SerializeField] private float _contextStretchOffset = -96;
        
        public event Action OnShow, OnHide;
        
        private UIUtility.Blocker _blocker;
        private CanvasGroup _canvasGroup;
        private Button _button;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IDebugPanel _debugPanel;
        
        private ScrollRect _contextScrollRect;
        private ScrollRect ContextScrollRect => _contextScrollRect
            ? _contextScrollRect
            : _contextScrollRect = GetComponentInParent<ScrollRect>();
        
        protected override void Awaked()
        {
            _canvasGroup = GetComponent<CanvasGroup>();

            _content.gameObject.SetActive(false);
            
            if (_staticSize)
            {
                RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _staticSizeWidth);
            }
        }
        
        protected override void Started()
        {
            this.RebuildLayout();
            
            ReadjustPositionAndSize();
        }

        protected override void Enabled()
        {
            if (_autoBlocker)
            {
                _blocker = GetOrCreateBlocker();
            }

            if (_button)
            {
                _button.interactable = false;
            }
            
            ScreenUtility.ResolutionChanged += ReadjustPositionAndSize;
        }

        protected override void Disabled()
        {
            Hide(true);
            
            if (_autoBlocker)
            {
                UIUtility.DestroyBlocker(_blocker);
            }

            if (_button)
            {
                _button.interactable = true;
    
                // EventSystem.current.SetSelectedGameObject(_button.gameObject);
            }
            
            ScreenUtility.ResolutionChanged -= ReadjustPositionAndSize;
        }

        [MethodImpl(256)]
        public T Create<T>(T prefab) where T : Object
        {
            return Instantiate(prefab, _content);
        }
        
        public void Show(bool ignoreAnimation = false)
        {
            ReadjustPositionAndSize();
            
            _content.gameObject.SetActive(true);
            
            _debugPanel.AddEscapeLocker(_content.gameObject, () => Hide());
            
            if (!ignoreAnimation && _settings.UI.Styling.Animations.Enabled)
            {
                _canvasGroup.alpha = 0;
                _canvasGroup.TweenCanvasGroupAlpha(1f, _settings.UI.Styling.Animations.AnimationDuration)
                    .SetUseUnscaledTime(true);
            }
            else
            {
                _canvasGroup.alpha = 1;
            }
            
            OnShow?.Invoke();
        }
        
        public void Hide(bool ignoreAnimation = false)
        {
            if (!_content.gameObject.activeSelf)
            {
                _content.gameObject.SetActive(false);
                
                return;
            }

            _debugPanel.TryRemoveEscapeLocker(_content.gameObject);
            
            if (!ignoreAnimation && _settings.UI.Styling.Animations.Enabled)
            {
                _canvasGroup.TweenCanvasGroupAlpha(0f, _settings.UI.Styling.Animations.AnimationDuration)
                    .SetOnComplete(() =>
                    {
                        _content.gameObject.SetActive(false);

                        OnHide?.Invoke();
                    })
                    .SetUseUnscaledTime(true);
            }
            else
            {
                _content.gameObject.SetActive(false);
                
                OnHide?.Invoke();
            }
        }
        
        public void ToggleVisibility()
        {
            if (_content.gameObject.activeSelf)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        public UIUtility.Blocker GetOrCreateBlocker()
        {
            return _blocker ??= UIUtility.CreateBlocker(_debugPanel.Canvas, RectTransform, () => Hide());
        }

        public void DestroyBlocker()
        {
            UIUtility.DestroyBlocker(_blocker);
        }
        
        private void ReadjustPositionAndSize(Resolution obj) => ReadjustPositionAndSize();
        
        private void ReadjustPositionAndSize()
        {
            ResetPosition();
            ResetSize();
            
            AdjustPositionAndSize();
        }
        
        private void AdjustPositionAndSize()
        {
            var contextCorners = new Vector3[4];
            RectTransform.GetWorldCorners(contextCorners);

            var viewportCorners = new Vector3[4];
            ContextScrollRect.viewport.GetWorldCorners(viewportCorners);

            AdjustPosition(contextCorners, viewportCorners);
            AdjustSize(contextCorners, viewportCorners);
        }
        
        private void AdjustPosition(IList<Vector3> contextCorners, IList<Vector3> viewportCorners)
        {
            if (_staticSize)
            {
                if (contextCorners[3].x > viewportCorners[3].x)
                {
                    if (contextCorners[3].y > viewportCorners[3].y)
                    {
                        RectTransform.SetAnchor(AnchorPresets.BottomRight);
                        RectTransform.SetPivot(PivotPresets.TopRight);

                        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, -_contextYOffset);
                    }
                    else
                    {
                        RectTransform.SetAnchor(AnchorPresets.TopRight);
                        RectTransform.SetPivot(PivotPresets.BottomRight);
                        
                        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, _contextYOffset);
                    }
                }
                else
                {
                    if (contextCorners[3].y > viewportCorners[3].y)
                    {
                        ResetPosition();
                    }
                    else
                    {
                        RectTransform.SetAnchor(AnchorPresets.TopLeft);
                        RectTransform.SetPivot(PivotPresets.BottomLeft);
                        
                        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, _contextYOffset);
                    }
                }

                return;
            }

            if (contextCorners[0].y > viewportCorners[0].y)
            {
                ResetPosition();
            }
            else
            {
                RectTransform.SetAnchor(AnchorPresets.HorStretchTop);
                RectTransform.SetPivot(PivotPresets.BottomCenter);

                RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, _contextYOffset);
            }
        }
        
        private void AdjustSize(IList<Vector3> contextCorners, IList<Vector3> viewportCorners)
        {
            if (_staticSize) return;
            
            if (_contextStretchOffset != 0 && contextCorners[3].x > viewportCorners[3].x)
            {
                RectTransform.SetLeft(_contextStretchOffset);
                RectTransform.SetRight(0);
                
                if ((contextCorners[0].x + _contextStretchOffset) < viewportCorners[0].x)
                {
                    RectTransform.SetLeft(0);
                    RectTransform.SetRight(0);
                }
            }
            else
            {
                ResetSize();
            }
        }
        
        private void ResetPosition()
        {
            if (_staticSize)
            {
                RectTransform.SetAnchor(AnchorPresets.BottomLeft);
                RectTransform.SetPivot(PivotPresets.TopLeft);
            }
            else
            {
                RectTransform.SetAnchor(AnchorPresets.HorStretchBottom);
                RectTransform.SetPivot(PivotPresets.TopCenter);
            }

            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, -_contextYOffset);
        }
        
        private void ResetSize()
        {
            if (_staticSize) return;
            
            RectTransform.SetLeft(0);
            RectTransform.SetRight(_contextStretchOffset);
        }
    }
}