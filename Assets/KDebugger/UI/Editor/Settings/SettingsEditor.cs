using KDebugger.Services.Settings;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.Settings
{
    // [CustomEditor(typeof(KSettings))]
    internal class SettingsEditor : UnityEditor.Editor
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            
            root.Add(_visualTree.Instantiate());
            
            return root;
        }
    }
}