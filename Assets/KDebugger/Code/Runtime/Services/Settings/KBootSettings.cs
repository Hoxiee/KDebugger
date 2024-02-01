using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Commands;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
using KDebugger.Services.Styling;
using KDebugger.Services.VisualParameters;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Settings
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Boot Settings", fileName = "Boot Settings", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    [HideMonoScript]
    [DeclareTabGroup("Tabs")]
    public sealed class KBootSettings : DebugScriptableObject, IDebugService
    {
        internal const string RESOURCES_PATH = "KDebugger/Internal/Boot Settings";
        
        private static KBootSettings _instance;
        
        internal static KBootSettings Instance
        {
            get
            {
                if (_instance) return _instance;
                
                _instance = Resources.Load<KBootSettings>(RESOURCES_PATH);
                
                return _instance ??= CreateInstance<KBootSettings>();
            }
        }

        [GroupNext("Tabs"), Tab("Main")]
        [SerializeField] private InitializationMode _initMode = InitializationMode.Automatic;
        [SerializeField] private bool _enableAuth;

        [Title("Auth [WIP]")]
        [ShowIf(nameof(_enableAuth))]
        [InlineProperty, HideLabel] 
        [SerializeField] private AuthSettings _auth;

        [Title("Settings")]
        [Required]
        [SerializeField] private KSettings _settings;

        [Title("Override Settings")] 
        [InlineProperty, HideLabel] 
        [SerializeField] private SettingOverride _overrides;

        [GroupNext("Tabs"), Tab("Internal")] 
        [Title("Implementations")] 
        [SerializeReference] private IEventBus _eventBus;
        
        [Title("Prefabs")] 
        [Required] 
        [SerializeField] private DebugPanel _debugPanelPrefab;
    
        [Title("Scriptable Objects")]
        [Required]
#if !UNITY_2021_2_OR_NEWER
        [InlineEditor]
#endif
        [SerializeField] private CommandHolder _commands;
        
        [Required]
#if !UNITY_2021_2_OR_NEWER
        [InlineEditor]
#endif
        [SerializeField]
        private VisualParameterHolder _visualParameters;
        
        [Required]
#if !UNITY_2021_2_OR_NEWER
        [InlineEditor]
#endif
        [SerializeField]
        private ThemeDatabase _themeDatabase;
        
        private KSettings _currentSettings;
        
        internal static event Action OnAuthSuccess;
        
        /// <remarks>Setter only for Editor!</remarks>
        public static InitializationMode InitMode
        {
            get => Instance._initMode;
#if UNITY_EDITOR
            internal set => Instance._initMode = value;
#endif
        }
        
        /// <remarks>Setter only for Editor!</remarks>
        public static bool EnableAuth
        {
            get => Instance._enableAuth;
#if UNITY_EDITOR
            internal set => Instance._enableAuth = value;
#endif
        }

        public static AuthSettings Auth => Instance._auth;
        
        internal static IEventBus EventBusImpl => Instance._eventBus;
        
        internal static DebugPanel DebugPanelPrefab => Instance._debugPanelPrefab;
        
        internal static CommandHolder Commands => Instance._commands;
        internal static VisualParameterHolder VisualParameters => Instance._visualParameters;
        internal static ThemeDatabase ThemeDatabase => Instance._themeDatabase;
        
        public static KSettings CurrentSettings => Instance._currentSettings
            ? Instance._currentSettings
            : Instance._currentSettings = Instance.GetCurrentSettings();
        
        public static bool TryAuth(string accessCode)
        {
            if (Instance._auth.TryAuth(accessCode))
            {
                OnAuthSuccess?.Invoke();
                
                return true;
            }
            
            return false;
        }
        
        private KSettings GetCurrentSettings()
        {
#if UNITY_EDITOR
            return TryGetSettings(_overrides.EditorSettings);
#elif UNITY_STANDALONE_WIN
            return TryGetSettings(_overrides.WindowsSettings);
#elif UNITY_STANDALONE_OSX
            return TryGetSettings(_overrides.OSXSettings);
#elif UNITY_STANDALONE_LINUX
            return TryGetSettings(_overrides.LinuxSettings);
#elif UNITY_WEBGL
            return TryGetSettings(_overrides.WebglSettings);
#elif UNITY_ANDROID
            return TryGetSettings(_overrides.AndroidSettings);
#elif UNITY_IOS
            return TryGetSettings(_overrides.IOSSettings);
#else
            return _settings;
#endif
        }
        
        /// <summary>
        /// Attempts to get the specified KSettings, falling back to the default settings if it doesn't exist.
        /// </summary>
        private KSettings TryGetSettings(KSettings settings)
        {
            return settings ? settings : _settings;
        }

        public enum InitializationMode
        {
            Disabled,
            Manual,
            Automatic,
            
        }
        
        [Serializable]
        public sealed class AuthSettings
        {
            [SerializeField] private AuthScreen _screen = AuthScreen.Pin;
            [SerializeField] private bool _everyTime;
            [SerializeField] private bool _saveStateToPlayerPrefs;
            [SerializeField] private string _accessCode = "0000";

            public bool AuthSuccess { get; private set; }
            
            internal AuthScreen Screen => _screen;

            internal bool EveryTime => _everyTime;

            internal bool SaveStateToPlayerPrefs => _saveStateToPlayerPrefs;

            public bool TryAuth(string accessCode)
            {
                return AuthSuccess = _accessCode == accessCode;
            }
            
            public enum AuthScreen
            {
                Pin,
            }
        }
        
        [Serializable]
        public sealed class SettingOverride
        {
            [SerializeField] private KSettings _editorSettings;
            [SerializeField] private KSettings _windowsSettings;
            [SerializeField] private KSettings _osxSettings;
            [SerializeField] private KSettings _linuxSettings;
            [SerializeField] private KSettings _webglSettings;
            [SerializeField] private KSettings _androidSettings;
            [SerializeField] private KSettings _iosSettings;
            
            public KSettings EditorSettings => _editorSettings;
            public KSettings WindowsSettings => _windowsSettings;
            public KSettings OSXSettings => _osxSettings;
            public KSettings LinuxSettings => _linuxSettings;
            public KSettings WebglSettings => _webglSettings;
            public KSettings AndroidSettings => _androidSettings;
            public KSettings IOSSettings => _iosSettings;
        }
    }
}