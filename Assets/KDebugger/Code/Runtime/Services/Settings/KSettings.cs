using System;
using System.Linq;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Styling;
using KDebugger.Services.Tabs;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;
using ScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode;

#if ENABLE_INPUT_SYSTEM
using KDebugger.Plugins.ShizoGames.Extensions;
using UnityEngine.InputSystem;
#endif

namespace KDebugger.Services.Settings
{
    [HideMonoScript]
    [DeclareTabGroup("Tabs")]
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Settings Profile", fileName = "New Settings", order = MenuPaths.ITEM_ORDER_SETTINGS)]
    public sealed class KSettings : DebugScriptableObject, IDebugService
    {
        [GroupNext("Tabs"), Tab("Main")]
        [SerializeField] private LogTypeLevel _logLevel = (LogTypeLevel)int.MaxValue;
        [SerializeField] private bool _enableExamples;
        [SerializeField] private bool _collectGarbageAfterStartup = true;
        
        [Space]
        [SerializeField] private bool _enableAboutTab = true;
        [SerializeField] private bool _enableSettingsTab = true;
        
        [Space]
        [ListDrawerSettings(AlwaysExpanded = true)]
        [SerializeField] private DebugTabDefinition[] _tabs = Array.Empty<DebugTabDefinition>();
        
        [Group("Tabs"), Tab("UI")]
        [InlineProperty, HideLabel]
        [SerializeField] private UISettings _ui = new UISettings();
        
        [Group("Tabs"), Tab("Shortcuts")]
        [InlineProperty, HideLabel]
        [SerializeField] private ShortcutSettings _shortcuts = new ShortcutSettings();
        
        [Group("Tabs"), Tab("Other")]
        [InlineProperty, HideLabel]
        [SerializeField] private OtherSettings _other = new OtherSettings();

        public LogTypeLevel LogLevel => _logLevel;
        public bool EnableExamples => _enableExamples;
        public bool CollectGarbageAfterStartup => _collectGarbageAfterStartup;

        internal bool EnableAboutTab => _enableAboutTab;
        internal bool EnableSettingsTab => _enableSettingsTab;
        
        internal DebugTabDefinition[] Tabs => _tabs;
        
        public UISettings UI => _ui;
        public ShortcutSettings Shortcuts => _shortcuts;
        public OtherSettings Other => _other;

        [DeclareFoldoutGroup("Setup")]
        [DeclareFoldoutGroup("Info Panel")]
        [DeclareFoldoutGroup("Opening Button")]
        [Serializable]
        public sealed class UISettings
        {
            [SerializeField] private bool _autoShowCursor = true;
            [SerializeField] private bool _autoGenEventSystem = true;
            
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER) || (!ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER)
            [ReadOnly]
#endif
            [ShowIf(nameof(_autoGenEventSystem))]
            [SerializeField] private InputSystemType _generatedInputSystemType =
#if ENABLE_INPUT_SYSTEM
                InputSystemType.NewInputSystem;
#else
                InputSystemType.LegacyInputSystem;
#endif
            
            // TODO: Write a validator that will automatically set the default theme.
            [Title("Styling")]
            [Dropdown("EditorProp_ThemeList")]
            [SerializeField] private Theme _theme;
            
            [Space]
            [SerializeField] private bool _showVersion = true;
            [SerializeField] private bool _enableAnimations = true;
            [SerializeField] private bool _openPanelAnimation = true;
            
            [Space]
            [SerializeField] private float _animationDuration = 0.15f;
            
            [InlineProperty, HideLabel] [Group("Setup")]
            [SerializeField] private SetupSettings _setup = new SetupSettings();
            
            [InlineProperty, HideLabel] [Group("Info Panel")]
            [SerializeField] private InfoPanelSettings _infoPanel = new InfoPanelSettings();
            
            [InlineProperty, HideLabel] [Group("Opening Button")]
            [SerializeField] private OpeningButtonSettings _openingButton = new OpeningButtonSettings();
            
            public Theme Theme => _theme;
            
            public bool AutoShowCursor => _autoShowCursor;
            public bool AutoGenEventSystem => _autoGenEventSystem;
            
            [UsedImplicitly]
            public InputSystemType GeneratedInputSystemType => _generatedInputSystemType;
            
            public bool ShowVersion => _showVersion;
            public bool EnableAnimations => _enableAnimations;
            public bool OpenPanelAnimation => _openPanelAnimation;
            
            public float AnimationDuration => _animationDuration;
            
            public SetupSettings Setup => _setup;
            public InfoPanelSettings InfoPanel => _infoPanel;
            public OpeningButtonSettings OpeningButton => _openingButton;
            
            #region EDITOR - TRI INSPECTOR
            
#if UNITY_EDITOR
            [UsedImplicitly]
            private TriDropdownList<Theme> EditorProp_ThemeList
            {
                get
                {
                    var list = new TriDropdownList<Theme>();
                    
                    if (!KBootSettings.TryGetInstance(out var bootSettings)) return list;
                    
                    foreach (var theme in bootSettings.ThemeDatabase.Themes)
                    {
                        list.Add(theme.Name, theme);
                    }
                    
                    return list;
                }
            }
#endif
            
