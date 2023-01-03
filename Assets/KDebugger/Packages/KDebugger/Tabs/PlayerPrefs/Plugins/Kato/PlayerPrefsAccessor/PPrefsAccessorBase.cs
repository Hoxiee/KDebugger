using System.Collections.Generic;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.Plugins.Kato.PlayerPrefsAccessor
{
    public abstract class PPrefsAccessorBase
    {
        public abstract List<PlayerPrefsEntry> Retrieve();
    }
}