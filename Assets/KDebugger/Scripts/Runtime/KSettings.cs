using System;
using System.Collections.Generic;
using KDebugger.DebugPanel.UI.Panel;
using KDebugger.Systems.TabSystem.Tabs;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace KDebugger
{
    [CreateAssetMenu(menuName = "KDebugger/Settings Profile", fileName = "New Settings", order = 51)]
    public sealed class KSettings : ScriptableObject
    {
        [Header("General")]
        [SerializeField] private bool _enableExamples;
        [SerializeField] private KTab[] _enabledTabs = Array.Empty<KTab>();

        [Header("Categories")]
        [SerializeField] private ExtraSettings _extra = new ExtraSettings();
        [Space]
        [SerializeField] private ShortcutSettings _shortcuts = new ShortcutSettings();
        [Space]
        [SerializeField] private UISettings _ui = new UISettings();

        public bool EnableExamples => _enableExamples;
        
        public IEnumerable<KTab> EnabledTabs => _enabledTabs;
        public ExtraSettings Extra => _extra;
        public ShortcutSettings Shortcuts => _shortcuts;
        public UISettings UI => _ui;
        
        [Serializable]
        public class ExtraSettings
        {
            [SerializeField] private float _fpsCounterPollingTime = 0.5f;

            public float FpsCounterPollingTime => _fpsCounterPollingTime;
        }
        
        [Serializable]
        public class UISettings
        {
            [Header("General")]
            [SerializeField] private bool _autoShowCursor = true;
            [SerializeField] private bool _autoGenEventSystem = true;
            [SerializeField] private InputSystemType _generatedInputSystemType =
#if ENABLE_INPUT_SYSTEM
                InputSystemType.NewInputSystem;
#else
                InputSystemType.LegacyInputSystem;
#endif

            [Header("Config")]
            [SerializeField] private int _sortingOrder = 20_000;
            [SerializeField] private float _scrollSensitivity = 15;
            [SerializeField] private float _animationDuration = 0.15f;
            
            [Header("Extra")]
            [SerializeField] private bool _showVersion = true;
            [SerializeField] private bool _enableAnimations = true;
            [SerializeField] private bool _enablePanelOpenCloseAnimation = true;
            [Space]
            [SerializeField] private InfoBarSettings _infoBar = new InfoBarSettings();
            [Space]
            [SerializeField] private OpenButtonSettings _openButton = new OpenButtonSettings();
            
            public bool AutoShowCursor => _autoShowCursor;
            public bool AutoGenEventSystem => _autoGenEventSystem;
            public InputSystemType GeneratedInputSystemType => _generatedInputSystemType;

            public int SortingOrder => _sortingOrder;
            public float ScrollSensitivity => _scrollSensitivity;
            public float AnimationDuration => _animationDuration;
            
            public bool ShowVersion => _showVersion;
            public bool EnableAnimations => _enableAnimations;
            public bool EnablePanelOpenCloseAnimation => _enablePanelOpenCloseAnimation;
            public InfoBarSettings InfoBar => _infoBar;
            public OpenButtonSettings OpenButton => _openButton;
            
            [Serializable]
            public sealed class InfoBarSettings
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
                    public KInfoBar.DefaultInfoBarElements Default;
                }
            }

            [Serializable]
            public sealed class OpenButtonSettings
            {
                [Header("General")]
                [SerializeField] private bool _enable = true;
                [SerializeField] private bool _autoEnableOnMobile = true;
                [Space]
                [SerializeField] private bool _draggable = true;
                [SerializeField] private bool _strict = true;

                [Header("Visual")]
                [SerializeField] private ButtonPosition _alignment = ButtonPosition.TopLeft;
                [SerializeField, Range(0, 100)] private float _indent = 16f;
                [SerializeField, Range(0, 1)] private float _alpha = 1f;

                public bool Enable => _enable;
                public bool AutoEnableOnMobile => _autoEnableOnMobile;
                public bool Draggable => _draggable;
                public bool Strict => _strict;

                public ButtonPosition Alignment => _alignment;
                public float Indent => _indent;
                public float Alpha => _alpha;

                public enum ButtonPosition
                {
                    TopLeft,
                    TopCenter,
                    TopRight,
            
                    MiddleLeft,
                    MiddleCenter,
                    MiddleRight,
            
                    BottomLeft,
                    BottomCenter,
                    BottomRight,
                }
            }
            
            public enum InputSystemType
            {
                NewInputSystem,
                LegacyInputSystem
            }
        }

        [Serializable]
        public sealed class ShortcutSettings
        {
            [HideInInspector] public bool CanCloseOnEscape = true;
            
            [SerializeField] private bool _enable;
            [SerializeField] private bool _closeOnEscape;
            [SerializeField] private KeyboardShortcut[] _allShortcuts;
                
            public bool Enable => _enable;
            public bool CloseOnEscape => _closeOnEscape;
            public KeyboardShortcut[] AllShortcuts => _allShortcuts;

            public void EnableCanCloseOnEscape() => CanCloseOnEscape = true;
            public void DisableCanCloseOnEscape() => CanCloseOnEscape = false;

            [Serializable]
            public class KeyboardShortcut
            {
                [SerializeField] private ShortcutActionType _actionType;
                [SerializeField] private string _action;
                [SerializeField] private bool _alt;
                [SerializeField] private bool _ctrl;
                [SerializeField] private bool _shift;
                [SerializeField] private KeyCode _key;

                public ShortcutActionType ActionType => _actionType;
                public string Action => _action;
                public bool Alt => _alt;
                public bool Ctrl => _ctrl;
                public bool Shift => _shift;
                public KeyCode Key => _key;

#if ENABLE_INPUT_SYSTEM
                private Key _inputSystemKey; 
                public Key InputSystemKey
                {
                    get
                    {
                        if (_inputSystemKey != UnityEngine.InputSystem.Key.None) return _inputSystemKey;
                        
                        var keyControl = Keyboard.current[Key.ToString()] as KeyControl;
                        
                        if (keyControl == null)
                        {
                            _inputSystemKey = UnityEngine.InputSystem.Key.None;
                        }
                        else
                        {
                            for (var i = 0; i < Keyboard.current.allKeys.Count; i++)
                            {
                                if (Keyboard.current.allKeys[i] != keyControl) continue;
                                
                                _inputSystemKey = (Key) (i + 1);
                                    
                                break;
                            }
                        }

                        return _inputSystemKey;
                    }
                }
#endif
                
                public enum ShortcutActionType
                {
                    Command,
                    TabOpening,
                }
            }
        }
    }
}