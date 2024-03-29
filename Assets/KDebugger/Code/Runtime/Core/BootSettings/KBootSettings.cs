using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Core.OnScreenMessages;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Commands;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using KDebugger.Services.Styling;
using KDebugger.Services.VisualParameters;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.ShizoUtility;
#endif

namespace KDebugger.Core
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Boot Settings", fileName = "Boot Settings", order = MenuPaths.ITEM_ORDER_INTERNAL)]
#endif
    internal sealed class KBootSettings : DebugScriptableObject
    {
        private const string RESOURCE_PATH = "KDebugger/Internal/Boot Settings";
        
        private static KBootSettings _instance;
        internal static KBootSettings Instance
        {
            get
            {
                if (_instance) return _instance;
                
                _instance = Resources.Load<KBootSettings>(RESOURCE_PATH);
                
                return _instance ??= CreateInstance<KBootSettings>();
            }
        }

#if UNITY_EDITOR
        [SerializeField, HideInInspector] private string _projectID;
#endif
        
        [SerializeField] private InitializationMode _initMode = InitializationMode.Automatic;
        [SerializeField] private bool _enableAuth;
        [SerializeField] private AuthSettings _auth;
        [SerializeField] private KSettings _settings;
        [SerializeField] private SettingOverride _overrides;
        [SerializeReference, Ref] private IEventBus _eventBus = new BasicEventBus();
        [SerializeField] private DebugPanel _debugPanelPrefab;
        [SerializeField] private DebugMessagesController _onScreenMessagesControllerPrefab;
        [SerializeField] private CommandHolder _commands;
        [SerializeField] private VisualParameterHolder _visualParameters;
        [SerializeField] private ThemeDatabase _themeDatabase;
        
#if KDEBUGGER_DEV
        [ReadOnly]
#endif
        [Space]
        [SerializeField] private CustomServiceProvider[] _customServiceProviders;
        
        private KSettings _currentSettings;
        
        public static event Action OnAuthSuccess;
        
#if UNITY_EDITOR
        /// <remarks>Property only for Editor!</remarks>
        internal static string ProjectID
        {
            get => Instance._projectID;
            set
            {
                if (!string.IsNullOrEmpty(Instance._projectID))
                {
                    if (!string.Equals(Instance._projectID, value, StringComparison.OrdinalIgnoreCase))
                    {
                        Instance._projectID = value;
                    }
                    
                    return;
                }
                
                Instance._projectID = value;
            }
        }
#endif
        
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
        
        public static IEventBus EventBusImpl => Instance._eventBus;
        
        public static DebugPanel DebugPanelPrefab => Instance._debugPanelPrefab;
        public static DebugMessagesController OnScreenMessagesControllerPrefab => Instance._onScreenMessagesControllerPrefab;
        
        public static CommandHolder Commands => Instance._commands;
        public static VisualParameterHolder VisualParameters => Instance._visualParameters;
        public static ThemeDatabase ThemeDatabase => Instance._themeDatabase;
        
        public static IDebugService[] CustomServices => Instance._customServiceProviders
            .SelectMany(t => t.Services)
            .ToArray();
        
        public static KSettings CurrentSettings => Instance._currentSettings
            ? Instance._currentSettings
            : Instance._currentSettings = Instance.GetCurrentSettings();
        
#if UNITY_EDITOR
        /// <remarks>Method only for Editor!</remarks>
        internal static void Editor_UpdateCustomServiceProviders()
        {
            Instance._customServiceProviders = AssetDatabaseUtility.LoadAllAssetsWithType<CustomServiceProvider>();
        }
#endif
        
        [PublicAPI]
        public static bool TryAuth(string accessCode)
        {
            if (Instance._auth.TryAuth(accessCode))
            {
                OnAuthSuccess?.Invoke();
                
                return true;
            }
            
            return false;
        }
        
        [MethodImpl(256)]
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
        [MethodImpl(256)]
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
            
            public AuthScreen Screen => _screen;
            public bool EveryTime => _everyTime;
            public bool SaveStateToPlayerPrefs => _saveStateToPlayerPrefs;

            // ReSharper disable once MemberHidesStaticFromOuterClass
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