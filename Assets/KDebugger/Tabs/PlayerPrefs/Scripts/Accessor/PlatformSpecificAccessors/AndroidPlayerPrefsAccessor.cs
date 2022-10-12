using System;
using System.Collections.Generic;

namespace KDebugger.Tabs.PlayerPrefs.Accessor.PlatformSpecificAccessors
{
    public sealed class AndroidPlayerPrefsAccessor : PlayerPrefsAccessorBase
    {
        public override List<PlayerPrefsEntry> Retrieve()
        {
#if UNITY_ANDROID
            var playerPrefsEntries = new List<PlayerPrefsEntry>();
            
            return playerPrefsEntries;
#else
            throw new NotSupportedException("This accessor is not supported on the current platform");
#endif
        }
    }
}