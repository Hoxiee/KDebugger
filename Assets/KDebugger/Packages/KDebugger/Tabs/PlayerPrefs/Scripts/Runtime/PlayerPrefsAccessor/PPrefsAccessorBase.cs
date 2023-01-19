using System.Collections.Generic;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView;

namespace Kato.PlayerPrefs.Accessor
{
    public abstract class PPrefsAccessorBase
    {
        public abstract List<PPrefsEntry> Retrieve();
    }
}