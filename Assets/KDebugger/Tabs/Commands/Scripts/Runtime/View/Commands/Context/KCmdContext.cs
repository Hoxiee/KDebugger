using System;
using System.Collections.Generic;
using ElRaccoone.Tweens;
using KDebugger.Systems.ParameterSystem;
using KDebugger.Systems.ParameterSystem.Parameters;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using KDebugger.Utility;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Context
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KCmdContext : KMonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _button;

        [Header("Offset config")]
        [SerializeField] private float _fadeDuration = 0.1f;
        [SerializeField] private float _contextYOffset = 2;
        [SerializeField] private float _contextStretchOffset = -96;
        
        public bool LockContext;
        public readonly Stack<KParameterBase> Parameters = new Stack<KParameterBase>();

        private CanvasGroup _canvasGroup;
        private bool _inContext;
        
        private static KParameterHolder ParameterHolder => KDebug.InternalSettings.ParameterHolder;
        
        private ScrollRect _contextScrollRect;
        public ScrollRect ContextScrollRect => _contextScrollRect
            ? _contextScrollRect
            : _contextScrollRect = GetComponentInParent<ScrollRect>();
        
        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            
            _button.onClick.AddListener(ToggleVisibility);
        }
        
        private void Start()
        {
            this.RebuildLayout();
            
            LockContextSetup();

            HideWithoutAnimation();
        }
        
        private void OnEnable()
        {
            KScreenUtility.OrientationChanged += ReadjustPositionAndSize;
            
            ContextScrollRect.onValueChanged.AddListener(ReadjustPositionAndSize);
        }
        
        private void OnDisable()
        {
            HideWithoutAnimation();
            
            KScreenUtility.OrientationChanged -= ReadjustPositionAndSize;
            
            ContextScrollRect.onValueChanged.RemoveListener(ReadjustPositionAndSize);
        }
        
        private void Update()
        {
            if (_inContext && LockContext) return;

            var eventSystem = EventSystem.current;
            var isClicked = eventSystem.IsMouseClick(0, KEventSystemExtensions.MouseClickPhase.Up) || 
                            eventSystem.IsMouseClick(1, KEventSystemExtensions.MouseClickPhase.Up) || 
                            eventSystem.IsTouch(TouchPhase.Ended);

            if (isClicked)
            {
                Hide();
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData) => _inContext = true;
        public void OnPointerExit(PointerEventData eventData) => _inContext = false;

        public KParameterBase AddParameter(object defaultValue, string parameterName, Type type)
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
        
        public void Show()
        {
            ReadjustPositionAndSize();
            
            gameObject.SetActive(true);
            
            _canvasGroup.alpha = 0;
            _canvasGroup.TweenCanvasGroupAlpha(1f, _fadeDuration).SetOnComplete(() =>
            {
                KDebug.Settings.Shortcuts.CanCloseOnEscape = false;
            });
        }
        
        public void ShowWithoutAnimation()
        {
            ReadjustPositionAndSize();
            
            gameObject.SetActive(true);
            
            _canvasGroup.alpha = 1;
            
            KDebug.Settings.Shortcuts.CanCloseOnEscape = false;
        }
        
        public void Hide()
        {
            if (!gameObject.activeSelf) return;

            _canvasGroup.TweenCanvasGroupAlpha(0f, _fadeDuration).SetOnComplete(() =>
            {
                KDebug.Settings.Shortcuts.CanCloseOnEscape = true;

                gameObject.SetActive(false);
            });
        }
        
        public void HideWithoutAnimation()
        {
            _canvasGroup.alpha = 0;

            gameObject.SetActive(false);
            
            KDebug.Settings.Shortcuts.CanCloseOnEscape = true;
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
        private void ReadjustPositionAndSize(Vector2 obj) => ReadjustPositionAndSize();

        private void ReadjustPositionAndSize()
        {
            ResetPositionAndSize();
            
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
            if (contextCorners[3].x > viewportCorners[3].x)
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
        
        private void ResetPositionAndSize()
        {
            ResetPosition();
            ResetSize();
        }

        private void ResetPosition()
        {
            RectTransform.SetAnchor(AnchorPresets.HorStretchBottom);
            RectTransform.SetPivot(PivotPresets.TopCenter);
            
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, -_contextYOffset);
        }

        private void ResetSize()
        {
            RectTransform.SetLeft(0);
            RectTransform.SetRight(_contextStretchOffset);
        }

        private void LockContextSetup()
        {
            foreach (var parameter in Parameters)
            {
                switch (parameter)
                {
                    case KNumberParameter num:
                    {
                        num.ValueDragField.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        num.ValueDragField.ValueDragHandler.OnDragEnd += () => LockContext = false;
                        
                        break;
                    }
                    case KVector2Parameter vec2:
                    {
                        vec2.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec2.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        vec2.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec2.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        
                        break;
                    }
                    case KVector3Parameter vec3:
                    {
                        vec3.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec3.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec3.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        vec3.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec3.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec3.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        
                        break;
                    }
                    case KVector4Parameter vec4:
                    {
                        vec4.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec4.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec4.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec4.ValueDragFieldW.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        vec4.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec4.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec4.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec4.ValueDragFieldW.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        
                        break;
                    }
                    case KQuaternionParameter quaternion:
                    {
                        quaternion.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        quaternion.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        quaternion.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        quaternion.ValueDragFieldW.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        quaternion.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        quaternion.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        quaternion.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        quaternion.ValueDragFieldW.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        
                        break;
                    }
                }
            }
        }
    }
}