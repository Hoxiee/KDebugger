using KDebugger.Core;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Examples
{
    internal sealed class PlayerPrefsExample : KExample
    {
        private const string STRING_KEY = "<color=#f73203>Test Saved String</color>";
        private const string FLOAT_KEY = "<color=#f73203>Test Saved Float</color>";
        private const string INT_KEY = "<color=#f73203>Test Saved Int</color>";
        
        public override void Setup()
        {
            UnityEngine.PlayerPrefs.SetString(STRING_KEY, "This is an example of a string saved with PlayerPrefs");
            UnityEngine.PlayerPrefs.SetFloat(FLOAT_KEY, 23.9f);
            UnityEngine.PlayerPrefs.SetInt(INT_KEY, 998);
        }
        
        public override void Dispose()
        {
            UnityEngine.PlayerPrefs.DeleteKey(STRING_KEY);
            UnityEngine.PlayerPrefs.DeleteKey(FLOAT_KEY);
            UnityEngine.PlayerPrefs.DeleteKey(INT_KEY);
        }
    }
}