            #endregion
            
            [Serializable]
            [DeclareTabGroup("Setup Tabs")]
            public sealed class SetupSettings
            {
                [SerializeField] private bool _liveUpdateInEditor = true;
                
                [Title("Object")]
                [GroupNext("Setup Tabs"), Tab("Main")]
                [SerializeField] private LayerMask _layer;
                
                [Title("Scroll Rect")]
                [SerializeField] private float _scrollSensitivity = 30;
                
                [GroupNext("Setup Tabs"), Tab("Graphic")]
                [InlineProperty, HideLabel]
                [SerializeField] private GraphicSetup _graphic = new GraphicSetup();
                
                [Title("Canvas")]
                [GroupNext("Setup Tabs"), Tab("Canvas")]
                [InlineProperty, HideLabel]
                [SerializeField] private CanvasSetup _canvas = new CanvasSetup();
                
                [Title("Canvas Scaler")]
                [InlineProperty, HideLabel]
                [SerializeField] private CanvasScalerSetup _canvasScaler = new CanvasScalerSetup();
                
                public bool LiveUpdateInEditor => _liveUpdateInEditor;
                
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
                    
                    [PropertySpace(SpaceBefore = 8f)]
                    [ShowIf(nameof(_renderMode), RenderMode.ScreenSpaceCamera)]
                    [InfoBox("Leave the field blank to use the default camera.", visibleIf: "EditorProp_NoDebugCamera")]
                    [InlineEditor, AssetsOnly]
                    [SerializeField] private Camera _debugCamera;
                    
                    public RenderMode RenderMode => _renderMode;
                    
                    public Camera DebugCamera => _debugCamera;
                    
                    #region EDITOR - TRI INSPECTOR
                    
#if UNITY_EDITOR
                    [UsedImplicitly]
                    private bool EditorProp_NoDebugCamera => !_debugCamera && _renderMode == RenderMode.ScreenSpaceCamera;
#endif
                    
                    #endregion
                }
                
                [Serializable]
                public sealed class CanvasScalerSetup
                {
                    [SerializeField] private ScaleMode _scaleMode = ScaleMode.ScaleWithScreenSize;
                    
                    // ConstantPixelSize
                    [ShowIf(nameof(_scaleMode), ScaleMode.ScaleWithScreenSize)]
                    [Space]
                    [SerializeField] private float _scaleFactor = 1;
                    
                    // ScaleWithScreenSize
                    [ShowIf(nameof(_scaleMode), ScaleMode.ScaleWithScreenSize)]
                    [Space]
                    [SerializeField] private Vector2 _referenceResolution = new Vector2(1920, 1080);
                    
                    [ShowIf(nameof(_scaleMode), ScaleMode.ScaleWithScreenSize)]
                    [SerializeField] private CanvasScaler.ScreenMatchMode _screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    
                    [ShowIf(nameof(_scaleMode), ScaleMode.ScaleWithScreenSize)]
                    [SerializeField, Range(0, 1)] private float _matchWidthOrHeight = 0.75f;
                    
                    // ConstantPhysicalSize
                    [ShowIf(nameof(_scaleMode), ScaleMode.ConstantPhysicalSize)]
                    [Space]
                    [SerializeField] private float _defaultScreenDPI = 96;
                    
                    [ShowIf(nameof(_scaleMode), ScaleMode.ConstantPhysicalSize)]
                    [SerializeField] private float _fallbackScreenDPI = 96;
                    
                    [Space]
                    [SerializeField] private float _referencePixelsPerUnit = 100;
                    
                    public ScaleMode ScaleMode => _scaleMode;
                    public float ReferencePixelsPerUnit => _referencePixelsPerUnit;
                    
                    public Vector2 ReferenceResolution => _referenceResolution;
                    
                    public CanvasScaler.ScreenMatchMode ScreenMatchMode => _screenMatchMode;
                    public float MatchWidthOrHeight => _matchWidthOrHeight;
                    public float ScaleFactor => _scaleFactor;
                    
                    public float DefaultScreenDPI => _defaultScreenDPI;
                    public float FallbackScreenDPI => _fallbackScreenDPI;
                }
            }
            
            [DeclareFoldoutGroup("Elements")]
            [Serializable]
            public sealed class InfoPanelSettings
            {
                [SerializeField] private bool _enabled = true;
                [SerializeField] private float _refreshRate = 0.25f;
                
                [Space]
                [Group("Elements")]
                [InlineProperty, HideLabel]
                [SerializeField] private InfoBarElements _elements = new InfoBarElements();
                
                public bool Enabled => _enabled;
                public float RefreshRate => _refreshRate;
                
                public InfoBarElements Elements => _elements;
                
