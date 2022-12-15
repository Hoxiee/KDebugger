using System.Collections.Generic;
using KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace KDebugger.Tabs.PlayerPrefs.Accessor
{
    public abstract class PlayerPrefsAccessorBase
    {
        public abstract List<PlayerPrefsEntry> Retrieve();
    }
}