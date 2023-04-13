using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Theme;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Commands;
using KDebugger.Services.Panel;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KDebugger.Services.Settings
{
    [HideMonoScript]
    [DeclareTabGroup("Tabs")]
    [DeclareToggleGroup("Tabs/Override Settings", Title = "Override")]
    [CreateAssetMenu(menuName = "KDebugger/_Internal/Boot Settings", fileName = "Boot Settings", order = 111)]
    public sealed class KBootSettings : DebugScriptableObject, IDebugService
    {
        /// <summary>
        /// The path to the boot settings asset in Resources.
        /// </summary>
        internal const string RESOURCES_PATH = "KDebugger/Internal/Boot Settings";
        
        [GroupNext("Tabs"), Tab("Main")]
        [SerializeField] private bool _autoInitialize = true;
        
        [Title("Override Settings")] [Dropdown(nameof(SettingsObjects))]
        [SerializeField] private KSettings _settings;
        
        [GroupNext("Tabs/Override Settings")]
        [SerializeField] private bool _override;
        
        [InlineProperty, HideLabel]
        [SerializeField] private SettingOverride _overrides;
        
        [GroupNext("Tabs"), Tab("Components")]
        [Title("Prefabs")]
        [Required]
        [SerializeField] private DebugPanel _debugPanelPrefab;
        
        [Title("Scriptable Objects")]
        [Required] [InlineEditor]
        [SerializeField] private CommandHolder _commands;
        
        [Required] [InlineEditor]
        [SerializeField] private StyleSheet _styleSheet;

        private KSettings _currentSettings;
        
        /// <summary>
        /// Determines whether KDebugger should be auto-initialized on start.
        /// </summary>
        public bool AutoInitialize => _autoInitialize;
        
        /// <summary>
        /// The DebugPanel prefab to be instantiated when KDebugger is initialized.
        /// </summary>
        public DebugPanel DebugPanelPrefab => _debugPanelPrefab;
        
        /// <summary>
        /// Current command holder.
        /// </summary>
        public CommandHolder Commands => _commands;

        /// <summary>
        /// Current style sheet.
        /// </summary>
        public StyleSheet StyleSheet => _styleSheet;
        
        /// <summary>
        /// The current KDebugger settings.
        /// </summary>
        public KSettings CurrentSettings => _currentSettings
            ? _currentSettings
            : _currentSettings = GetCurrentSettings();

#if UNITY_EDITOR
        private TriDropdownList<KSettings> SettingsObjects => GetAllSettings();
#endif
        
        /// <summary>
        /// Returns instance of boot settings from path.
        /// </summary>
        /// <returns>BootSettings instance.</returns>
        internal static KBootSettings GetInstance()
        {
            return Resources.Load<KBootSettings>(RESOURCES_PATH);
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

#if UNITY_EDITOR
        private static TriDropdownList<KSettings> GetAllSettings(bool includeEmptyFirstEntry = false)
        {
            var list = new TriDropdownList<KSettings>();
            
            if (includeEmptyFirstEntry)
            {
                list.Add("[Not Override]", null);
            }
            
            var guids = AssetDatabase.FindAssets("t:KSettings");
                
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var obj = AssetDatabase.LoadAssetAtPath<KSettings>(path);
                    
                list.Add(obj.name, obj);
            }
                
            return list;
        }
#endif
        
        /// <summary>
        /// Contains settings for each platform override.
        /// </summary>
        [Serializable]
        public sealed class SettingOverride
        {
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _editorSettings;
            
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _windowsSettings;
            
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _osxSettings;
            
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _linuxSettings;
            
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _webglSettings;
            
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _androidSettings;
            
            [Dropdown(nameof(SettingsObjects))]
            [SerializeField] private KSettings _iosSettings;
            
            public KSettings EditorSettings => _editorSettings;
            public KSettings WindowsSettings => _windowsSettings;
            public KSettings OSXSettings => _osxSettings;
            public KSettings LinuxSettings => _linuxSettings;
            public KSettings WebglSettings => _webglSettings;
            public KSettings AndroidSettings => _androidSettings;
            public KSettings IOSSettings => _iosSettings;
            
#if UNITY_EDITOR
            private TriDropdownList<KSettings> SettingsObjects => GetAllSettings(true);
#endif
        }
    }
}