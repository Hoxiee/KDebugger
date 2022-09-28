using System;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.DebugPanel.UI;
using UnityEngine;

namespace Kato.KDebugger.Runtime
{
    [CreateAssetMenu(menuName = "KDebugger/K Settings", fileName = "Settings", order = 51)]
    public sealed class KSettings : ScriptableObject
    {
        public static KSettings Instance => GetOrCreateInstance();

        [field: Header("General")]
        [field: SerializeField]
        public bool UseThisSettingsProfile { get; private set; }

        [field: SerializeField]
        public bool AutoInitialize { get; private set; } = true;

        [field: Header("Open settings")]
        [field: SerializeField]
        public bool OpenPanelButton { get; private set; } = true;

        [field: SerializeField]
        public ButtonPosition OpenPanelButtonAlignment { get; private set; } = ButtonPosition.TopLeft;

        [field: SerializeField]
        public float OpenPanelButtonIndent { get; private set; } = 8f;

        [field: SerializeField]
        public bool OpenPanelButtonDraggable { get; private set; } = true;

        [field: Header("Additionally")]
        [field: SerializeField]
        public bool AutoGenEventSystem { get; private set; } = true;

        [field: SerializeField]
        public bool EnableExamples { get; private set; } = false;

        [field: SerializeField]
        public KTab[] EnabledTabs { get; private set; } = {};

        [field: SerializeField]
        public UISettings UI { get; private set; } = new UISettings();

        private void Awake() => GetOrCreateInstance();

        private static KSettings GetOrCreateInstance()
        {
            var instance = Resources.Load<KSettings>(KDebugConst.SettingsPath);

            if (instance == null)
            {
                instance = CreateInstance<KSettings>();
                instance.name = "Default Settings";
            }

            return instance;
        }

        [Serializable]
        public class UISettings
        {
            [field: SerializeField]
            public bool ShowVersion { get; private set; } = true;
            
            [field: SerializeField]
            public float ScrollSensitivity { get; private set; } = 15;
            
            [field: SerializeField]
            public InfoBarSettings InfoBar { get; private set; } = new InfoBarSettings();
            
            [Serializable]
            public class InfoBarSettings
            {
                [field: SerializeField]
                public bool Enabled { get; private set; } = true;

                [field: SerializeField]
                public float UpdateRate { get; private set; } = 0.05f;
            
                [field: SerializeField]
                public InfoBarElements Elements { get; private set; } = new InfoBarElements();
            
                [Serializable]
                public class InfoBarElements
                {
                    public bool Date = true;
                    public bool Time = true;
                    public bool Battery = true;

                    public KDebugPanelInfoBar.DefaultInfoBarElements Default = KDebugPanelInfoBar.DefaultInfoBarElements.None;
                }
            }
        }
        
        public enum ButtonPosition
        {
            TopLeft,
            TopCenter,
            TopRight,
            
            MiddleLeft,
            MiddleRight,
            
            BottomLeft,
            BottomCenter,
            BottomRight,
        }
    }
}