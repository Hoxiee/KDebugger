using System;
using System.Collections.Generic;
using Kato.PlayerPrefs.Accessor.PlatformSpecific;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace Kato.PlayerPrefs.Accessor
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

        public static List<PPrefsEntry> RetrieveUsingCurrentPlatformAccessor()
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