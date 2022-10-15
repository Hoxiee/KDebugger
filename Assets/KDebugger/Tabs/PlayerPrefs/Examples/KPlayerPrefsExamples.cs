namespace KDebugger.Tabs.PlayerPrefs.Examples
{
    public sealed class KPlayerPrefsExamples : KExample
    {
        private const string StringKey = "Test Saved String";
        private const string FloatKey = "Test Float Key";
        private const string IntKey = "Test Int Key";

        public override void Initialize()
        {
            UnityEngine.PlayerPrefs.SetString(StringKey, "This is a example string saved with PlayerPrefs");
            UnityEngine.PlayerPrefs.SetFloat(FloatKey, 23.9f);
            UnityEngine.PlayerPrefs.SetInt(IntKey, 999);
        }

        protected override void OnDestroy()
        {
            UnityEngine.PlayerPrefs.DeleteKey(StringKey);
            UnityEngine.PlayerPrefs.DeleteKey(FloatKey);
            UnityEngine.PlayerPrefs.DeleteKey(IntKey);
        }
    }
}