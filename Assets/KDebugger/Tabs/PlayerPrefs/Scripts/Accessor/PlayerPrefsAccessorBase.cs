using System.Collections.Generic;

namespace KDebugger.Tabs.PlayerPrefs.Accessor
{
    public abstract class PlayerPrefsAccessorBase
    {
        public abstract List<PlayerPrefsEntry> Retrieve();
    }
}