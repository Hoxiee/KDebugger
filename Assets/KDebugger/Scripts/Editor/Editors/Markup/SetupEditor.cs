using KDebugger.Plugins.MarkupAttributes.Editor;
using KDebugger.Setup.Base;
using UnityEditor;

namespace KDebugger.Editor.Editors.Markup
{
    [CustomEditor(typeof(SetupBase<>), true)]
    public sealed class SetupEditor : MarkedUpEditor
    {
    }
}