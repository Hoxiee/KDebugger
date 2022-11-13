using System;
using UnityEngine;

namespace KDebugger
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Internal Settings")]
    public sealed class KDebugSettings : ScriptableObject
    {
        [Header("Config")]
        [SerializeField] private bool _autoInitialize = true;

        [Header("General")]
        [SerializeField] private KSettings _globalSettings;

        [Header("Overrides")]
        [SerializeField] private bool _override;
        [SerializeField] private SettingsOverride _overrideSettings;

        public bool AutoInitialize => _autoInitialize;

        private KSettings _currentSettings;
        public KSettings CurrentSettings => _currentSettings
            ? _currentSettings
            : _currentSettings = GetCurrentSettings();

        private KSettings GetCurrentSettings()
        {
            if (!_override) return _globalSettings;
            
#if UNITY_EDITOR
            return TryGetSettings(_overrideSettings.EditorSettings);
#elif UNITY_STANDALONE_WIN
            return TryGetSettings(_overrideSettings.WindowsSettings);
#elif UNITY_STANDALONE_OSX
            return TryGetSettings(_overrideSettings.OSXSettings);
#elif UNITY_STANDALONE_LINUX
            return TryGetSettings(_overrideSettings.LinuxSettings);
#elif UNITY_WEBGL
            return TryGetSettings(_overrideSettings.WebglSettings);
#elif UNITY_ANDROID
            return TryGetSettings(_overrideSettings.AndroidSettings);
#elif UNITY_IOS
            return TryGetSettings(_overrideSettings.IOSSettings);
#else
            return _globalSettings;
#endif
        }

        private KSettings TryGetSettings(KSettings settings)
        {
            return settings != null ? settings : _globalSettings;
        }

        [Serializable]
        public class SettingsOverride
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