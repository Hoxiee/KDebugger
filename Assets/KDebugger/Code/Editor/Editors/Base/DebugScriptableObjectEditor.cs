using System;
using KDebugger.Plugins.TriInspector.Editors;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugScriptableObject), true, isFallback = true)]
    public class DebugScriptableObjectEditor : TriEditor
    {
    }
}
