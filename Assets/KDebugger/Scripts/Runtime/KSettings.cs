using System;
using System.Collections.Generic;
using KDebugger.DebugPanel.TabSystem.Tab;
using KDebugger.DebugPanel.UI.Panel;
using NaughtyAttributes;
using UnityEngine;

namespace KDebugger
{
    [CreateAssetMenu(menuName = "KDebugger/K Settings", fileName = "Settings", order = 51)]
    public sealed class KSettings : ScriptableObject
    {
        public static KSettings Instance => GetOrCreateInstance();

        [Header("General")]
        [SerializeField] private bool _useThisSettingsProfile = false;
        [SerializeField] private bool _autoInitialize = true;

        [Header("Additionally")]
        [SerializeField] private bool _autoGenEventSystem = true;
        [SerializeField] private bool _enableExamples = false;
        [Space]
        #if UNITY_2019
        [NaughtyAttributes.ReorderableList]
        #endif
        [SerializeField] private KTab[] _enabledTabs = new KTab[0];
        [Space]
        [SerializeField] private UISettings _ui = new UISettings();
        
        public bool UseThisSettingsProfile => _useThisSettingsProfile;
        public bool AutoInitialize => _autoInitialize;
        
        public bool AutoGenEventSystem => _autoGenEventSystem;
        public bool EnableExamples => _enableExamples;
        
        public IEnumerable<KTab> EnabledTabs => _enabledTabs;
        public UISettings UI => _ui;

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
            [SerializeField] private bool _showVersion = true;
            [SerializeField] private float _scrollSensitivity = 15;
            [Space]
            [SerializeField] private OpenButtonSettings _openButton = new OpenButtonSettings();
            [Space]
            [SerializeField] private InfoBarSettings _infoBar = new InfoBarSettings();
            
            public bool ShowVersion => _showVersion;
            public float ScrollSensitivity => _scrollSensitivity;
            public OpenButtonSettings OpenButton => _openButton;
            public InfoBarSettings InfoBar => _infoBar;

            [Serializable]
            public class OpenButtonSettings
            {
                [SerializeField] private bool _enable = true;
                [SerializeField] private bool _autoEnableOnMobile = true;
                [Space]
                [SerializeField] private bool _draggable = true;
                [SerializeField, ShowIf("_draggable")] private bool _strict = true;
                
                [Header("Visual")]
                [SerializeField] private ButtonPosition _alignment = ButtonPosition.TopLeft;
                [SerializeField, Range(0, 100)] private float _indent = 8f;
                [SerializeField, Range(0, 1)] private float _alpha = 1f;

                public bool AutoEnableOnMobile => _autoEnableOnMobile;
                public bool Enable => _enable;
                public bool Draggable => _draggable;
                public bool Strict => _strict;
                public ButtonPosition Alignment => _alignment;
                public float Indent => _indent;
                public float Alpha => _alpha;
            }

            [Serializable]
            public class InfoBarSettings
            {
                [SerializeField] private bool _enabled = true;
                [SerializeField] private float _updateRate = 0.25f;
                [Space]
                [SerializeField] private InfoBarElements _elements = new InfoBarElements();
                
                public bool Enabled => _enabled;
                public float UpdateRate => _updateRate;
                public InfoBarElements Elements => _elements;

                [Serializable]
                public class InfoBarElements
                {
                    public bool Date = true;
                    public bool Time = true;
                    public bool Battery = true;
                    [Space]
                    public KPanelInfoBar.DefaultInfoBarElements Default;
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