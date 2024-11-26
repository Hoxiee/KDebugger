using UnityEditor;
using UnityEngine.UIElements;

namespace NiDebugger.Editor.Dev.DependencyUpdater
{
    public interface IUpdateRule
    {
        void Execute(string relativePath);
        VisualElement CreatePropertyGUI(SerializedProperty property);
    }
}