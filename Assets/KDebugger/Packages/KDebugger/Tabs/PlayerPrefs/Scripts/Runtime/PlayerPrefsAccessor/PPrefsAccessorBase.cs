using System.Collections.Generic;

namespace Kato.PlayerPrefs.Accessor
{
    public abstract class PPrefsAccessorBase
    {
        public abstract List<PPrefsEntry> Retrieve();
    }
}