                [Serializable]
                public class InfoBarElements
                {
                    public bool Date = true;
                    public bool Time = true;
                    public bool Battery = true;
                    public bool MemoryUsage = true;
                    public bool InGameTime = true;
                }
            }
            
            [Serializable]
            public sealed class OpeningButtonSettings
            {
                [SerializeField] private bool _enabled = true;
                [SerializeField] private bool _autoEnableOnMobile = true;
                
                [Title("Behaviour")]
                [SerializeField] private bool _draggable = true;
                [SerializeField] private bool _strict = true;
                
                [Title("Visual")]
                [SerializeField] private ButtonPosition _alignment = ButtonPosition.TopRight;
                [SerializeField, Range(0, 100)] private float _indent = 16f;
                [SerializeField, Range(0, 1)] private float _alpha = 1f;
                
                public bool Enabled => _enabled;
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
                LegacyInputSystem,
#if ENABLE_INPUT_SYSTEM
                NewInputSystem,
#endif
            }
        }
        
        [Serializable]
        public sealed class ShortcutSettings
        {
            [SerializeField] private bool _enable = true;
            [SerializeField] private bool _closePanelOnEscape = true;
            
            [PropertySpace]
            [EnableIf(nameof(_enable))]
            [ValidateInput("Editor_Validation_AllShortcuts")]
            [TableList(AlwaysExpanded = true)]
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
            
            public KeyboardShortcut[] AllShortcuts => _allShortcuts;
            
            #region EDITOR - TRI INSPECTOR
            
#if UNITY_EDITOR
            [UsedImplicitly]
            private TriValidationResult Editor_Validation_AllShortcuts()
            {
                if (!KBootSettings.TryGetInstance(out var bootSettings))
                {
                    return TriValidationResult.Error("BootSettings was not found.");
                }

                var commands = bootSettings.Commands;

                if (!commands)
                {
                    return TriValidationResult.Error("CommandHolder is not set in BootSettings.");
                }
                
                if (_allShortcuts == null || _allShortcuts.Length == 0)
                {
                    return TriValidationResult.Info("The list contains no shortcuts.");
                }
                
                var hasDuplicates = _allShortcuts
                    .GroupBy(x => new { x.Alt, x.Ctrl, x.Shift, x.Key })
                    .Any(g => g.Count() > 1);
                
                return hasDuplicates 
                    ? TriValidationResult.Warning("The list contains conflicting shortcuts.") 
                    : TriValidationResult.Valid;
            }
#endif
            
            #endregion
            
            [Serializable]
            public class KeyboardShortcut
            {
                [EnumToggleButtons]
                [SerializeField] private Modifiers _modifiers;
                
                [SerializeField] private KeyCode _key;
                
                [KDebugger.Plugins.TriInspector.Dropdown("EditorProp_ActionList", ValidationMessageType = TriMessageType.None)]
                [SerializeField] private string _action;

                public string Action => _action;
                
                public bool Alt => (_modifiers & Modifiers.Alt) != 0;
                public bool Ctrl => (_modifiers & Modifiers.Ctrl) != 0;
                public bool Shift => (_modifiers & Modifiers.Shift) != 0;
                public KeyCode Key => _key;
                
#if ENABLE_INPUT_SYSTEM
                private Key _inputSystemKey;
                
                public Key InputSystemKey => _inputSystemKey != UnityEngine.InputSystem.Key.None 
                    ? _inputSystemKey 
                    : _inputSystemKey = _key.ToInputSystemKey();
#endif

                internal KeyboardShortcut(Modifiers modifiers, KeyCode key, string action)
                {
                    _modifiers = modifiers;
                    _key = key;
                    _action = action;
                }
                
                #region EDITOR - TRI INSPECTOR
                
#if UNITY_EDITOR
                [UsedImplicitly]
                private TriDropdownList<string> EditorProp_ActionList
                {
                    get
                    {
                        var list = new TriDropdownList<string>
                        {
                            { "[None]", string.Empty }
                        };
                        
                        if (!KBootSettings.TryGetInstance(out var bootSettings)) return list;
                        
                        var commands = bootSettings.Commands;
                        
                        if (!commands) return list;

                        foreach (var command in commands.Commands)
                        {
                            list.Add(command.Name, command.Alias);
                        }
                        
                        return list;
                    }
                }
#endif
                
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
        public sealed class OtherSettings
        {
            [Multiline(8)]
            [SerializeField] private string _projectDescription = string.Empty;
            
            [Space]
            [SerializeField] private float _fpsCounterPollingTime = 0.5f;

            [Space]
            [SerializeField] private SettingGroups _enabledSettingGroups = (SettingGroups)int.MaxValue;
            
            public string ProjectDescription => _projectDescription;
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
        
        [Flags]
        public enum LogTypeLevel
        {
            None,
            Log = 1,
            Warning = 1 << 1,
            Error = 1 << 2,
        }
    }
}