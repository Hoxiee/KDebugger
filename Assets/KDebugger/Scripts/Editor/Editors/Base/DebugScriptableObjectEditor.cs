using KDebugger.Workflow;
using TriInspector;
using UnityEditor;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugScriptableObject), true, isFallback = true)]
    public sealed class DebugScriptableObjectEditor : TriEditor
    {
        
    }
}
