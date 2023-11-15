using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class PackageManagerWindow : EditorWindow
{
    [SerializeField] private VisualTreeAsset _visualTree;
    [SerializeField] private StyleSheet _styleSheet;
    
    [MenuItem("KDebugger/Package Manager")]
    public static void ShowExample()
    {
        var window = GetWindow<PackageManagerWindow>();
        
        window.titleContent = new GUIContent("KDebugger Package Manager");
    }

    public void CreateGUI()
    {
        var root = rootVisualElement;
        
        root.Add(_visualTree.Instantiate());
        
        root.styleSheets.Add(_styleSheet);

        // // VisualElements objects can contain other VisualElement following a tree hierarchy.
        // var label = new Label("Hello World! From C#");
        // root.Add(label);
        //
        // // Import UXML
        // VisualElement labelFromUXML = _visualTree.Instantiate();
        // root.Add(labelFromUXML);
        //
        // // A stylesheet can be added to a VisualElement.
        // // The style will be applied to the VisualElement and all of its children.
        // VisualElement labelWithStyle = new Label("Hello World! With Style");
        // labelWithStyle.styleSheets.Add(_styleSheet);
        // root.Add(labelWithStyle);
    }
}