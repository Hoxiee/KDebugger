using NaughtyAttributes.Editor;
using UnityEditor;

namespace KDebugger.Editor.Plugins
{
    [CustomEditor(typeof(Workflow.DebugScriptableObject), true)]
    public sealed class DebugScriptableObjectEditor : NaughtyInspector
    {
        
    }
}
