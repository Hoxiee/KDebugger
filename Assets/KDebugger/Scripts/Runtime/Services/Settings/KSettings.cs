using System;
using KDebugger.Core.Attributes;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.MarkupAttributes;
using KDebugger.Plugins.ShizoGames.Extensions;
using KDebugger.Services.TabSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KDebugger.Services.Settings
{
    [CreateAssetMenu(menuName = "KDebugger/Settings Profile", fileName = "New Settings", order = 111)]
    public sealed class KSettings : ScriptableObject, IDebugService
    {
        [TabScope("Tabs", "Main|UI|Shortcuts|Other", true)]
        [Tab("Tabs/Main")]
        [SerializeField] private bool _enableExamples;
        [Space]
        [SerializeField] private DebugTab[] _tabs = Array.Empty<DebugTab>();
        
        [Tab("Tabs/UI")]
        [SerializeField] private UISettings _ui = new UISettings();
        
        [Tab("Tabs/Shortcuts")]
        [SerializeField] private ShortcutSettings _shortcuts = new ShortcutSettings();
        
        [Tab("Tabs/Other")]
        [SerializeField] private OtherSettings _other = new OtherSettings();
        
        public bool EnableExamples => _enableExamples;
        
        public DebugTab[] Tabs => _tabs;
        
        public UISettings UI => _ui;
        public ShortcutSettings Shortcuts => _shortcuts;
        public OtherSettings Other => _other;
        
        [Serializable]
        [MarkedUpType(false, false)]
        public sealed class UISettings
        {
            [SerializeField] private bool _autoShowCursor = true;
            [SerializeField] private bool _autoGenEventSystem = true;
            [SerializeField] private InputSystemType _generatedInputSystemType =
#if ENABLE_INPUT_SYSTEM
                InputSystemType.NewInputSystem;
#else
                InputSystemType.LegacyInputSystem;
#endif
            
            [TitleGroup("Visual", space: 6)]
            [SerializeField] private bool _showVersion = true;
            [SerializeField] private bool _enableAnimations = true;
            [SerializeField] private bool _openPanelAnimation = true;
            
            [Space]
            [SerializeField] private float _animationDuration = 0.15f;
            
            [TitleGroup("Categories", space: 6)]
            [Foldout("Setup")]
            [SerializeField] private SetupSettings _setup = new SetupSettings();
            
            [Foldout("Info Panel")]
            [SerializeField] private InfoPanelSettings _infoPanel = new InfoPanelSettings();
            
            [Foldout("Opening Button")]
            [SerializeField] private OpeningButtonSettings _openingButton = new OpeningButtonSettings();
            
            public bool AutoShowCursor => _autoShowCursor;
            public bool AutoGenEventSystem => _autoGenEventSystem;
            public InputSystemType GeneratedInputSystemType => _generatedInputSystemType;
            
            public bool ShowVersion => _showVersion;
            public bool EnableAnimations => _enableAnimations;
            public bool OpenPanelAnimation => _openPanelAnimation;
            
            public float AnimationDuration => _animationDuration;
            
            public SetupSettings Setup => _setup;
            public InfoPanelSettings InfoPanel => _infoPanel;
            public OpeningButtonSettings OpeningButton => _openingButton;
            
            [Serializable]
            [MarkedUpType(false, false)]
            public sealed class SetupSettings
            {
                [SerializeField] private bool _liveUpdateInEditor = true;
                
                [TabScope("Tabs", "Main|Graphic|Canvas|Other", true, space: 8)]
                [Tab("Tabs/Main")]
                [SerializeField, Layer] private int _layer;
                
                [Space]
                [SerializeField] private float _scrollSensitivity = 15;
                
                [Tab("Tabs/Graphic")]
                [SerializeField] private GraphicSetup _graphic = new GraphicSetup();
                
                [Tab("Tabs/Canvas")]
                [TitleGroup("./Canvas", true)]
                [SerializeField] private CanvasSetup _canvas = new CanvasSetup();
                
                [TitleGroup("../Canvas Scaler", true, space: 6)]
                [SerializeField] private CanvasScalerSetup _canvasScaler = new CanvasScalerSetup();
                
                [Tab("Tabs/Other")]
                [SerializeField] private OtherSetup _other = new OtherSetup();
                
                public bool LiveUpdateInEditor => _liveUpdateInEditor;
                
                public LayerMask Layer => _layer;
                
                public float ScrollSensitivity => _scrollSensitivity;
                
                public GraphicSetup Graphic => _graphic;
                public CanvasSetup Canvas => _canvas;
                public CanvasScalerSetup CanvasScaler => _canvasScaler;
                public OtherSetup Other => _other;
                
                [Serializable]
                [MarkedUpType(false, false)]
                public sealed class GraphicSetup
                {
                    [SerializeField] private int _sortingOrder = 20_000;
                    
                    public int SortingOrder => _sortingOrder;
                }
                
                [Serializable]
                [MarkedUpType(false, false)]
                public sealed class CanvasSetup
                {
                    [SerializeField] private RenderMode _renderMode = RenderMode.ScreenSpaceOverlay;
                    
                    [ShowIf("RenderModeIsScreenSpaceCamera")]
                    [SerializeField] private Camera _camera;
                    
                    public RenderMode RenderMode => _renderMode;
                    public Camera Camera => _camera;
                    
#if UNITY_EDITOR
                    private bool RenderModeIsScreenSpaceCamera => _renderMode == RenderMode.ScreenSpaceCamera;
#endif
                }
                
                [Serializable]
                [MarkedUpType(false, false)]
                public sealed class CanvasScalerSetup
                {
                    [SerializeField] private CanvasScaler.ScaleMode _scaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    
                    // ConstantPixelSize
                    [ShowIfGroup("ConstantPixelSize", "ScaleModeIsConstantPixelSize")]
                    [Space]
                    [SerializeField] private float _scaleFactor = 1;
                    [EndGroup]
                    
                    // ScaleWithScreenSize
                    [ShowIfGroup("ScaleWithScreenSize", "RenderModeIsScaleWithScreenSize")]
                    [Space]
                    [SerializeField] private Vector2 _referenceResolution = new Vector2(1920, 1080);
                    [SerializeField] private CanvasScaler.ScreenMatchMode _screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    [SerializeField, Range(0, 1)] private float _matchWidthOrHeight = 0.75f;
                    [EndGroup]
                    
                    // ConstantPhysicalSize
                    [ShowIfGroup("ConstantPhysicalSize", "RenderModeIsConstantPhysicalSize")]
                    [Space]
                    [SerializeField] private float _defaultScreenDPI = 96;
                    [SerializeField] private float _fallbackScreenDPI = 96;
                    [EndGroup]
                    
                    [Space]
                    [SerializeField] private float _referencePixelsPerUnit = 100;
                    
                    public CanvasScaler.ScaleMode ScaleMode => _scaleMode;
                    public float ReferencePixelsPerUnit => _referencePixelsPerUnit;
                    
                    public Vector2 ReferenceResolution => _referenceResolution;
                    
                    public CanvasScaler.ScreenMatchMode ScreenMatchMode => _screenMatchMode;
                    public float MatchWidthOrHeight => _matchWidthOrHeight;
                    public float ScaleFactor => _scaleFactor;
                    
                    public float DefaultScreenDPI => _defaultScreenDPI;
                    public float FallbackScreenDPI => _fallbackScreenDPI;

#if UNITY_EDITOR
                    private bool ScaleModeIsConstantPixelSize => _scaleMode == UnityEngine.UI.CanvasScaler.ScaleMode.ConstantPixelSize;
                    private bool RenderModeIsScaleWithScreenSize => _scaleMode == UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    private bool RenderModeIsConstantPhysicalSize => _scaleMode == UnityEngine.UI.CanvasScaler.ScaleMode.ConstantPhysicalSize;
#endif
                }
                
                [Serializable]
                [MarkedUpType(false, false)]
                public sealed class OtherSetup
                {
                    [SerializeField] private float _scrollSensitivity = 15;
                    
                    public float ScrollSensitivity => _scrollSensitivity;
                }
            }
            
            [Serializable]
            [MarkedUpType(false, false)]
            public sealed class InfoPanelSettings
            {
                [SerializeField] private bool _enabled = true;
                [SerializeField] private float _refreshRate = 0.25f;
                
                [Space]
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
            [MarkedUpType(false, false)]
            public sealed class OpeningButtonSettings
            {
                [SerializeField] private bool _enable = true;
                [SerializeField] private bool _autoEnableOnMobile = true;
                
                [TitleGroup("Behaviour", space: 6)]
                [SerializeField] private bool _draggable = true;
                [SerializeField] private bool _strict = true;
                
                [TitleGroup("Visual", space: 6)]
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
        [MarkedUpType(false, false)]
        public sealed class ShortcutSettings
        {
            [SerializeField] private bool _enable = true;
            [SerializeField] private bool _closePanelOnEscape = true;
            
            [Space]
            [SerializeField] private KeyboardShortcut[] _allShortcuts;
            
            public bool Enable => _enable;
            public bool ClosePanelOnEscape => _closePanelOnEscape;
            
            public KeyboardShortcut[] AllShortcuts => _allShortcuts;
            
            [Serializable]
            public class KeyboardShortcut
            {
                [SerializeField] private string _action;
                
                [Space]
                [SerializeField] private bool _alt;
                [SerializeField] private bool _ctrl;
                [SerializeField] private bool _shift;
                [SerializeField] private KeyCode _key;
                
                public string Action => _action;
                
                public bool Alt => _alt;
                public bool Ctrl => _ctrl;
                public bool Shift => _shift;
                public KeyCode Key => _key;
                
#if ENABLE_INPUT_SYSTEM
                private Key _inputSystemKey;
                
                public Key InputSystemKey => _inputSystemKey != UnityEngine.InputSystem.Key.None 
                    ? _inputSystemKey 
                    : _inputSystemKey = _key.ToInputSystemKey();
#endif
            }
        }

        [Serializable]
        [MarkedUpType(false, false)]
        public sealed class OtherSettings
        {
            [SerializeField] private float _fpsCounterPollingTime = 0.5f;

            public float FpsCounterPollingTime => _fpsCounterPollingTime;
        }
    }
}