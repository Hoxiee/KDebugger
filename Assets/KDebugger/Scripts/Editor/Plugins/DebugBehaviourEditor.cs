using NaughtyAttributes.Editor;
using UnityEditor;

namespace KDebugger.Editor.Plugins
{
    [CustomEditor(typeof(Workflow.DebugBehaviour), true)]
    public sealed class DebugBehaviourEditor : NaughtyInspector
    {
        
    }
}
