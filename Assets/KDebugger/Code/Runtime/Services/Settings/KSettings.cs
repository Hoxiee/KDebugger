using System;
using System.Runtime.Serialization;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Styling;
using KDebugger.Services.Tabs;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;
using ScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode;

#if ENABLE_INPUT_SYSTEM
using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using UnityEngine.InputSystem;
#endif

namespace KDebugger.Services.Settings
{
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Settings Profile", fileName = "New Settings", order = MenuPaths.ITEM_ORDER_SETTINGS)]
    public sealed class KSettings : DebugScriptableObject, IDebugService
    {
        [SerializeField] private DebugTabDefinition[] _tabs = Array.Empty<DebugTabDefinition>();
        
        [SerializeField] private ProjectSettings _project = new ProjectSettings();
        [SerializeField] private FeatureSettings _features = new FeatureSettings();
        [SerializeField] private ShortcutSettings _shortcuts = new ShortcutSettings();
        [SerializeField] private UISettings _ui = new UISettings();
        
        internal DebugTabDefinition[] Tabs => _tabs;
        
        /// <remarks>Property only for Editor!</remarks>
#if UNITY_EDITOR
        internal ref DebugTabDefinition[] TabsRef => ref _tabs;
#endif
        
        public ProjectSettings Project => _project;
        public FeatureSettings Features => _features;
        public ShortcutSettings Shortcuts => _shortcuts;
        public UISettings UI => _ui;
        
        [Serializable]
        public sealed class ProjectSettings
        {
            [SerializeField] private LogLevelMask _logLevel = (LogLevelMask)int.MaxValue;
            [SerializeField] private bool _collectGarbageAfterStartup = true;
            [SerializeField] private bool _hideInHierarchy = false;
            
            [SerializeField] private string _description = string.Empty;
            
            public LogLevelMask LogLevel => _logLevel;
            public bool CollectGarbageAfterStartup => _collectGarbageAfterStartup;
            public bool HideInHierarchy => _hideInHierarchy;
            
            public string Description => _description;
        }
        
        [Serializable]
        public sealed class FeatureSettings
        {
            [SerializeField] private bool _enableAboutTab = true;
            [SerializeField] private bool _enableSettingsTab = true;
            
            [Space]
            [SerializeField] private bool _enableExamples;

            [Space]
            [SerializeField] private Config _configs;
            
            internal bool EnableAboutTab => _enableAboutTab;
            internal bool EnableSettingsTab => _enableSettingsTab;

            internal bool EnableExamples => _enableExamples;

            public Config Configs => _configs;

            [Serializable]
            public sealed class Config
            {
                [SerializeField] private float _fpsCounterPollingTime = 0.5f;
                [SerializeField] private SettingGroups _enabledSettingGroups = (SettingGroups)int.MaxValue;

                public float FpsCounterPollingTime => _fpsCounterPollingTime;
                public SettingGroups EnabledSettingGroups => _enabledSettingGroups;
                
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
        
        [Serializable]
        public sealed class ShortcutSettings
        {
            [SerializeField] private bool _enable = true;
            [SerializeField] private bool _closePanelOnEscape = true;
            
            [SerializeField] private KeyboardShortcut[] _allShortcuts = new KeyboardShortcut[]
            {
                new KeyboardShortcut(0, KeyCode.BackQuote, "debug_panel.toggle"),
                new KeyboardShortcut(0, KeyCode.F5, "debug_panel.reload_active_tab"),
                
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha1, "debug_panel.open_tab.0"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha2, "debug_panel.open_tab.1"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha3, "debug_panel.open_tab.2"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha4, "debug_panel.open_tab.3"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha5, "debug_panel.open_tab.4"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha6, "debug_panel.open_tab.5"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha7, "debug_panel.open_tab.6"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha8, "debug_panel.open_tab.7"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha9, "debug_panel.open_tab.8"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Alt, KeyCode.Alpha0, "debug_panel.open_tab.settings"),
                
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Ctrl | KeyboardShortcut.Modifiers.Shift, KeyCode.Q, "action.quit"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Ctrl | KeyboardShortcut.Modifiers.Shift, KeyCode.P, "action.pause"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Ctrl | KeyboardShortcut.Modifiers.Alt, KeyCode.C, "action.gc_collect"),
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Ctrl | KeyboardShortcut.Modifiers.Shift, KeyCode.M, "action.hide_debug_ui"),
                
