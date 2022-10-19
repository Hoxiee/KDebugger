using System;
using System.Collections.Generic;
using KDebugger.Tabs.PlayerPrefs.Accessor.PlatformSpecificAccessors;

namespace KDebugger.Tabs.PlayerPrefs.Accessor
{
    public static class PlayerPrefsAccessor
    {
        private static readonly PlayerPrefsAccessorBase PlayerPrefsAccessorInstance;

        private static bool? _supportedOnCurrentPlatform;
        public static bool SupportedOnCurrentPlatform => 
            _supportedOnCurrentPlatform ?? (bool) (_supportedOnCurrentPlatform = CheckSupportOfCurrentPlatform());

        static PlayerPrefsAccessor()
        {
            PlayerPrefsAccessorInstance =
#if UNITY_EDITOR_WIN
                new WindowsPlayerPrefsAccessor();
#elif UNITY_EDITOR_OSX
                new MacOsPlayerPrefsAccessor();
#elif UNITY_EDITOR_LINUX
                new LinuxPlayerPrefsAccessor();
#elif UNITY_STANDALONE_WIN
                new WindowsPlayerPrefsAccessor();
#elif UNITY_STANDALONE_OSX
                new MacOsPlayerPrefsAccessor();
#elif UNITY_STANDALONE_LINUX
                new LinuxPlayerPrefsAccessor();
#elif UNITY_WSA
                new WsaPlayerPrefsAccessor();
#elif UNITY_ANDROID
                new AndroidPlayerPrefsAccessor();
#elif UNITY_IOS
                new IosPlayerPrefsAccessor();
#elif UNITY_WEBGL
                new WebGLPlayerPrefsAccessor();
#endif
        }

        public static List<PlayerPrefsEntry> RetrieveUseCurrentPlatformAccessor()
        {
            return PlayerPrefsAccessorInstance.Retrieve();
        }

        private static bool CheckSupportOfCurrentPlatform()
        {
            try
            {
                RetrieveUseCurrentPlatformAccessor();

                return true;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }
    }
}