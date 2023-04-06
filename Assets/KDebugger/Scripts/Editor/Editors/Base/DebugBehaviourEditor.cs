using KDebugger.Plugins.MarkupAttributes.Editor;
using KDebugger.Workflow;
using UnityEditor;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugBehaviour), true, isFallback = true)]
    public sealed class DebugBehaviourEditor : MarkedUpEditor
    {
        
    }
}