                new KeyboardShortcut(KeyboardShortcut.Modifiers.Ctrl | KeyboardShortcut.Modifiers.Shift, KeyCode.W, "feature.show_wireframes"),
            };
            
            public bool Enable => _enable;
            public bool ClosePanelOnEscape => _closePanelOnEscape;
            
            /// <remarks>Setter only for Editor!</remarks>
            public KeyboardShortcut[] AllShortcuts
            {
                get => _allShortcuts;
#if UNITY_EDITOR
                set => _allShortcuts = value;
#endif
            }

            #region EDITOR - TRI INSPECTOR
            
// #if UNITY_EDITOR
//             [UsedImplicitly]
//             private TriValidationResult Editor_Validation_AllShortcuts()
//             {
//                 if (!KBootSettings.Commands)
//                 {
//                     return TriValidationResult.Error("CommandHolder is not set in BootSettings.");
//                 }
//                 
//                 if (_allShortcuts == null || _allShortcuts.Length == 0)
//                 {
//                     return TriValidationResult.Info("The list contains no shortcuts.");
//                 }
//                 
//                 var hasDuplicates = _allShortcuts
//                     .GroupBy(x => new { x.Alt, x.Ctrl, x.Shift, x.Key })
//                     .Any(g => g.Count() > 1);
//                 
//                 return hasDuplicates 
//                     ? TriValidationResult.Warning("The list contains conflicting shortcuts.") 
//                     : TriValidationResult.Valid;
//             }
// #endif
            
            #endregion
            
            [Serializable]
            public sealed class KeyboardShortcut
            {
                [SerializeField] private Modifiers _modifiers;
                [SerializeField] private KeyCode _key;
                [SerializeField] private string _action;
                
                /// <remarks>Setter only for Editor!</remarks>
                public string Action
                {
                    get => _action;
#if UNITY_EDITOR
                    internal set => _action = value;
#endif
                }

                public bool Alt => (_modifiers & Modifiers.Alt) != 0;
                public bool Ctrl => (_modifiers & Modifiers.Ctrl) != 0;
                public bool Shift => (_modifiers & Modifiers.Shift) != 0;

                /// <remarks>Property only for Editor!</remarks>
#if UNITY_EDITOR
                internal Modifiers Modifier
                {
                    get => _modifiers;
                    set => _modifiers = value;
                }
#endif
                
                /// <remarks>Setter only for Editor!</remarks>
                public KeyCode Key
                {
                    get => _key;
#if UNITY_EDITOR
                    internal set => _key = value;
#endif
                }

#if ENABLE_INPUT_SYSTEM
                private Key _inputSystemKey;
                
                public Key InputSystemKey => _inputSystemKey != UnityEngine.InputSystem.Key.None 
                    ? _inputSystemKey 
                    : _inputSystemKey = _key.ToInputSystemKey();
#endif

                public KeyboardShortcut()
                {
                }

                internal KeyboardShortcut(Modifiers modifiers, KeyCode key, string action)
                {
                    _modifiers = modifiers;
                    _key = key;
                    _action = action;
                }
                
                #region EDITOR - TRI INSPECTOR
                
// #if UNITY_EDITOR
//                 [UsedImplicitly]
//                 private TriDropdownList<string> EditorProp_ActionList
//                 {
//                     get
//                     {
//                         var list = new TriDropdownList<string>
//                         {
//                             { "[None]", string.Empty }
//                         };
//                         
//                         if (!KBootSettings.Commands) return list;
//
//                         foreach (var command in KBootSettings.Commands.Commands)
//                         {
//                             list.Add(command.Name, command.Alias);
//                         }
//                         
//                         return list;
//                     }
//                 }
// #endif
                
                #endregion
                
                [Flags]
                internal enum Modifiers
                {
                    Alt = 1,
                    Ctrl = 1 << 1,
                    Shift = 1 << 2,
                }
            }
        }
        
