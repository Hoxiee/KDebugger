namespace KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView
{
    public readonly struct PlayerPrefsEntry
    {
        public readonly PlayerPrefsType Type;
        public readonly string Key;
        public readonly string Value;

        public PlayerPrefsEntry(PlayerPrefsType type, string key, string value)
        {
            Type = type;
            Key = key;
            Value = value;
        }
    }

    public enum PlayerPrefsType
    {
        String,
        Float,
        Int,
    }
}