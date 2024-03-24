using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.Windows
{
    public sealed class WelcomeWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;

        [MenuItem("KDebugger/Welcome")]
        public static void ShowWindow()
        {
            
        }
        
#if UNITY_2021_2_OR_NEWER
        public void CreateGUI()
        {
            var root = rootVisualElement;
            
            
            
            if (!EditorGUIUtility.isProSkin)
            {
                Color bgColor = new Color32(203, 203, 203, 255);
                root.Query(className: "common__background-color").ForEach(element =>
                {
                    element.style.backgroundColor = new StyleColor(bgColor);
                });
            }
        }
#endif
    }
}
