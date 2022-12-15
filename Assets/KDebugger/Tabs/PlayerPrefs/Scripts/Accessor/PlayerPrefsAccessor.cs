using System;
using System.Collections.Generic;
using KDebugger.Tabs.PlayerPrefs.Accessor.PlatformSpecific;
using KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace KDebugger.Tabs.PlayerPrefs.Accessor
{
    public static class PlayerPrefsAccessor
    {
        private static readonly PlayerPrefsAccessorBase PlayerPrefsAccessorInstance;

        private static bool? _supportedOnCurrentPlatform;
        public static bool SupportedOnCurrentPlatform => 
            _supportedOnCurrentPlatform ?? (bool) (_supportedOnCurrentPlatform = CheckSupportOnCurrentPlatform());

        static PlayerPrefsAccessor()
        {
            PlayerPrefsAccessorInstance =
#if UNITY_EDITOR_WIN
                new WindowsAccessor();
#elif UNITY_EDITOR_OSX
                new OSXAccessor();
#elif UNITY_EDITOR_LINUX
                new LinuxAccessor();
#elif UNITY_STANDALONE_WIN
                new WindowsAccessor();
#elif UNITY_STANDALONE_OSX
                new OSXAccessor();
#elif UNITY_STANDALONE_LINUX
                new LinuxAccessor();
#elif UNITY_WSA
                new WsaAccessor();
#elif UNITY_ANDROID
                new AndroidAccessor();
#elif UNITY_IOS
                new IosAccessor();
#elif UNITY_WEBGL
                new WebGLAccessor();
#endif
        }

        public static List<PlayerPrefsEntry> RetrieveUsingCurrentPlatformAccessor()
        {
            return PlayerPrefsAccessorInstance.Retrieve();
        }

        private static bool CheckSupportOnCurrentPlatform()
        {
            try
            {
                RetrieveUsingCurrentPlatformAccessor();

                return true;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }
    }
}