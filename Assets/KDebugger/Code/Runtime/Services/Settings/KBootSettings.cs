using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Commands;
using KDebugger.Services.EventBus;
using KDebugger.Services.Logger;
using KDebugger.Services.Panel;
using KDebugger.Services.Styling;
using KDebugger.Services.VisualParameters;
using KDebugger.Workflow;
using UnityEngine;
 
namespace KDebugger.Services.Settings
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Boot Settings", fileName = "Boot Settings", order = 111)]
#endif
    [HideMonoScript]
    [DeclareTabGroup("Tabs")]
    [DeclareToggleGroup("Tabs/Override Settings", Title = "Override")]
    public sealed class KBootSettings : DebugScriptableObject, IDebugService
    {
        /// <summary>
        /// The path to the boot settings asset in Resources.
        /// </summary>
        internal const string RESOURCES_PATH = "KDebugger/Internal/Boot Settings";
        
        [GroupNext("Tabs"), Tab("Main")]
        [SerializeField] private bool _autoInitialize = true;
        
        [Title("Settings")]
        [Required]
        [SerializeField] private KSettings _settings;
        
        [Group("Tabs/Override Settings")]
        [SerializeField] private bool _override;
        
        [Group("Tabs/Override Settings")]
        [InlineProperty, HideLabel]
        [SerializeField] private SettingOverride _overrides;

        [GroupNext("Tabs"), Tab("Internal")]
        [Title("Implementations")]
        [SerializeReference] private IEventBus _eventBus;
        [SerializeReference] private IDebugLogger _logger;

        [Title("Prefabs")]
        [Required]
        [SerializeField] private DebugPanel _debugPanelPrefab;

        [Title("Scriptable Objects")]
        [InlineEditor, Required]
        [SerializeField] private CommandHolder _commands;
        
        [InlineEditor, Required]
        [SerializeField] private VisualParameterHolder _visualParameters;
        
        [InlineEditor, Required]
        [SerializeField] private ThemeDatabase _themeDatabase;
        
        private KSettings _currentSettings;
        
        /// <summary>
        /// Determines whether KDebugger should be auto-initialized on start.
        /// </summary>
        public bool AutoInitialize => _autoInitialize;
        
        /// <summary>
        /// Selected IEventBus implementation.
        /// </summary>
        internal IEventBus EventBusImpl => _eventBus;
        
        /// <summary>
        /// Selected IDebugLogger implementation.
        /// </summary>
        internal IDebugLogger LoggerImpl => _logger;
        
        /// <summary>
        /// The DebugPanel prefab to be instantiated when KDebugger is initialized.
        /// </summary>
        internal DebugPanel DebugPanelPrefab => _debugPanelPrefab;
        
        /// <summary>
        /// Current command holder.
        /// </summary>
        internal CommandHolder Commands => _commands;

        /// <summary>
        /// Current visual parameter holder
        /// </summary>
        internal VisualParameterHolder VisualParameters => _visualParameters;
        
        /// <summary>
        /// Current theme entries.
        /// </summary>
        internal ThemeDatabase ThemeDatabase => _themeDatabase;
        
        /// <summary>
        /// The current KDebugger settings.
        /// </summary>
        public KSettings CurrentSettings => _currentSettings
            ? _currentSettings
            : _currentSettings = GetCurrentSettings();
        
        /// <summary>
        /// Returns instance of boot settings from path.
        /// </summary>
        /// <returns>BootSettings instance.</returns>
        internal static KBootSettings GetInstance()
        {
            return Resources.Load<KBootSettings>(RESOURCES_PATH);
        }
        
        /// <summary>
        /// Returns true if boot settings is loaded.
        /// </summary>
        /// <param name="bootSettings">BootSettings instance. Null if not assigned.</param>
        public static bool TryGetInstance(out KBootSettings bootSettings)
        {
            bootSettings = Resources.Load<KBootSettings>(RESOURCES_PATH);
            
            return bootSettings;
        }
        
        /// <summary>
        /// Returns true if KSettings is assigned.
        /// </summary>
        /// <param name="settings">KSettings instance. Null if not assigned.</param>
        public static bool TryGetCurrentSettings(out KSettings settings)
        {
            settings = null;
            
            if (TryGetInstance(out var instance) && instance.CurrentSettings)
            {
                settings = instance.CurrentSettings;
            }
            
            return settings;
        }
        
        /// <summary>
        /// Returns the appropriate KSettings based on the current platform.
        /// </summary>
        private KSettings GetCurrentSettings()
        {
            if (!_override) return _settings;
            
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
        
        /// <summary>
        /// Contains settings for each platform override.
        /// </summary>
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