using System;
using JetBrains.Annotations;
using NiDebugger.Commands;
using NiDebugger.OnScreenLog;
using NiGames.Essentials;
using UnityEngine;

namespace NiDebugger
{
    [PublicAPI]
#if NI_DEBUGGER_DEV
    [CreateAssetMenu(
        menuName = Constants.Menu.INTERNAL + Constants.Resources.BOOT_SETTINGS_NAME, 
        fileName = Constants.Resources.BOOT_SETTINGS_NAME, 
        order = Constants.Menu.Order.INTERNAL)]
#endif
    internal sealed partial class NiBootSettings : ScriptableObject
    {
        #region Enums
        
        [PublicAPI]
        public enum InitializationMode
        {
            Disabled,
            Manual,
            Automatic,
        }
        
        #endregion
        
        #region Singleton
        
        private static NiBootSettings _instance;
        public static NiBootSettings Instance
        {
            get
            {
                if (_instance) return _instance;
                
                _instance = Resources.Load<NiBootSettings>(Constants.Resources.BOOT_SETTINGS_PATH);
                
                return _instance ??= CreateInstance<NiBootSettings>();
            }
        }
        
        #endregion

        #region Inspector
        
        [SerializeField] private InitializationMode _initMode = InitializationMode.Automatic;
        [SerializeField] private bool _enableAuth;
        [SerializeField] private AuthSettings _auth;
        
        [SerializeField] private NiSettings _settings;
        [SerializeField] private Refs _references;
        [SerializeField] private PlatformOverride _override;
        
        #endregion
        
        #region Properties
        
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
        
        public static Refs References => Instance._references;
        
        #endregion

        #region Methods
        
        public NiSettings GetCurrentSettingsProfile()
        {
#if UNITY_EDITOR
            return _override.EditorSettings ?? _settings;
#elif UNITY_STANDALONE_WIN
            return _override.WindowsSettings ?? _settings;
#elif UNITY_STANDALONE_OSX
            return _override.OSXSettings ?? _settings;
#elif UNITY_STANDALONE_LINUX
            return _override.LinuxSettings ?? _settings;
#elif UNITY_WEBGL
            return _override.WebglSettings ?? _settings;
#elif UNITY_ANDROID
            return _override.AndroidSettings ?? _settings;
#elif UNITY_IOS
            return _override.IOSSettings ?? _settings;
#else
            return _settings;
#endif
        }
        
        #endregion
        
        #region Data Types
        
        [PublicAPI]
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
        
        [PublicAPI]
        [Serializable]
        public sealed class Refs
        {
            [Header("Impl")]
            [SerializeField] private Impl<ICommands> _commands;

            [Header("Prefabs")] 
            [SerializeField] private OnScreenLogController _onScreenLog;
            
            public ICommands Commands => _commands.Value;
            
            public OnScreenLogController OnScreenLog => _onScreenLog;
        }
        
        [PublicAPI]
        [Serializable]
        public sealed class Instants
        {
            [Header("Impl")]
            [SerializeField] private Impl<ICommands> _commands;

            [Header("Prefabs")] 
            [SerializeField] private OnScreenLogController _onScreenLog;
            
            public ICommands Commands => _commands.Value;
            
            public OnScreenLogController OnScreenLog => _onScreenLog;
        }
        
        [PublicAPI]
        [Serializable]
        public sealed class PlatformOverride
        {
            [SerializeField] private NiSettings _editorSettings;
            [SerializeField] private NiSettings _windowsSettings;
            [SerializeField] private NiSettings _osxSettings;
            [SerializeField] private NiSettings _linuxSettings;
            [SerializeField] private NiSettings _webglSettings;
            [SerializeField] private NiSettings _androidSettings;
            [SerializeField] private NiSettings _iosSettings;
            
            public NiSettings EditorSettings => _editorSettings;
            public NiSettings WindowsSettings => _windowsSettings;
            public NiSettings OSXSettings => _osxSettings;
            public NiSettings LinuxSettings => _linuxSettings;
            public NiSettings WebglSettings => _webglSettings;
            public NiSettings AndroidSettings => _androidSettings;
            public NiSettings IOSSettings => _iosSettings;
        }
        
        #endregion
    }
}