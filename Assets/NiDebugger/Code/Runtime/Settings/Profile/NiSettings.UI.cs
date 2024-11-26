using System;
using JetBrains.Annotations;
using NiDebugger.Core.Components;
using UnityEngine;
using UnityEngine.UI;
using ScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode;
using ScreenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

#if UNITY_EDITOR
using UnityEditor;
using System.Linq;
#endif

namespace NiDebugger
{
    internal sealed partial class NiSettings
    {
        [PublicAPI]
        [Serializable]
        public sealed class UISettings
        {
            [SerializeField] private bool _autoShowCursor = true;
            [SerializeField] private bool _autoGenEventSystem = true;
            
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
            
            [PublicAPI]
            [Serializable]
            public sealed class StylingSettings
            {
                [SerializeField] private bool _showDebuggerVersion = true;
                [SerializeField] private float _backgroundAlpha = 1f;
                
                [SerializeField] private string _theme;
                
                [SerializeField] private AnimationSettings _animations;
                
                public bool ShowDebuggerVersion => _showDebuggerVersion;
                public float BackgroundAlpha => _backgroundAlpha;
                
                public string Theme => _theme;
                
                public AnimationSettings Animations => _animations;
                
                [PublicAPI]
                [Serializable]
                public sealed class AnimationSettings
                {
                    [SerializeField] private bool _enabled = true;
                    [SerializeField] private bool _openPanelAnimation = true;
                    [SerializeField] private float _duration = 0.15f;
                    
                    public bool Enabled => _enabled;
                    public bool OpenPanelAnimation => _openPanelAnimation;
                    public float Duration => _duration;
                }
            }
            
            [PublicAPI]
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
                        if (Application.isMobilePlatform && _overrideOnMobile > 0)
                        {
                            return _overrideOnMobile;
                        }
                        
                        return _selectedTypes;
                    }
                }
                
                public Config Configs => _configs;

                [PublicAPI]
                [Serializable]
                public sealed class Config
                {
                    [SerializeField] private ScreenButtonConfig _screenButton;
                    [SerializeField] private InvisibleTriggerConfig _invisibleTrigger;

                    public ScreenButtonConfig ScreenButton => _screenButton;
                    public InvisibleTriggerConfig InvisibleTrigger => _invisibleTrigger;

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
                    
                    [PublicAPI]
                    [Serializable]
                    public sealed class InvisibleTriggerConfig
                    {
                        [SerializeField] private MixedConditionButton.ClickMode _mode;
                        
                        [SerializeField] private TriggerPosition _alignment = TriggerPosition.TopLeft;
                        [SerializeField] private float _alpha = 1f; // 0f - 1f
                        [SerializeField] private float _size = 64f; // 8f - 128f

                        [SerializeField] private byte _clickCount = 1;
                        [SerializeField] private float _pressDuration = 0.9f;
                        [SerializeField] private float _swipeThreshold = 50f;
                        
                        public MixedConditionButton.ClickMode Mode => _mode;
                        
                        public TriggerPosition Alignment => _alignment;
                        public float Alpha => _alpha;
                        public float Size => _size;

                        public byte ClickCount => _clickCount;
                        public float PressDuration => _pressDuration;
                        public float SwipeThreshold => _swipeThreshold;
                    }
                }

                [PublicAPI]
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

                [PublicAPI]
                [Flags]
                public enum SelectedTriggerTypes
                {
                    ScreenButton = 1 << 0,
                    InvisibleTrigger = 1 << 1,
                }
            }
            
            [PublicAPI]
            [Serializable]
            public sealed class InfoPanelSettings
            {
                [SerializeField] private bool _enabled = true;
                [SerializeField] private float _refreshRate = 0.25f;
                
                [SerializeField] private InfoBarElements _elements = (InfoBarElements)int.MaxValue;
                
                public bool Enabled => _enabled;
                public float RefreshRate => _refreshRate;
                
                public InfoBarElements Elements => _elements;
                
                [PublicAPI]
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
            
            [PublicAPI]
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
                
                [PublicAPI]
                [Serializable]
                public sealed class GraphicSetup
                {
                    [SerializeField] private int _sortingOrder = 20_000;
                    
                    public int SortingOrder => _sortingOrder;
                }
                
                [PublicAPI]
                [Serializable]
                public sealed class CanvasSetup
                {
                    [SerializeField] private RenderMode _renderMode = RenderMode.ScreenSpaceOverlay;
                    [SerializeField] private Camera _debugCamera;
                    
                    public RenderMode RenderMode => _renderMode;
                    public Camera DebugCamera => _debugCamera;
                }
                
                [PublicAPI]
                [Serializable]
                public sealed class CanvasScalerSetup
                {
                    [SerializeField] private ScaleMode _scaleMode = ScaleMode.ScaleWithScreenSize;
                    
                    // ConstantPixelSize
                    [SerializeField] private float _scaleFactor = 1;
                    
                    // ScaleWithScreenSize
                    [SerializeField] private Vector2 _referenceResolution = new(1920, 1080);
                    [SerializeField] private ScreenMatchMode _screenMatchMode = ScreenMatchMode.MatchWidthOrHeight;
                    [SerializeField] private float _matchWidthOrHeight = 0.75f; // 0f - 1f
                    
                    // ConstantPhysicalSize
                    [SerializeField] private float _defaultScreenDPI = 96;
                    [SerializeField] private float _fallbackScreenDPI = 96;
                    
                    [SerializeField] private float _referencePixelsPerUnit = 100;
                    
                    public ScaleMode ScaleMode => _scaleMode;
                    
                    public float ScaleFactor => _scaleFactor;
                    
                    public Vector2 ReferenceResolution => _referenceResolution;
                    public ScreenMatchMode ScreenMatchMode => _screenMatchMode;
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
    }
}