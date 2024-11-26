using NiGames.EditorPreferencesWindow;
using NiGames.Essentials.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Preferences
{
    public sealed class DebuggerPreferencesWindow : EditorPreferencesWindow<DebuggerPreferencesWindow>
    {
        private const string USS_PATH = "DebuggerPreferencesWindow.uss";
        
        [MenuItem(Constants.Menu.ROOT + "Preferences %&K")]
        public static void ShowWindow()
        {
            ShowWindow(Constants.DEBUGGER_NAME + " Preferences");
        }
        
        protected override void OnCreateGUI(VisualElement sidebarContainer, VisualElement contentContainer)
        {
            rootVisualElement.AddStyleSheet(USS_PATH);
        }
    }
}
