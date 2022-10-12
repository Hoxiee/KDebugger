using UnityEditor;

namespace KDebugger.Editor.Windows
{
    public sealed class KSettingsWindow : EditorWindow
    {
        [MenuItem("KDebugger/Settings")]
        public static void Init()
        {
            var window = GetWindow<KSettingsWindow>(true, "KDebugger Settings", true);
            
            window.Show();
        }

        private void CreateGUI()
        {
            
        }

        private void OnGUI()
        {
            
        }
    }
}