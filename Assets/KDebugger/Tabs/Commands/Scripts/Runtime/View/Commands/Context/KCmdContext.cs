using System;
using System.Collections.Generic;
using KDebugger.Systems.ParameterSystem;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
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

        public readonly Stack<KParameterBase> Parameters = new Stack<KParameterBase>();

        private bool _inContext;

        private KParameterHolder ParameterHolder => KDebug.InternalSettings.ParameterHolder;

        private void Awake()
        {
            _button.onClick.AddListener(ToggleVisibility);
        }

        private void Start()
        {
            Hide();
        }

        private void Update()
        {
            if (_inContext) return;

            var eventSystem = EventSystem.current;

            if (eventSystem.IsMouseClick(0) || eventSystem.IsMouseClick(1) || eventSystem.IsTouch())
            {
                Hide();
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => _inContext = true;
        public void OnPointerExit(PointerEventData eventData) => _inContext = false;

        public KParameterBase AddParameter(object defaultValue, string parameterName, Type type)
        {
            var parameter = Instantiate(ParameterHolder.GetSuitableParameter(type), transform);

            parameter.Setup(defaultValue, type);
            parameter.Label = parameterName;
            ((RectTransform) parameter.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40);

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

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);

        private void ToggleVisibility()
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
    }
}