using System.Collections.Generic;

namespace KDebugger.Packages.Essentials.Tabs.PlayerPrefs.PlayerPrefsAccessor
{
    public abstract class PPrefsAccessorBase
    {
        public abstract List<PPrefsEntry> Retrieve();
    }
}