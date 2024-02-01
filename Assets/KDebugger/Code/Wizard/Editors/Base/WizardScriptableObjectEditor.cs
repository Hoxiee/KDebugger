using KDebugger.Editor.Workflow;
using KDebugger.Plugins.TriInspector.Editors;
using UnityEditor;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(WizardScriptableObject), true, isFallback = true)]
    public class WizardScriptableObjectEditor : TriEditor
    {
    }
}