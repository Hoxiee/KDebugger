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
#if KDEBUGGER
            Render_EnabledGUI();
#else
            Render_DisabledGUI();
#endif
        }

#if KDEBUGGER
        private void Render_EnabledGUI()
        {
            
        }
#endif

#if !KDEBUGGER
        private void Render_DisabledGUI()
        {
            
        }
#endif
    }
}