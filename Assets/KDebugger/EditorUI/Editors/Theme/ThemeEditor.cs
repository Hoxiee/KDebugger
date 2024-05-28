using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.Editors.Theme
{
    public class ThemeEditor : EditorWindow
    {
        [SerializeField]
        private VisualTreeAsset m_VisualTreeAsset = default;
        
        public static void ShowExample()
        {
            ThemeEditor wnd = GetWindow<ThemeEditor>();
            wnd.titleContent = new GUIContent("ThemeEditor");
        }

        public void CreateGUI()
        {
            // Each editor window contains a root VisualElement object
            VisualElement root = rootVisualElement;

            // VisualElements objects can contain other VisualElement following a tree hierarchy.
            VisualElement label = new Label("Hello World! From C#");
            root.Add(label);

            // Instantiate UXML
            VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
            root.Add(labelFromUXML);
        }
    }
}
