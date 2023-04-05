using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Services.Command;
using KDebugger.Panel;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Services.Settings
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Boot Settings", fileName = "Boot Settings", order = 111)]
    public sealed class KBootSettings : DebugScriptableObject, IDebugService
    {
        /// <summary>
        /// The path to the boot settings asset in Resources.
        /// </summary>
        internal const string RESOURCES_PATH = "KDebugger/Internal/Boot Settings";
        
        [Header("Config")]
        [SerializeField] private bool _autoInitialize = true;
        
        [Header("Prefabs")]
        [SerializeField] private DebugPanel _debugPanelPrefab;
        
        [Header("Scriptable Objects")]
        [SerializeField] private Commands _commands;
        
        [Header("Setting Override")]
        [SerializeField] private bool _override;
        
        [Space]
        [SerializeField] private KSettings _defaultSettings;
        [SerializeField] private SettingOverride _overrides;
        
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
        /// The Commands ScriptableObject for KDebugger.
        /// </summary>
        public Commands Commands => _commands;
        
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
        /// Returns the appropriate KSettings based on the current platform.
        /// </summary>
        private KSettings GetCurrentSettings()
        {
            if (!_override) return _defaultSettings;
            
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
            return _defaultSettings;
#endif
        }

        /// <summary>
        /// Attempts to get the specified KSettings, falling back to the default settings if it doesn't exist.
        /// </summary>
        private KSettings TryGetSettings(KSettings settings)
        {
            return settings ? settings : _defaultSettings;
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