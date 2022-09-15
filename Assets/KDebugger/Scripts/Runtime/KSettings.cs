using System;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.DebugPanel.UI;
using Kato.KDebugger.Tabs.System;
using UnityEngine;

namespace Kato.KDebugger.Runtime
{
    [CreateAssetMenu(menuName = "KDebugger/K Settings", fileName = "Settings", order = 51)]
    public sealed class KSettings : ScriptableObject
    {
        public static KSettings Instance => GetOrCreateInstance();

        [field: SerializeField]
        public bool AutoInitialize { get; private set; } = true;

        [field: SerializeField]
        public bool AutoGenEventSystem { get; private set; } = true;

        [field: SerializeField]
        public bool EnableExamples { get; private set; } = false;

        [field: SerializeField]
        public bool ShowVersion { get; private set; } = true;

        [field: SerializeField]
        public KTab[] EnabledTabs { get; private set; } = new KTab[0];

        [field: SerializeField]
        public InfoBarSettings InfoBar { get; private set; } = new InfoBarSettings();

        [field: SerializeField]
        public DefaultTabSettings TabSettings { get; private set; } = new DefaultTabSettings();

        private static KSettings GetOrCreateInstance()
        {
            var instance = Resources.Load<KSettings>(KDebugConst.SettingsPath);

            if (instance == null)
            {
                instance = CreateInstance<KSettings>();
            }

            return instance;
        }

        [Serializable]
        public class InfoBarSettings
        {
            [field: SerializeField]
            public bool Enabled { get; private set; } = true;
            
            [field: SerializeField]
            public InfoBarElements Elements { get; private set; } = new InfoBarElements();
            
            [Serializable]
            public class InfoBarElements
            {
                public bool Date = true;
                public bool Time = true;
                public bool Battery = true;

                public KDebugPanelInfoBar.AdditionalInfoBarElements Additional;
            }
        }

        [Serializable]
        public class DefaultTabSettings
        {
            [field: SerializeField]
            public SystemTab System { get; private set; } = new SystemTab();
            
            [Serializable]
            public class SystemTab
            {
                [field: SerializeField]
                public int DefaultSortOrder { get; private set; } = 99;
                
                [field: SerializeField]
                public KTabSystemControl.DefaultInfoBlocks InfoBlocks { get; private set; }
            }
        }
    }
}