using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEditor;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugScriptableObject), true, isFallback = true)]
    public sealed class DebugScriptableObjectEditor : TriEditor
    {
        
    }
}
