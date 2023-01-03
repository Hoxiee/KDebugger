using System;
using System.Collections.Generic;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.Plugins.Kato.PlayerPrefsAccessor.PlatformSpecific;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.Plugins.Kato.PlayerPrefsAccessor
{
    public static class PPrefsAccessor
    {
        private static readonly PPrefsAccessorBase PPrefsAccessorInstance;

        private static bool? _supportedOnCurrentPlatform;
        public static bool SupportedOnCurrentPlatform => 
            _supportedOnCurrentPlatform ?? (bool) (_supportedOnCurrentPlatform = CheckSupportOnCurrentPlatform());

        static PPrefsAccessor()
        {
            PPrefsAccessorInstance =
#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && (!UNITY_EDITOR_OSX && !UNITY_EDITOR_LINUX))
                new WindowsAccessor();
#elif UNITY_EDITOR_OSX || (UNITY_STANDALONE_OSX && (!UNITY_EDITOR_WIN && !UNITY_EDITOR_LINUX))
                new OSXAccessor();
#elif UNITY_EDITOR_LINUX || (UNITY_STANDALONE_LINUX && (!UNITY_EDITOR_WIN && !UNITY_EDITOR_OSX))
                new LinuxAccessor();
// #elif UNITY_STANDALONE_WIN
//                 new WindowsAccessor();
// #elif UNITY_STANDALONE_OSX
//                 new OSXAccessor();
// #elif UNITY_STANDALONE_LINUX
//                 new LinuxAccessor();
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
            return PPrefsAccessorInstance.Retrieve();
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