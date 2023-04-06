using KDebugger.Plugins.MarkupAttributes.Editor;
using KDebugger.Workflow;
using UnityEditor;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugScriptableObject), true, isFallback = true)]
    public sealed class DebugScriptableObjectEditor : MarkedUpEditor
    {
        
    }
}
