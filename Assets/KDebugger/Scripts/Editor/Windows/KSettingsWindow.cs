using UnityEditor;

namespace KDebugger.Editor.Windows
{
    public sealed class KSettingsWindow : EditorWindow
    {
        // [MenuItem("KDebugger/Settings")]
        public static void Init()
        {
            GetWindow<KSettingsWindow>(true, "KDebugger Settings", true);
        }

        private void CreateGUI()
        {
            
        }

        private void OnGUI()
        {
            
        }
    }
}