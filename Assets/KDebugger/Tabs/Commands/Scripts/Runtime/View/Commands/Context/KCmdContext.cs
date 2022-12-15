using System;
using System.Collections.Generic;
using KDebugger.Systems.ParameterSystem;
using KDebugger.Systems.ParameterSystem.Parameters;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Context
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class KCmdContext : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _button;

        public bool LockContext;
        public readonly Stack<KParameterBase> Parameters = new Stack<KParameterBase>();

        private bool _inContext;

        private KParameterHolder ParameterHolder => KDebug.InternalSettings.ParameterHolder;

        private void Awake()
        {
            _button.onClick.AddListener(ToggleVisibility);
        }

        private void Start()
        {
            LockContextSetup();
            
            Hide();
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
            gameObject.SetActive(true);
        }

        public void Hide()
        {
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

        private void LockContextSetup()
        {
            foreach (var parameter in Parameters)
            {
                switch (parameter)
                {
                    case KNumberParameter num:
                        num.ValueDragField.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        num.ValueDragField.ValueDragHandler.OnDragEnd += () => LockContext = false;
                        break;
                    case KVector2Parameter vec2:
                        vec2.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec2.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        vec2.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec2.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        break;
                    case KVector3Parameter vec3:
                        vec3.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec3.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec3.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        vec3.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec3.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec3.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        break;
                    case KVector4Parameter vec4:
                        vec4.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec4.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec4.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        vec4.ValueDragFieldW.ValueDragHandler.OnDragBegin += () => LockContext = true;
                        
                        vec4.ValueDragFieldX.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec4.ValueDragFieldY.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec4.ValueDragFieldZ.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        vec4.ValueDragFieldW.ValueDragHandler.OnDragBegin += () => LockContext = false;
                        break;
                    case KQuaternionParameter quaternion:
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