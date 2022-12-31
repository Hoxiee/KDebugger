using System.Collections.Generic;
using KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace Kato.PlayerPrefsAccessor
{
    public abstract class PPrefsAccessorBase
    {
        public abstract List<PlayerPrefsEntry> Retrieve();
    }
}