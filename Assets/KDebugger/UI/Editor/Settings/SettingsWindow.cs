using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.Settings
{
    internal class SettingsWindow : EditorWindow
    {
        [Header("Base")]
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [MenuItem("KDebugger/Settings")]
        public static void ShowWindow()
        {
            var window = GetWindow<SettingsWindow>();
            window.minSize = new Vector2(800, 415);
            
            window.titleContent = new GUIContent("KDebugger Settings");
        }
        
        private void CreateGUI()
        {
            var root = rootVisualElement;
            
            #region Root
            {
                var tree = _visualTree.Instantiate();
                
                tree.style.flexGrow = 1;

                root.Add(tree);
            }
            #endregion
        }
    }
}
