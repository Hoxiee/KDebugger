using KDebugger.Plugins.TriInspector.Editors;
using KDebugger.Workflow;
using UnityEditor;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugScriptableObject), true, isFallback = true)]
    public class DebugScriptableObjectEditor : TriEditor
    {
    }
}
