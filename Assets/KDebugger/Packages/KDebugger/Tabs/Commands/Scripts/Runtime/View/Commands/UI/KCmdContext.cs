using System;
using System.Collections.Generic;
using ElRaccoone.Tweens;
using KDebugger.Systems.ParameterSystem;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using KDebugger.Utility;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.KDebugger.Tabs.Commands.View.Commands.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KCmdContext : KMonoBehaviour
    {
        [SerializeField] private Button _button;
        
        [Header("Offset config")]
        [SerializeField] private bool _staticSize;
        [SerializeField] private float _staticSizeWidth;
        [SerializeField] private float _contextYOffset = 2;
        [SerializeField] private float _contextStretchOffset = -96;
        
        public readonly Stack<KParameterBase> Parameters = new Stack<KParameterBase>();
        
        private GameObject _blocker;
        private CanvasGroup _canvasGroup;
        
        private static KParameterHolder ParameterHolder => KDebug.InternalSettings.ParameterHolder;
        
        private ScrollRect _contextScrollRect;
        private ScrollRect ContextScrollRect => _contextScrollRect
            ? _contextScrollRect
            : _contextScrollRect = GetComponentInParent<ScrollRect>();
        
        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();

            gameObject.SetActive(false);

            if (_staticSize)
            {
                RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _staticSizeWidth);
            }

            if (_button) _button.onClick.AddListener(ToggleVisibility);
        }
        
        private void Start()
        {
            this.RebuildLayout();
            
            ReadjustPositionAndSize();
        }
        
        private void OnEnable()
        {
            _blocker = KRectTransformUtility.CreateBlocker(KDebug.DebugPanel.Canvas, RectTransform, () => Hide());
            
            if (_button) _button.interactable = false;
            
            KScreenUtility.OrientationChanged += ReadjustPositionAndSize;
        }
        
        private void OnDisable()
        {
            Hide(true);
            
            KRectTransformUtility.DestroyBlocker(_blocker);
            
            if (_button) _button.interactable = true;
            
            KScreenUtility.OrientationChanged -= ReadjustPositionAndSize;
        }
        
        private void Update()
        {
            if (KInputUtility.GetCancelKey())
            {
                Hide();
            }
        }
        
        public KParameterBase AddParameter(Type type, string parameterName, object defaultValue)
        {
            var parameter = Instantiate(ParameterHolder.GetSuitableParameter(type), transform);
            var parameterTransform = (RectTransform)parameter.transform;

            parameterTransform.GetComponent<KRectTransformProfileChanger>().enabled = false;
            parameterTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 36);

            parameter.name = parameterName;
            parameter.Setup(defaultValue, type, parameterName);

            Parameters.Push(parameter);

            return parameter;
        }
        
        public KParameterBase AddParameter(ref KParameterBase parameter, object defaultValue, Type type, string parameterName)
        {
            parameter.Setup(defaultValue, type, parameterName);

            Parameters.Push(parameter);

            return parameter;
        }
        
        public void RemoveParameter()
        {
            if (Parameters.Count > 0)
            {
                Destroy(Parameters.Pop().gameObject);
            }
        }
        
        public void Show(bool ignoreAnimation = false)
        {
            ReadjustPositionAndSize();
            
            gameObject.SetActive(true);
            
            if (!ignoreAnimation && KDebug.Settings.UI.EnableAnimations)
            {
                _canvasGroup.alpha = 0;
                _canvasGroup.TweenCanvasGroupAlpha(1f, KDebug.Settings.UI.AnimationDuration).SetOnComplete(() =>
                {
                    KDebug.Settings.Shortcuts.DisableCanCloseOnEscape();
                }).SetUseUnscaledTime(true);
            }
            else
            {
                KDebug.Settings.Shortcuts.DisableCanCloseOnEscape();
            }
        }
        
        public void Hide(bool ignoreAnimation = false)
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(false);
                
                return;
            }
            
            KDebug.Settings.Shortcuts.EnableCanCloseOnEscape();
            
            if (!ignoreAnimation && KDebug.Settings.UI.EnableAnimations)
            {
                _canvasGroup.TweenCanvasGroupAlpha(0f, KDebug.Settings.UI.AnimationDuration).SetOnComplete(() =>
                {
                    gameObject.SetActive(false);
                }).SetUseUnscaledTime(true);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        
        public void ToggleVisibility()
        {
            if (gameObject.activeSelf)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }
        
        private void ReadjustPositionAndSize(KScreenUtility.Orientation obj) => ReadjustPositionAndSize();
        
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
                        RectTransform.SetAnchor(AnchorPresets.TopRight);
                        RectTransform.SetPivot(PivotPresets.BottomRight);
                        
                        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, _contextYOffset);
                    }
                    else
                    {
                        RectTransform.SetAnchor(AnchorPresets.BottomRight);
                        RectTransform.SetPivot(PivotPresets.TopRight);
                        
                        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, -_contextYOffset);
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