        [Serializable]
        public sealed class UISettings
        {
            [SerializeField] private bool _autoShowCursor = true;
            [SerializeField] private bool _autoGenEventSystem = true;
            
// #if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER) || (!ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER)
//             [ReadOnly]
// #endif
            [SerializeField] private EventSystemType _genEventSystemType =
#if ENABLE_INPUT_SYSTEM
                EventSystemType.NewInputSystem;
#else
                EventSystemType.LegacyInputSystem;
#endif
            
            [SerializeField] private StylingSettings _styling;
            [SerializeField] private OpenTriggerSettings _openTrigger;
            [SerializeField] private InfoPanelSettings _infoPanel;
            [SerializeField] private SetupSettings _setup;
            
            public bool AutoShowCursor => _autoShowCursor;
            public bool AutoGenEventSystem => _autoGenEventSystem;
            public EventSystemType GenEventSystemType => _genEventSystemType;
            
            public StylingSettings Styling => _styling;
            public OpenTriggerSettings OpenTrigger => _openTrigger;
            public InfoPanelSettings InfoPanel => _infoPanel;
            public SetupSettings Setup => _setup;
            
            [Serializable]
            public sealed class StylingSettings
            {
                [SerializeField] private bool _showDebuggerVersion = true;
                [SerializeField] private Theme _theme;
                
                [SerializeField] private AnimationSettings _animations;
                
                public bool ShowDebuggerVersion => _showDebuggerVersion;
                public Theme Theme => _theme;
                
                public AnimationSettings Animations => _animations;
                
                [Serializable]
                public sealed class AnimationSettings
                {
                    [SerializeField] private bool _enabled = true;
                    [SerializeField] private bool _openPanelAnimation = true;
                    [SerializeField] private float _animationDuration = 0.15f;
                    
                    public bool Enabled => _enabled;
                    public bool OpenPanelAnimation => _openPanelAnimation;
                    public float AnimationDuration => _animationDuration;
                }
            }
            
            [Serializable]
            public sealed class OpenTriggerSettings
            {
                [SerializeField] private SelectedTriggerTypes _selectedTypes = SelectedTriggerTypes.ScreenButton;
                [SerializeField] private SelectedTriggerTypes _overrideOnMobile;
                
                [SerializeField] private Config _configs;
                
                public SelectedTriggerTypes SelectedTypes
                {
                    get
                    {
                        if (!Application.isMobilePlatform || _overrideOnMobile == 0) return _selectedTypes;

                        return _overrideOnMobile;
                    }
                }
                
                public Config Configs => _configs;

                [Serializable]
                public sealed class Config
                {
                    [SerializeField] private ScreenButtonConfig _screenButton;
                    [SerializeField] private TapOnCornerConfig _tapOnCorner;

                    public ScreenButtonConfig ScreenButton => _screenButton;
                    public TapOnCornerConfig TapOnCorner => _tapOnCorner;

                    [Serializable]
                    public sealed class ScreenButtonConfig
                    {
                        [SerializeField] private bool _draggable = true;
                        [SerializeField] private bool _strict = true;

                        [SerializeField] private TriggerPosition _alignment = TriggerPosition.TopRight;
                        [SerializeField] private float _indent = 16f; // 0 - 100
                        [SerializeField] private float _alpha = 1f; // 0f - 1f

                        public bool Draggable => _draggable;
                        public bool Strict => _strict;

                        public TriggerPosition Alignment => _alignment;
                        public float Indent => _indent;
                        public float Alpha => _alpha;
                    }
                    
                    [Serializable]
                    public sealed class TapOnCornerConfig
                    {
                        [SerializeField] private TapMode _mode;
                        
                        [SerializeField] private TriggerPosition _alignment = TriggerPosition.TopLeft;
                        [SerializeField] private float _alpha = 1f;
                        [SerializeField] private float _size = 64f;
                        
                        public TapMode Mode => _mode;
                        
                        public TriggerPosition Alignment => _alignment;
                        public float Alpha => _alpha;
                        public float Size => _size;
                        
                        [Serializable]
                        public enum TapMode
                        {
                            Tap,
                            [EnumMember(Value = "Hold [WIP]")] 
                            Hold,
                            [EnumMember(Value = "Tap & Hold [WIP]")]
                            TapAndHold,
                            [EnumMember(Value = "Swipe [WIP]")] 
                            Swipe,
                            [EnumMember(Value = "Hold & Swipe [WIP]")]
                            HoldAndSwipe,
                        }
                    }
                }

