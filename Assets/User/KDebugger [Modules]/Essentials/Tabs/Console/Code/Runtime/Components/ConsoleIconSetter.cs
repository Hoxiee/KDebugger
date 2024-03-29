using System;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Console.Components
{
    [RequireComponent(typeof(Image))]
    public sealed class ConsoleIconSetter : DebugBehaviour
    {
        [SerializeField] private IconType _iconType;

        private Image _image;
        
        protected override void Awaked()
        {
            _image = GetComponent<Image>();
        }

        protected override void Started()
        {
            switch (_iconType)
            {
                case IconType.Info:
                    _image.sprite = KDebug.Tabs.Console.TabSettings.InfoIcon;
                    break;
                case IconType.Warn:
                    _image.sprite = KDebug.Tabs.Console.TabSettings.WarnIcon;
                    break;
                case IconType.Error:
                    _image.sprite = KDebug.Tabs.Console.TabSettings.ErrorIcon;
                    break;
            }
        }

        [Serializable]
        private enum IconType
        {
            Info,
            Warn,
            Error,
        }
    }
}