using System;
using KDebugger.Systems.ParameterSystem;
using UnityEngine;

namespace KDebugger
{
    [CreateAssetMenu(menuName = "KDebugger/Internal/Debug Settings")]
    public sealed class KDebugSettings : ScriptableObject
    {
        [Header("General")]
        [SerializeField] private bool _autoInitialize = true;
        [SerializeField] private KParameterHolder _parameterHolder;

        [Header("Settings Profiles")]
        [SerializeField] private bool _overrideSettings;
        [Space]
        [SerializeField] private KSettings _globalSettings;
        [SerializeField] private OverriderProfile _overrides;

        public bool AutoInitialize => _autoInitialize;
        public KParameterHolder ParameterHolder => _parameterHolder;

        private KSettings _currentSettings;
        public KSettings CurrentSettings => _currentSettings
            ? _currentSettings
            : _currentSettings = GetCurrentSettings();

        private KSettings GetCurrentSettings()
        {
            if (!_overrideSettings) return _globalSettings;
            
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
            return _globalSettings;
#endif
        }

        private KSettings TryGetSettings(KSettings settings)
        {
            return settings != null ? settings : _globalSettings;
        }

        [Serializable]
        public class OverriderProfile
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