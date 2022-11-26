using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor
{
    public sealed class KSettingsWindow : EditorWindow
    {
        private void OnEnable()
        {
            GetWindowWithRect<KSettingsWindow>(new Rect(0, 0, 485, 550), true, "KDebugger Settings");
        }

        private void OnGUI()
        {
#if KDebugger
            Render_EnabledGUI();
#else
            Render_DisabledGUI();
#endif
        }

#if KDebugger
        private void Render_EnabledGUI()
        {
            
        }
#endif

#if !KDebugger
        private void Render_DisabledGUI()
        {
            
        }
#endif
    }
}