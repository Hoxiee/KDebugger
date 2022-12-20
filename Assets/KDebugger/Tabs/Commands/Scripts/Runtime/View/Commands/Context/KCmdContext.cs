using System;
using System.Collections.Generic;
using KDebugger.Systems.ParameterSystem;
using KDebugger.Systems.ParameterSystem.Parameters;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using KDebugger.Utility;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Context
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class KCmdContext : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _button;
        [SerializeField] private float _contextStretchOffset = -96;

        public bool LockContext;
        public readonly Stack<KParameterBase> Parameters = new Stack<KParameterBase>();

        private bool _inContext;
        private UnityAction<Vector2> _hideOnScrollRectValueChanged;
        private Action<KScreenUtility.Orientation> _hideOnOrientationChanged;

        private KParameterHolder ParameterHolder => KDebug.InternalSettings.ParameterHolder;

        private RectTransform _rectTransform;
        private RectTransform RectTransform => _rectTransform
            ? _rectTransform
            : _rectTransform = (RectTransform)transform;

        private ScrollRect _contextScrollRect;
        public ScrollRect ContextScrollRect => _contextScrollRect
            ? _contextScrollRect
            : _contextScrollRect = GetComponentInParent<ScrollRect>();

        private void Awake()
        {
            _button.onClick.AddListener(ToggleVisibility);

            _hideOnScrollRectValueChanged = _ =>
            {
                ResetPositionAndSize();
                
                AdjustPositionAndSize();
            };
            
            _hideOnOrientationChanged = _ =>
            {
                ResetPositionAndSize();
                
                AdjustPositionAndSize();
            };
        }

        private void Start()
        {
            LockContextSetup();

            Hide();
        }

        private void OnEnable()
        {
            KScreenUtility.OrientationChanged += _hideOnOrientationChanged;
            
            ContextScrollRect.onValueChanged.AddListener(_hideOnScrollRectValueChanged);
        }

        private void OnDisable()
        {
            KScreenUtility.OrientationChanged -= _hideOnOrientationChanged;
            
            ContextScrollRect.onValueChanged.RemoveListener(_hideOnScrollRectValueChanged);
        }

        private void Update()
        {
            if (_inContext) return;

            var eventSystem = EventSystem.current;
            var isClicked = eventSystem.IsMouseClick(0) || eventSystem.IsMouseClick(1) || eventSystem.IsTouch();

            if (isClicked && !LockContext)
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

        public KParameterBase AddParameter(ref KParameterBase parameter, object defaultValue, Type type,
            string parameterName)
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
            AdjustPositionAndSize();
            
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            ResetPositionAndSize();
            
            gameObject.SetActive(false);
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
                
                RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, 2);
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
            
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, -2);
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