                public enum TriggerPosition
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

                [Flags]
                public enum SelectedTriggerTypes
                {
                    ScreenButton = 1 << 0,
                    TapOnCorner = 1 << 1,
                }
            }
            
            [Serializable]
            public sealed class InfoPanelSettings
            {
                [SerializeField] private bool _enabled = true;
                [SerializeField] private float _refreshRate = 0.25f;
                
                [SerializeField] private InfoBarElements _elements;
                
                public bool Enabled => _enabled;
                public float RefreshRate => _refreshRate;
                
                public InfoBarElements Elements => _elements;
                
                [Flags]
                public enum InfoBarElements
                {
                    Date = 1 << 0,
                    Time = 1 << 1,
                    Battery = 1 << 2,
                    MemoryUsage = 1 << 3,
                    InGameTime = 1 << 4,
                }
            }
            
            [Serializable]
            public sealed class SetupSettings
            {
#if UNITY_EDITOR
                [SerializeField] private bool _liveUpdateInEditor = true;
#endif
                [SerializeField] private LayerMask _layer;
                [SerializeField] private float _scrollSensitivity = 30;

                [SerializeField] private GraphicSetup _graphic;
                [SerializeField] private CanvasSetup _canvas;
                [SerializeField] private CanvasScalerSetup _canvasScaler;

#if UNITY_EDITOR
                public bool LiveUpdateInEditor => _liveUpdateInEditor;
#endif
                public LayerMask Layer => _layer;
                public float ScrollSensitivity => _scrollSensitivity;

                public GraphicSetup Graphic => _graphic;
                public CanvasSetup Canvas => _canvas;
                public CanvasScalerSetup CanvasScaler => _canvasScaler;
                
                [Serializable]
                public sealed class GraphicSetup
                {
                    [SerializeField] private int _sortingOrder = 20_000;
                    
                    public int SortingOrder => _sortingOrder;
                }
                
                [Serializable]
                public sealed class CanvasSetup
                {
                    [SerializeField] private RenderMode _renderMode = RenderMode.ScreenSpaceOverlay;
                    [SerializeField] private Camera _debugCamera;
                    
                    public RenderMode RenderMode => _renderMode;
                    public Camera DebugCamera => _debugCamera;
                }
                
                [Serializable]
                public sealed class CanvasScalerSetup
                {
                    [SerializeField] private ScaleMode _scaleMode = ScaleMode.ScaleWithScreenSize;
                    
                    // ConstantPixelSize
                    [SerializeField] private float _scaleFactor = 1;
                    
                    // ScaleWithScreenSize
                    [SerializeField] private Vector2 _referenceResolution = new Vector2(1920, 1080);
                    [SerializeField] private CanvasScaler.ScreenMatchMode _screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    [SerializeField] private float _matchWidthOrHeight = 0.75f; // 0f - 1f
                    
                    // ConstantPhysicalSize
                    [SerializeField] private float _defaultScreenDPI = 96;
                    [SerializeField] private float _fallbackScreenDPI = 96;
                    
                    [SerializeField] private float _referencePixelsPerUnit = 100;
                    
                    public ScaleMode ScaleMode => _scaleMode;
                    
                    public float ScaleFactor => _scaleFactor;
                    
                    public Vector2 ReferenceResolution => _referenceResolution;
                    public CanvasScaler.ScreenMatchMode ScreenMatchMode => _screenMatchMode;
                    public float MatchWidthOrHeight => _matchWidthOrHeight;
                    
                    public float DefaultScreenDPI => _defaultScreenDPI;
                    public float FallbackScreenDPI => _fallbackScreenDPI;
                    
                    public float ReferencePixelsPerUnit => _referencePixelsPerUnit;
                }
            }
            
            public enum EventSystemType
            {
                LegacyInputSystem,
                NewInputSystem,
            }
        }

        [Flags]
        public enum LogLevelMask
        {
            None,
            Log = 1,
            Warning = 1 << 1,
            Error = 1 << 2,
        }
    }
}