using System;
using JetBrains.Annotations;
using UnityEngine;

namespace NiDebugger
{
    internal sealed partial class NiSettings
    {
        [PublicAPI]
        [Serializable]
        public sealed class FeatureSettings
        {
            [SerializeField] private bool _enableAboutTab = true;
            [SerializeField] private bool _enableSettingsTab = true;
            [SerializeField] private bool _enableExamples;
            [SerializeField] private Config _configs;
            
            public bool EnableAboutTab => _enableAboutTab;
            public bool EnableSettingsTab => _enableSettingsTab;
            public bool EnableExamples => _enableExamples;
            public Config Configs => _configs;
            
            [PublicAPI]
            [Serializable]
            public sealed class Config
            {
                [SerializeField] private float _fpsCounterPollingTime = 0.5f;
                [SerializeField] private SettingGroups _enabledSettingGroups = (SettingGroups)int.MaxValue;
                
                public float FpsCounterPollingTime => _fpsCounterPollingTime;
                public SettingGroups EnabledSettingGroups => _enabledSettingGroups;
                
                [PublicAPI]
                [Flags]
                public enum SettingGroups
                {
                    None,
                    Features = 1 << 0,
                    Application = 1 << 1,
                    Screen = 1 << 2,
                    Audio = 1 << 3,
                    Quality = 1 << 4,
                    Physics = 1 << 5,
                    KDebugger = 1 << 6,
                }
            }
        }
    }
}