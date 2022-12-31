namespace KDebugger.Packages.KDebugger_Extra.Tabs.PlayerPrefs.Examples
{
    public sealed class KPlayerPrefsExamples : KExample
    {
        private const string StringKey = "<color=#f73203>Test Saved String</color>";
        private const string FloatKey = "<color=#f73203>Test Saved Float</color>";
        private const string IntKey = "<color=#f73203>Test Saved Int</color>";

        public override void Initialize()
        {
            UnityEngine.PlayerPrefs.SetString(StringKey, "This is an example of a string saved with PlayerPrefs");
            UnityEngine.PlayerPrefs.SetFloat(FloatKey, 23.9f);
            UnityEngine.PlayerPrefs.SetInt(IntKey, 998);
        }

        protected override void OnDestroy()
        {
            UnityEngine.PlayerPrefs.DeleteKey(StringKey);
            UnityEngine.PlayerPrefs.DeleteKey(FloatKey);
            UnityEngine.PlayerPrefs.DeleteKey(IntKey);
        }
    }
}