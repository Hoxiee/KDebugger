using System.Collections.Generic;

namespace Kato.PlayerPrefs.Accessor
{
    public abstract class PlayerPrefsAccessorBase
    {
        public abstract List<PlayerPrefsEntry> Retrieve();
    }
}