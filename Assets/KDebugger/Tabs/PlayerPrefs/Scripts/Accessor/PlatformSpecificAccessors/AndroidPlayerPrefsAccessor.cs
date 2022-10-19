using System;
using System.Collections.Generic;

#if !UNITY_ANDROID
using System;
#else

#endif

namespace KDebugger.Tabs.PlayerPrefs.Accessor.PlatformSpecificAccessors
{
    public sealed class AndroidPlayerPrefsAccessor : PlayerPrefsAccessorBase
    {
        public override List<PlayerPrefsEntry> Retrieve()
        {
            // TODO: Remove
            throw new NotSupportedException("This accessor is not supported on the current platform");

#if UNITY_ANDROID
            var playerPrefsEntries = new List<PlayerPrefsEntry>();
            
            
            
            return playerPrefsEntries;
#else
            throw new NotSupportedException("This accessor is not supported on the current platform");
#endif
        }
    }
}