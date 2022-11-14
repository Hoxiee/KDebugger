using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.Commands.View.Commands.Context
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class KCmdContext : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button _button;

        public readonly Stack<KCmdParam> Params = new Stack<KCmdParam>();

        private bool _inContext;
        
        private KCmdParam _cmdParamPrefab;
        private KCmdParam CmdParamPrefab => _cmdParamPrefab
            ? _cmdParamPrefab
            : _cmdParamPrefab = Resources.Load<KCmdParam>(KTabCommandsConst.CmdParamPath);

        private void Awake()
        {
            _button.onClick.AddListener(ToggleContextVisibility);
        }

        private void Start()
        {
            Hide();
        }

        private void Update()
        {
            if (_inContext) return;
        
            var input = EventSystem.current.currentInputModule.input;

            if ((input.mousePresent && input.GetMouseButton(0) || input.GetMouseButton(1)) ||
                (input.touchSupported && input.touchCount != 0))
            {
                Hide();
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => _inContext = true;
        public void OnPointerExit(PointerEventData eventData) => _inContext = false;

        public KCmdParam AddParam(string paramName, Type type)
        {
            var param = Instantiate(CmdParamPrefab, transform);

            param.Setup(paramName, type);

            Params.Push(param);

            return param;
        }

        public void RemoveParam()
        {
            if (Params.Count > 0)
            {
                Destroy(Params.Pop().gameObject);
            }
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);

        private void ToggleContextVisibility()
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
    }
}